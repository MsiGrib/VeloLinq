using System.Buffers;
using System.Runtime.CompilerServices;

namespace VeloLinq.Structures.Parallel.Abstractions;

internal interface IParallelIndexComparer : IDisposable
{
    int Compare(int leftIndex, int rightIndex);
}

internal static class ParallelSortEngine
{
    internal static T[] Sort<T, TComparer>(
        T[] items,
        int count,
        TComparer indexComparer,
        ParallelQueryOptions options)
        where TComparer : IParallelIndexComparer
    {
        if (count <= 1)
        {
            if (count == 0)
                return [];

            return [items[0]];
        }

        int[] indices = ArrayPool<int>.Shared.Rent(count);
        int[] scratch = ArrayPool<int>.Shared.Rent(count);

        try
        {
            for (int i = 0; i < count; i++)
                indices[i] = i;

            int workerCount = ParallelExecutionEngine.ShouldRunParallel(count, options)
                ? ParallelExecutionEngine.GetWorkerCount(count, options)
                : 1;

            if (workerCount <= 1 || count < 2048)
            {
                SequentialSort(indices, scratch, 0, count, indexComparer);
            }
            else
            {
                ParallelMergeSort(indices, scratch, count, workerCount, indexComparer, options.CancellationToken);
            }

            T[] result = new T[count];
            if (workerCount > 1 && count >= 4096)
            {
                ParallelExecutionEngine.Run(workerCount, options.CancellationToken,
                    new ReorderAction<T>(items, indices, result, count, workerCount));
            }
            else
            {
                for (int i = 0; i < count; i++)
                    result[i] = items[indices[i]];
            }

            return result;
        }
        finally
        {
            ArrayPool<int>.Shared.Return(indices);
            ArrayPool<int>.Shared.Return(scratch);
            indexComparer.Dispose();
        }
    }

    internal static TKey[] ExtractKeysParallel<T, TKey>(
        T[] items,
        int count,
        Func<T, TKey> keySelector,
        ParallelQueryOptions options)
    {
        TKey[] keys = ArrayPool<TKey>.Shared.Rent(count);
        try
        {
            if (count >= 1024 && ParallelExecutionEngine.ShouldRunParallel(count, options))
            {
                int workers = ParallelExecutionEngine.GetWorkerCount(count, options);
                ParallelExecutionEngine.Run(workers, options.CancellationToken,
                    new ExtractKeysAction<T, TKey>(items, keys, count, workers, keySelector, options.CancellationToken));
            }
            else
            {
                CancellationToken ct = options.CancellationToken;
                for (int i = 0; i < count; i++)
                {
                    if ((i & 255) == 0)
                        ct.ThrowIfCancellationRequested();
                    keys[i] = keySelector(items[i]);
                }
            }

            return keys;
        }
        catch
        {
            ArrayPool<TKey>.Shared.Return(keys, clearArray: RuntimeHelpers.IsReferenceOrContainsReferences<TKey>());
            throw;
        }
    }

    private static void SequentialSort<TComparer>(
        int[] indices,
        int[] scratch,
        int start,
        int length,
        TComparer comparer)
        where TComparer : IParallelIndexComparer
    {
        if (length <= 32)
        {
            InsertionSort(indices, start, length, comparer);
            return;
        }

        int mid = length >> 1;
        SequentialSort(indices, scratch, start, mid, comparer);
        SequentialSort(indices, scratch, start + mid, length - mid, comparer);
        Merge(indices, scratch, start, mid, length - mid, comparer);
    }

    private static void InsertionSort<TComparer>(
        int[] indices,
        int start,
        int length,
        TComparer comparer)
        where TComparer : IParallelIndexComparer
    {
        int end = start + length;
        for (int i = start + 1; i < end; i++)
        {
            int key = indices[i];
            int j = i - 1;
            while (j >= start && CompareStable(comparer, indices[j], key) > 0)
            {
                indices[j + 1] = indices[j];
                j--;
            }

            indices[j + 1] = key;
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static int CompareStable<TComparer>(TComparer comparer, int left, int right)
        where TComparer : IParallelIndexComparer
    {
        int cmp = comparer.Compare(left, right);
        if (cmp != 0)
            return cmp;

        return left < right ? -1 : (left > right ? 1 : 0);
    }

    private static void Merge<TComparer>(
        int[] indices,
        int[] scratch,
        int start,
        int leftLength,
        int rightLength,
        TComparer comparer)
        where TComparer : IParallelIndexComparer
    {
        int leftEnd = start + leftLength;
        int rightEnd = leftEnd + rightLength;

        if (CompareStable(comparer, indices[leftEnd - 1], indices[leftEnd]) <= 0)
            return;

        Array.Copy(indices, start, scratch, start, leftLength);

        int i = start;
        int j = leftEnd;
        int k = start;

        while (i < leftEnd && j < rightEnd)
        {
            if (CompareStable(comparer, scratch[i], indices[j]) <= 0)
                indices[k++] = scratch[i++];
            else
                indices[k++] = indices[j++];
        }

        while (i < leftEnd)
            indices[k++] = scratch[i++];
    }

    private static void ParallelMergeSort<TComparer>(
        int[] indices,
        int[] scratch,
        int count,
        int workerCount,
        TComparer comparer,
        CancellationToken ct)
        where TComparer : IParallelIndexComparer
    {
        int chunkCount = Math.Min(count / 256, workerCount * 2);
        if (chunkCount < 2)
        {
            SequentialSort(indices, scratch, 0, count, comparer);
            return;
        }

        // Round down to power of 2 or arbitrary chunk count with tree merge
        int[] boundaries = new int[chunkCount + 1];
        for (int c = 0; c <= chunkCount; c++)
            boundaries[c] = (int)((long)c * count / chunkCount);

        ParallelExecutionEngine.Run(Math.Min(workerCount, chunkCount), ct,
            new SortChunksAction<TComparer>(indices, scratch, boundaries, chunkCount, comparer, ct));

        int activeChunks = chunkCount;
        while (activeChunks > 1)
        {
            int pairCount = activeChunks / 2;
            ParallelExecutionEngine.Run(Math.Min(workerCount, pairCount), ct,
                new MergePairsAction<TComparer>(indices, scratch, boundaries, pairCount, comparer, ct));

            int nextChunks = 0;
            for (int p = 0; p < pairCount; p++)
                boundaries[nextChunks++] = boundaries[p * 2];

            if ((activeChunks & 1) != 0)
                boundaries[nextChunks++] = boundaries[activeChunks - 1];

            boundaries[nextChunks] = count;
            activeChunks = nextChunks;
        }
    }

    private readonly struct ExtractKeysAction<T, TKey>(
        T[] items,
        TKey[] keys,
        int count,
        int workerCount,
        Func<T, TKey> keySelector,
        CancellationToken ct) : IParallelWorkerAction
    {
        public void Execute(int workerId)
        {
            int start = (int)((long)workerId * count / workerCount);
            int end = (int)((long)(workerId + 1) * count / workerCount);
            for (int i = start; i < end; i++)
            {
                if ((i & 255) == 0)
                    ct.ThrowIfCancellationRequested();
                keys[i] = keySelector(items[i]);
            }
        }
    }

    private readonly struct SortChunksAction<TComparer>(
        int[] indices,
        int[] scratch,
        int[] boundaries,
        int chunkCount,
        TComparer comparer,
        CancellationToken ct) : IParallelWorkerAction
        where TComparer : IParallelIndexComparer
    {
        private readonly int[] _nextChunk = new int[1];

        public void Execute(int workerId)
        {
            while (true)
            {
                ct.ThrowIfCancellationRequested();
                int chunk = Interlocked.Increment(ref _nextChunk[0]) - 1;
                if (chunk >= chunkCount)
                    return;

                int start = boundaries[chunk];
                int length = boundaries[chunk + 1] - start;
                SequentialSort(indices, scratch, start, length, comparer);
            }
        }
    }

    private readonly struct MergePairsAction<TComparer>(
        int[] indices,
        int[] scratch,
        int[] boundaries,
        int pairCount,
        TComparer comparer,
        CancellationToken ct) : IParallelWorkerAction
        where TComparer : IParallelIndexComparer
    {
        private readonly int[] _nextPair = new int[1];

        public void Execute(int workerId)
        {
            while (true)
            {
                ct.ThrowIfCancellationRequested();
                int pair = Interlocked.Increment(ref _nextPair[0]) - 1;
                if (pair >= pairCount)
                    return;

                int start = boundaries[pair * 2];
                int mid = boundaries[pair * 2 + 1];
                int end = boundaries[pair * 2 + 2];
                Merge(indices, scratch, start, mid - start, end - mid, comparer);
            }
        }
    }

    private readonly struct ReorderAction<T>(
        T[] items,
        int[] indices,
        T[] result,
        int count,
        int workerCount) : IParallelWorkerAction
    {
        public void Execute(int workerId)
        {
            int start = (int)((long)workerId * count / workerCount);
            int end = (int)((long)(workerId + 1) * count / workerCount);
            for (int i = start; i < end; i++)
                result[i] = items[indices[i]];
        }
    }
}
