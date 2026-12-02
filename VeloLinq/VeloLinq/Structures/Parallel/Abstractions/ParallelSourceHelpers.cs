using System.Buffers;
using System.Runtime.CompilerServices;
using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Parallel.Abstractions;

internal sealed class MaterializedSliceSession<T> : IChunkedOrderedSession
{
    private int _nextWorker;
    private readonly int[] _assignedChunk;

    public T[] Items { get; }
    public int Count { get; }
    public int WorkerCount { get; }

    public MaterializedSliceSession(T[] items, int count, int workerCount)
    {
        Items = items;
        Count = count;
        WorkerCount = Math.Max(1, workerCount);
        _assignedChunk = new int[WorkerCount];
        Array.Fill(_assignedChunk, -1);
    }

    public void GetSliceRange(int workerId, out int start, out int count)
    {
        int sliceIndex = (uint)workerId < (uint)_assignedChunk.Length && _assignedChunk[workerId] >= 0
            ? _assignedChunk[workerId]
            : workerId;
        start = (int)((long)sliceIndex * Count / WorkerCount);
        int end = (int)((long)(sliceIndex + 1) * Count / WorkerCount);
        count = end - start;
    }

    public bool TryAcquireNextChunk(int workerId, CancellationToken ct, out long chunkId)
    {
        ct.ThrowIfCancellationRequested();
        int idx = Interlocked.Increment(ref _nextWorker) - 1;
        if (idx >= WorkerCount)
        {
            chunkId = 0;
            return false;
        }

        _assignedChunk[workerId] = idx;
        chunkId = idx;
        return true;
    }

    public void Dispose() { }
}

internal static class ParallelSourceHelpers
{
    internal static T[] ToArray<T, TSource, TEnumerator>(
        TSource source,
        ParallelQueryOptions options,
        bool forceOrdered = false)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        options.CancellationToken.ThrowIfCancellationRequested();

        SequenceInfo info = source.Info;
        if (info.IsKnownEmpty || info.ExactCount == 0)
            return [];

        bool ordered = forceOrdered || options.IsOrdered;

        if (source.CanSlice)
        {
            int total = source.SliceCount;
            if (total == 0)
                return [];

            if (!ParallelExecutionEngine.ShouldRunParallel(total, options))
                return ToArraySequential<T, TSource, TEnumerator>(source, info, options.CancellationToken);

            int workers = ParallelExecutionEngine.GetWorkerCount(total, options);

            if (info.ExactCount is int exactCount && exactCount == total)
            {
                T[] result = new T[exactCount];
                ParallelExecutionEngine.Run(workers, options.CancellationToken,
                    new ExactSliceToArrayAction<T, TSource, TEnumerator>(source, result, total, workers, options.CancellationToken));
                return result;
            }

            if (ordered)
            {
                int chunkCount = Math.Min(total, workers * 4);
                PooledBuffer<T>[] chunkBuffers = new PooledBuffer<T>[chunkCount];
                try
                {
                    ParallelExecutionEngine.Run(Math.Min(workers, chunkCount), options.CancellationToken,
                        new OrderedSliceToBuffersAction<T, TSource, TEnumerator>(
                            source, chunkBuffers, total, chunkCount, options.CancellationToken));

                    return MergeBuffersToExactArray(chunkBuffers);
                }
                finally
                {
                    DisposeBuffers(chunkBuffers);
                }
            }
            else
            {
                PooledBuffer<T>[] workerBuffers = new PooledBuffer<T>[workers];
                int chunkSize = Math.Max(64, total / (workers * 8));
                try
                {
                    ParallelExecutionEngine.Run(workers, options.CancellationToken,
                        new UnorderedSliceToBuffersAction<T, TSource, TEnumerator>(
                            source, workerBuffers, total, chunkSize, options.CancellationToken));

                    return MergeBuffersToExactArray(workerBuffers);
                }
                finally
                {
                    DisposeBuffers(workerBuffers);
                }
            }
        }

        if (!ParallelExecutionEngine.ShouldRunParallel(-1, options))
            return ToArraySequential<T, TSource, TEnumerator>(source, info, options.CancellationToken);

        int nonSliceWorkers = ParallelExecutionEngine.GetWorkerCount(-1, options);
        object? session = source.CreatePartitionSession(nonSliceWorkers, ordered);
        try
        {
            if (ordered)
            {
                if (session is IChunkedOrderedSession orderedSession)
                {
                    List<(long ChunkId, T[] RentedBuffer, int Count)>[] workerLists =
                        new List<(long ChunkId, T[] RentedBuffer, int Count)>[nonSliceWorkers];
                    try
                    {
                        ParallelExecutionEngine.Run(nonSliceWorkers, options.CancellationToken,
                            new OrderedChunkSessionToListsAction<T, TSource, TEnumerator>(
                                source, orderedSession, workerLists, options.CancellationToken));

                        return MergeOrderedChunkLists(workerLists);
                    }
                    finally
                    {
                        ReturnChunkLists(workerLists);
                    }
                }

                return ToArraySequential<T, TSource, TEnumerator>(source, info, options.CancellationToken);
            }
            else
            {
                PooledBuffer<T>[] workerBuffers = new PooledBuffer<T>[nonSliceWorkers];
                try
                {
                    ParallelExecutionEngine.Run(nonSliceWorkers, options.CancellationToken,
                        new PartitionToBuffersAction<T, TSource, TEnumerator>(
                            source, session, workerBuffers, options.CancellationToken));

                    return MergeBuffersToExactArray(workerBuffers);
                }
                finally
                {
                    DisposeBuffers(workerBuffers);
                }
            }
        }
        finally
        {
            if (session is IDisposable disposable)
                disposable.Dispose();
        }
    }

    internal static void MaterializePooled<T, TSource, TEnumerator>(
        TSource source,
        ParallelQueryOptions options,
        out T[] buffer,
        out int count,
        out bool isRented,
        bool forceOrdered = false)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        options.CancellationToken.ThrowIfCancellationRequested();

        SequenceInfo info = source.Info;
        if (info.IsKnownEmpty || info.ExactCount == 0)
        {
            buffer = [];
            count = 0;
            isRented = false;
            return;
        }

        if (source.CanSlice && info.ExactCount is int exactCount && exactCount == source.SliceCount)
        {
            buffer = ArrayPool<T>.Shared.Rent(exactCount);
            isRented = true;
            count = exactCount;
            try
            {
                if (!ParallelExecutionEngine.ShouldRunParallel(exactCount, options))
                {
                    TEnumerator enumerator = source.GetEnumerator();
                    int idx = 0;
                    CancellationToken ct = options.CancellationToken;
                    try
                    {
                        while (enumerator.MoveNext())
                        {
                            if ((idx & 255) == 0)
                                ct.ThrowIfCancellationRequested();
                            buffer[idx++] = enumerator.Current;
                        }
                    }
                    finally
                    {
                        enumerator.Dispose();
                    }
                }
                else
                {
                    int workers = ParallelExecutionEngine.GetWorkerCount(exactCount, options);
                    ParallelExecutionEngine.Run(workers, options.CancellationToken,
                        new ExactSliceToArrayAction<T, TSource, TEnumerator>(
                            source, buffer, exactCount, workers, options.CancellationToken));
                }

                return;
            }
            catch
            {
                ArrayPool<T>.Shared.Return(buffer, clearArray: RuntimeHelpers.IsReferenceOrContainsReferences<T>());
                throw;
            }
        }

        T[] exact = ToArray<T, TSource, TEnumerator>(source, options, forceOrdered);
        buffer = exact;
        count = exact.Length;
        isRented = false;
    }

    internal static void ReturnBuffer<T>(T[] buffer, bool isRented)
    {
        if (isRented && buffer.Length > 0)
            ArrayPool<T>.Shared.Return(buffer, clearArray: RuntimeHelpers.IsReferenceOrContainsReferences<T>());
    }

    internal static T[] ToArraySequential<T, TSource, TEnumerator>(
        TSource source,
        SequenceInfo info,
        CancellationToken ct)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        TEnumerator enumerator = source.GetEnumerator();
        if (ct.CanBeCanceled)
        {
            PooledBuffer<T> buf = new(Math.Max(1, info.ExactCount ?? info.UpperBound ?? 16));
            try
            {
                int i = 0;
                try
                {
                    while (enumerator.MoveNext())
                    {
                        if ((i++ & 255) == 0)
                            ct.ThrowIfCancellationRequested();
                        buf.Add(enumerator.Current);
                    }
                }
                finally
                {
                    enumerator.Dispose();
                }

                return buf.ToArray();
            }
            finally
            {
                buf.Dispose();
            }
        }

        return VeloTerminals.ToArray<T, TEnumerator>(ref enumerator, info);
    }

    internal static T[] MergeBuffersToExactArray<T>(PooledBuffer<T>[] buffers)
    {
        long totalLong = 0;
        for (int i = 0; i < buffers.Length; i++)
            totalLong += buffers[i].Count;

        int total = checked((int)totalLong);
        if (total == 0)
            return [];

        T[] result = new T[total];
        int offset = 0;
        for (int i = 0; i < buffers.Length; i++)
        {
            int c = buffers[i].Count;
            if (c > 0)
            {
                buffers[i].CopyTo(result, offset);
                offset += c;
            }
        }

        return result;
    }

    internal static void DisposeBuffers<T>(PooledBuffer<T>[] buffers)
    {
        for (int i = 0; i < buffers.Length; i++)
            buffers[i].Dispose();
    }

    private static T[] MergeOrderedChunkLists<T>(List<(long ChunkId, T[] RentedBuffer, int Count)>[] workerLists)
    {
        int totalChunks = 0;
        long totalItemsLong = 0;
        for (int w = 0; w < workerLists.Length; w++)
        {
            List<(long ChunkId, T[] RentedBuffer, int Count)>? list = workerLists[w];
            if (list is null)
                continue;

            totalChunks += list.Count;
            for (int i = 0; i < list.Count; i++)
                totalItemsLong += list[i].Count;
        }

        int totalItems = checked((int)totalItemsLong);
        if (totalItems == 0)
            return [];

        (long ChunkId, T[] RentedBuffer, int Count)[] flat = ArrayPool<(long, T[], int)>.Shared.Rent(totalChunks);
        try
        {
            int pos = 0;
            for (int w = 0; w < workerLists.Length; w++)
            {
                List<(long ChunkId, T[] RentedBuffer, int Count)>? list = workerLists[w];
                if (list is null)
                    continue;

                for (int i = 0; i < list.Count; i++)
                    flat[pos++] = list[i];
            }

            Array.Sort(flat, 0, totalChunks, ChunkIdComparer<T>.Instance);

            T[] result = new T[totalItems];
            int offset = 0;
            for (int i = 0; i < totalChunks; i++)
            {
                int count = flat[i].Count;
                if (count > 0)
                {
                    Array.Copy(flat[i].RentedBuffer, 0, result, offset, count);
                    offset += count;
                }
            }

            return result;
        }
        finally
        {
            ArrayPool<(long, T[], int)>.Shared.Return(flat, clearArray: true);
        }
    }

    private static void ReturnChunkLists<T>(List<(long ChunkId, T[] RentedBuffer, int Count)>[] workerLists)
    {
        bool clear = RuntimeHelpers.IsReferenceOrContainsReferences<T>();
        for (int w = 0; w < workerLists.Length; w++)
        {
            List<(long ChunkId, T[] RentedBuffer, int Count)>? list = workerLists[w];
            if (list is null)
                continue;

            for (int i = 0; i < list.Count; i++)
                ArrayPool<T>.Shared.Return(list[i].RentedBuffer, clearArray: clear);
        }
    }

    private sealed class ChunkIdComparer<T> : IComparer<(long ChunkId, T[] RentedBuffer, int Count)>
    {
        public static readonly ChunkIdComparer<T> Instance = new();

        public int Compare((long ChunkId, T[] RentedBuffer, int Count) x, (long ChunkId, T[] RentedBuffer, int Count) y)
            => x.ChunkId.CompareTo(y.ChunkId);
    }

    private readonly struct ExactSliceToArrayAction<T, TSource, TEnumerator>(
        TSource source,
        T[] destination,
        int total,
        int workerCount,
        CancellationToken ct) : IParallelWorkerAction
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        public void Execute(int workerId)
        {
            int start = (int)((long)workerId * total / workerCount);
            int end = (int)((long)(workerId + 1) * total / workerCount);
            int len = end - start;
            if (len <= 0)
                return;

            TEnumerator enumerator = source.GetSliceEnumerator(start, len);
            int index = start;
            try
            {
                while (enumerator.MoveNext())
                {
                    if ((index & 255) == 0)
                        ct.ThrowIfCancellationRequested();
                    destination[index++] = enumerator.Current;
                }
            }
            finally
            {
                enumerator.Dispose();
            }
        }
    }

    private readonly struct OrderedSliceToBuffersAction<T, TSource, TEnumerator>(
        TSource source,
        PooledBuffer<T>[] chunkBuffers,
        int total,
        int chunkCount,
        CancellationToken ct) : IParallelWorkerAction
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        private readonly int[] _nextChunk = new int[1];

        public void Execute(int workerId)
        {
            while (true)
            {
                ct.ThrowIfCancellationRequested();
                int chunkId = Interlocked.Increment(ref _nextChunk[0]) - 1;
                if (chunkId >= chunkCount)
                    return;

                int start = (int)((long)chunkId * total / chunkCount);
                int end = (int)((long)(chunkId + 1) * total / chunkCount);
                int len = end - start;
                if (len <= 0)
                    continue;

                PooledBuffer<T> buffer = new(Math.Min(len, 256));
                TEnumerator enumerator = source.GetSliceEnumerator(start, len);
                try
                {
                    int i = 0;
                    while (enumerator.MoveNext())
                    {
                        if ((i++ & 255) == 0)
                            ct.ThrowIfCancellationRequested();
                        buffer.Add(enumerator.Current);
                    }

                    chunkBuffers[chunkId] = buffer;
                }
                catch
                {
                    buffer.Dispose();
                    throw;
                }
                finally
                {
                    enumerator.Dispose();
                }
            }
        }
    }

    private readonly struct UnorderedSliceToBuffersAction<T, TSource, TEnumerator>(
        TSource source,
        PooledBuffer<T>[] workerBuffers,
        int total,
        int chunkSize,
        CancellationToken ct) : IParallelWorkerAction
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        private readonly int[] _nextOffset = new int[1];

        public void Execute(int workerId)
        {
            PooledBuffer<T> buffer = new(Math.Min(total, 256));
            try
            {
                while (true)
                {
                    ct.ThrowIfCancellationRequested();
                    int end = Interlocked.Add(ref _nextOffset[0], chunkSize);
                    int start = end - chunkSize;
                    if (start >= total)
                        break;

                    int len = Math.Min(chunkSize, total - start);
                    TEnumerator enumerator = source.GetSliceEnumerator(start, len);
                    try
                    {
                        int i = 0;
                        while (enumerator.MoveNext())
                        {
                            if ((i++ & 255) == 0)
                                ct.ThrowIfCancellationRequested();
                            buffer.Add(enumerator.Current);
                        }
                    }
                    finally
                    {
                        enumerator.Dispose();
                    }
                }

                workerBuffers[workerId] = buffer;
            }
            catch
            {
                buffer.Dispose();
                throw;
            }
        }
    }

    private readonly struct PartitionToBuffersAction<T, TSource, TEnumerator>(
        TSource source,
        object? session,
        PooledBuffer<T>[] workerBuffers,
        CancellationToken ct) : IParallelWorkerAction
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        public void Execute(int workerId)
        {
            PooledBuffer<T> buffer = new(64);
            TEnumerator enumerator = source.GetPartitionEnumerator(workerId, session);
            try
            {
                int i = 0;
                try
                {
                    while (enumerator.MoveNext())
                    {
                        if ((i++ & 255) == 0)
                            ct.ThrowIfCancellationRequested();
                        buffer.Add(enumerator.Current);
                    }
                }
                finally
                {
                    enumerator.Dispose();
                }

                workerBuffers[workerId] = buffer;
            }
            catch
            {
                buffer.Dispose();
                throw;
            }
        }
    }

    private readonly struct OrderedChunkSessionToListsAction<T, TSource, TEnumerator>(
        TSource source,
        IChunkedOrderedSession session,
        List<(long ChunkId, T[] RentedBuffer, int Count)>[] workerLists,
        CancellationToken ct) : IParallelWorkerAction
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        public void Execute(int workerId)
        {
            List<(long ChunkId, T[] RentedBuffer, int Count)> list = [];
            workerLists[workerId] = list;

            while (session.TryAcquireNextChunk(workerId, ct, out long chunkId))
            {
                PooledBuffer<T> local = new(64);
                TEnumerator enumerator = source.GetPartitionEnumerator(workerId, session);
                try
                {
                    try
                    {
                        while (enumerator.MoveNext())
                            local.Add(enumerator.Current);
                    }
                    finally
                    {
                        enumerator.Dispose();
                    }

                    if (local.Count > 0)
                    {
                        T[] rented = ArrayPool<T>.Shared.Rent(local.Count);
                        local.CopyTo(rented, 0);
                        list.Add((chunkId, rented, local.Count));
                    }
                }
                finally
                {
                    local.Dispose();
                }
            }
        }
    }
}
