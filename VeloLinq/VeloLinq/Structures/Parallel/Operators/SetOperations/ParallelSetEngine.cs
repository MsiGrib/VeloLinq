using System.Buffers;
using System.Runtime.CompilerServices;
using VeloLinq.Interfaces;
using VeloLinq.Structures.Parallel.Abstractions;

namespace VeloLinq.Structures.Parallel.Operators;

internal static class ParallelSetEngine
{
    internal static T[] Distinct<T, TSource, TEnumerator>(
        TSource source,
        IEqualityComparer<T>? comparer,
        ParallelQueryOptions options)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        options.CancellationToken.ThrowIfCancellationRequested();

        if (source.Info.IsKnownEmpty || source.Info.ExactCount == 0)
            return [];

        IEqualityComparer<T> cmp = comparer ?? EqualityComparer<T>.Default;

        if (!ParallelExecutionEngine.ShouldRunParallel(source.CanSlice ? source.SliceCount : -1, options))
            return DistinctSequential<T, TSource, TEnumerator>(source, cmp, options.CancellationToken);

        if (options.IsOrdered)
            return DistinctOrderedParallel<T, TSource, TEnumerator>(source, cmp, options);

        return DistinctUnorderedParallel<T, TSource, TEnumerator>(source, cmp, options);
    }

    internal static T[] Union<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>(
        TFirstSource first,
        TSecondSource second,
        IEqualityComparer<T>? comparer,
        ParallelQueryOptions options)
        where TFirstSource : struct, IVeloParallelSource<T, TFirstEnumerator>
        where TFirstEnumerator : struct, IVeloEnumerator<T>
        where TSecondSource : struct, IVeloParallelSource<T, TSecondEnumerator>
        where TSecondEnumerator : struct, IVeloEnumerator<T>
    {
        var concat = new ParallelConcatSource<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>(
            first, second, options);
        return Distinct<T, ParallelConcatSource<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>,
            ParallelConcatEnumerator<T, TFirstEnumerator, TSecondEnumerator>>(concat, comparer, options);
    }

    internal static T[] Except<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>(
        TFirstSource first,
        TSecondSource second,
        IEqualityComparer<T>? comparer,
        ParallelQueryOptions options)
        where TFirstSource : struct, IVeloParallelSource<T, TFirstEnumerator>
        where TFirstEnumerator : struct, IVeloEnumerator<T>
        where TSecondSource : struct, IVeloParallelSource<T, TSecondEnumerator>
        where TSecondEnumerator : struct, IVeloEnumerator<T>
    {
        options.CancellationToken.ThrowIfCancellationRequested();

        if (first.Info.IsKnownEmpty || first.Info.ExactCount == 0)
            return [];

        IEqualityComparer<T> cmp = comparer ?? EqualityComparer<T>.Default;
        HashSet<T> excludeSet = BuildHashSet<T, TSecondSource, TSecondEnumerator>(second, cmp, options);

        if (!ParallelExecutionEngine.ShouldRunParallel(first.CanSlice ? first.SliceCount : -1, options))
            return FilterAndDistinctSequential<T, TFirstSource, TFirstEnumerator>(
                first, excludeSet, keepMatching: false, cmp, options.CancellationToken);

        return FilterAndDistinctParallel<T, TFirstSource, TFirstEnumerator>(
            first, excludeSet, keepMatching: false, cmp, options);
    }

    internal static T[] Intersect<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>(
        TFirstSource first,
        TSecondSource second,
        IEqualityComparer<T>? comparer,
        ParallelQueryOptions options)
        where TFirstSource : struct, IVeloParallelSource<T, TFirstEnumerator>
        where TFirstEnumerator : struct, IVeloEnumerator<T>
        where TSecondSource : struct, IVeloParallelSource<T, TSecondEnumerator>
        where TSecondEnumerator : struct, IVeloEnumerator<T>
    {
        options.CancellationToken.ThrowIfCancellationRequested();

        if (first.Info.IsKnownEmpty || first.Info.ExactCount == 0
            || second.Info.IsKnownEmpty || second.Info.ExactCount == 0)
        {
            return [];
        }

        IEqualityComparer<T> cmp = comparer ?? EqualityComparer<T>.Default;
        HashSet<T> includeSet = BuildHashSet<T, TSecondSource, TSecondEnumerator>(second, cmp, options);
        if (includeSet.Count == 0)
            return [];

        if (!ParallelExecutionEngine.ShouldRunParallel(first.CanSlice ? first.SliceCount : -1, options))
            return FilterAndDistinctSequential<T, TFirstSource, TFirstEnumerator>(
                first, includeSet, keepMatching: true, cmp, options.CancellationToken);

        return FilterAndDistinctParallel<T, TFirstSource, TFirstEnumerator>(
            first, includeSet, keepMatching: true, cmp, options);
    }

    private static HashSet<T> BuildHashSet<T, TSource, TEnumerator>(
        TSource source,
        IEqualityComparer<T> comparer,
        ParallelQueryOptions options)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        ParallelSourceHelpers.MaterializePooled<T, TSource, TEnumerator>(
            source, options, out T[] buf, out int count, out bool isRented);
        try
        {
            HashSet<T> set = new(count, comparer);
            CancellationToken ct = options.CancellationToken;
            for (int i = 0; i < count; i++)
            {
                if ((i & 255) == 0)
                    ct.ThrowIfCancellationRequested();
                set.Add(buf[i]);
            }

            return set;
        }
        finally
        {
            ParallelSourceHelpers.ReturnBuffer(buf, isRented);
        }
    }

    private static T[] DistinctSequential<T, TSource, TEnumerator>(
        TSource source,
        IEqualityComparer<T> comparer,
        CancellationToken ct)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        HashSet<T> set = new(comparer);
        PooledBuffer<T> output = new(Math.Max(16, source.Info.ExactCount ?? source.Info.UpperBound ?? 16));
        TEnumerator enumerator = source.GetEnumerator();
        try
        {
            try
            {
                int i = 0;
                while (enumerator.MoveNext())
                {
                    if ((i++ & 255) == 0)
                        ct.ThrowIfCancellationRequested();

                    T item = enumerator.Current;
                    if (set.Add(item))
                        output.Add(item);
                }
            }
            finally
            {
                enumerator.Dispose();
            }

            return output.ToArray();
        }
        finally
        {
            output.Dispose();
        }
    }

    private static T[] FilterAndDistinctSequential<T, TSource, TEnumerator>(
        TSource source,
        HashSet<T> filterSet,
        bool keepMatching,
        IEqualityComparer<T> comparer,
        CancellationToken ct)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        HashSet<T> seen = new(comparer);
        PooledBuffer<T> output = new(16);
        TEnumerator enumerator = source.GetEnumerator();
        try
        {
            try
            {
                int i = 0;
                while (enumerator.MoveNext())
                {
                    if ((i++ & 255) == 0)
                        ct.ThrowIfCancellationRequested();

                    T item = enumerator.Current;
                    if (filterSet.Contains(item) == keepMatching && seen.Add(item))
                        output.Add(item);
                }
            }
            finally
            {
                enumerator.Dispose();
            }

            return output.ToArray();
        }
        finally
        {
            output.Dispose();
        }
    }

    private static T[] DistinctUnorderedParallel<T, TSource, TEnumerator>(
        TSource source,
        IEqualityComparer<T> comparer,
        ParallelQueryOptions options)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        int workers = ParallelExecutionEngine.GetWorkerCount(source.CanSlice ? source.SliceCount : -1, options);
        PooledBuffer<T>[] partitionedBuckets = new PooledBuffer<T>[workers * workers];
        PooledBuffer<T>[] resultBuckets = new PooledBuffer<T>[workers];

        object? session = source.CanSlice ? null : source.CreatePartitionSession(workers, ordered: false);
        try
        {
            ParallelExecutionEngine.Run(workers, options.CancellationToken,
                new HashPartitionAction<T, TSource, TEnumerator>(
                    source, session, partitionedBuckets, workers, comparer, null, false, options.CancellationToken));

            ParallelExecutionEngine.Run(workers, options.CancellationToken,
                new DeduplicateBucketsAction<T>(partitionedBuckets, resultBuckets, workers, comparer, options.CancellationToken));

            return ParallelSourceHelpers.MergeBuffersToExactArray(resultBuckets);
        }
        finally
        {
            if (session is IDisposable d)
                d.Dispose();
            ParallelSourceHelpers.DisposeBuffers(partitionedBuckets);
            ParallelSourceHelpers.DisposeBuffers(resultBuckets);
        }
    }

    private static T[] DistinctOrderedParallel<T, TSource, TEnumerator>(
        TSource source,
        IEqualityComparer<T> comparer,
        ParallelQueryOptions options)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        return FilterAndDistinctOrderedParallel<T, TSource, TEnumerator>(
            source, filterSet: null, keepMatching: false, comparer, options);
    }

    private static T[] FilterAndDistinctParallel<T, TSource, TEnumerator>(
        TSource source,
        HashSet<T> filterSet,
        bool keepMatching,
        IEqualityComparer<T> comparer,
        ParallelQueryOptions options)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        if (options.IsOrdered)
        {
            return FilterAndDistinctOrderedParallel<T, TSource, TEnumerator>(
                source, filterSet, keepMatching, comparer, options);
        }

        int workers = ParallelExecutionEngine.GetWorkerCount(source.CanSlice ? source.SliceCount : -1, options);
        PooledBuffer<T>[] partitionedBuckets = new PooledBuffer<T>[workers * workers];
        PooledBuffer<T>[] resultBuckets = new PooledBuffer<T>[workers];

        object? session = source.CanSlice ? null : source.CreatePartitionSession(workers, ordered: false);
        try
        {
            ParallelExecutionEngine.Run(workers, options.CancellationToken,
                new HashPartitionAction<T, TSource, TEnumerator>(
                    source, session, partitionedBuckets, workers, comparer, filterSet, keepMatching, options.CancellationToken));

            ParallelExecutionEngine.Run(workers, options.CancellationToken,
                new DeduplicateBucketsAction<T>(partitionedBuckets, resultBuckets, workers, comparer, options.CancellationToken));

            return ParallelSourceHelpers.MergeBuffersToExactArray(resultBuckets);
        }
        finally
        {
            if (session is IDisposable d)
                d.Dispose();
            ParallelSourceHelpers.DisposeBuffers(partitionedBuckets);
            ParallelSourceHelpers.DisposeBuffers(resultBuckets);
        }
    }

    private static T[] FilterAndDistinctOrderedParallel<T, TSource, TEnumerator>(
        TSource source,
        HashSet<T>? filterSet,
        bool keepMatching,
        IEqualityComparer<T> comparer,
        ParallelQueryOptions options)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        ParallelSourceHelpers.MaterializePooled<T, TSource, TEnumerator>(
            source, options, out T[] items, out int count, out bool isRented, forceOrdered: true);
        if (count == 0)
            return [];

        try
        {
            int workers = ParallelExecutionEngine.GetWorkerCount(count, options);
            PooledBuffer<(T Item, int Index)>[] partitionedBuckets = new PooledBuffer<(T, int)>[workers * workers];
            PooledBuffer<(T Item, int Index)>[] resultBuckets = new PooledBuffer<(T, int)>[workers];

            try
            {
                ParallelExecutionEngine.Run(workers, options.CancellationToken,
                    new IndexedHashPartitionAction<T>(
                        items, count, partitionedBuckets, workers, comparer, filterSet, keepMatching, options.CancellationToken));

                ParallelExecutionEngine.Run(workers, options.CancellationToken,
                    new OrderedDeduplicateBucketsAction<T>(
                        partitionedBuckets, resultBuckets, workers, comparer, options.CancellationToken));

                int total = 0;
                for (int i = 0; i < resultBuckets.Length; i++)
                    total += resultBuckets[i].Count;

                if (total == 0)
                    return [];

                (T Item, int Index)[] combined = ArrayPool<(T, int)>.Shared.Rent(total);
                try
                {
                    int offset = 0;
                    for (int i = 0; i < resultBuckets.Length; i++)
                    {
                        int c = resultBuckets[i].Count;
                        if (c > 0)
                        {
                            resultBuckets[i].CopyTo(combined, offset);
                            offset += c;
                        }
                    }

                    Array.Sort(combined, 0, total, IndexedItemComparer<T>.Instance);

                    T[] result = new T[total];
                    for (int i = 0; i < total; i++)
                        result[i] = combined[i].Item;

                    return result;
                }
                finally
                {
                    ArrayPool<(T, int)>.Shared.Return(combined, clearArray: RuntimeHelpers.IsReferenceOrContainsReferences<T>());
                }
            }
            finally
            {
                ParallelSourceHelpers.DisposeBuffers(partitionedBuckets);
                ParallelSourceHelpers.DisposeBuffers(resultBuckets);
            }
        }
        finally
        {
            ParallelSourceHelpers.ReturnBuffer(items, isRented);
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static int GetBucket<T>(T item, IEqualityComparer<T> comparer, int bucketCount)
    {
        int hash = item is null ? 0 : (comparer.GetHashCode(item) & 0x7FFFFFFF);
        return hash % bucketCount;
    }

    private sealed class IndexedItemComparer<T> : IComparer<(T Item, int Index)>
    {
        public static readonly IndexedItemComparer<T> Instance = new();
        public int Compare((T Item, int Index) x, (T Item, int Index) y) => x.Index.CompareTo(y.Index);
    }

    private readonly struct HashPartitionAction<T, TSource, TEnumerator>(
        TSource source,
        object? session,
        PooledBuffer<T>[] buckets,
        int workers,
        IEqualityComparer<T> comparer,
        HashSet<T>? filterSet,
        bool keepMatching,
        CancellationToken ct) : IParallelWorkerAction
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        public void Execute(int workerId)
        {
            TEnumerator enumerator;
            if (source.CanSlice)
            {
                int total = source.SliceCount;
                int start = (int)((long)workerId * total / workers);
                int end = (int)((long)(workerId + 1) * total / workers);
                enumerator = source.GetSliceEnumerator(start, end - start);
            }
            else
            {
                enumerator = source.GetPartitionEnumerator(workerId, session);
            }

            int baseIdx = workerId * workers;
            try
            {
                int i = 0;
                while (enumerator.MoveNext())
                {
                    if ((i++ & 255) == 0)
                        ct.ThrowIfCancellationRequested();

                    T item = enumerator.Current;
                    if (filterSet is not null && filterSet.Contains(item) != keepMatching)
                        continue;

                    int b = GetBucket(item, comparer, workers);
                    buckets[baseIdx + b].Add(item);
                }
            }
            finally
            {
                enumerator.Dispose();
            }
        }
    }

    private readonly struct DeduplicateBucketsAction<T>(
        PooledBuffer<T>[] partitionedBuckets,
        PooledBuffer<T>[] resultBuckets,
        int workers,
        IEqualityComparer<T> comparer,
        CancellationToken ct) : IParallelWorkerAction
    {
        public void Execute(int workerId)
        {
            HashSet<T> seen = new(comparer);
            PooledBuffer<T> outBuf = new(16);
            try
            {
                for (int w = 0; w < workers; w++)
                {
                    ReadOnlySpan<T> span = partitionedBuckets[w * workers + workerId].Span;
                    for (int i = 0; i < span.Length; i++)
                    {
                        if ((i & 255) == 0)
                            ct.ThrowIfCancellationRequested();

                        T item = span[i];
                        if (seen.Add(item))
                            outBuf.Add(item);
                    }
                }

                resultBuckets[workerId] = outBuf;
            }
            catch
            {
                outBuf.Dispose();
                throw;
            }
        }
    }

    private readonly struct IndexedHashPartitionAction<T>(
        T[] items,
        int count,
        PooledBuffer<(T Item, int Index)>[] buckets,
        int workers,
        IEqualityComparer<T> comparer,
        HashSet<T>? filterSet,
        bool keepMatching,
        CancellationToken ct) : IParallelWorkerAction
    {
        public void Execute(int workerId)
        {
            int start = (int)((long)workerId * count / workers);
            int end = (int)((long)(workerId + 1) * count / workers);
            int baseIdx = workerId * workers;

            for (int i = start; i < end; i++)
            {
                if ((i & 255) == 0)
                    ct.ThrowIfCancellationRequested();

                T item = items[i];
                if (filterSet is not null && filterSet.Contains(item) != keepMatching)
                    continue;

                int b = GetBucket(item, comparer, workers);
                buckets[baseIdx + b].Add((item, i));
            }
        }
    }

    private readonly struct OrderedDeduplicateBucketsAction<T>(
        PooledBuffer<(T Item, int Index)>[] partitionedBuckets,
        PooledBuffer<(T Item, int Index)>[] resultBuckets,
        int workers,
        IEqualityComparer<T> comparer,
        CancellationToken ct) : IParallelWorkerAction
    {
        public void Execute(int workerId)
        {
            Dictionary<Structures.Abstractions.KeyWrapper<T>, int> firstIndices = new(
                new Structures.Abstractions.KeyWrapperComparer<T>(comparer));
            bool hasNull = false;
            int nullIndex = int.MaxValue;
            T nullItem = default!;

            for (int w = 0; w < workers; w++)
            {
                ReadOnlySpan<(T Item, int Index)> span = partitionedBuckets[w * workers + workerId].Span;
                for (int i = 0; i < span.Length; i++)
                {
                    if ((i & 255) == 0)
                        ct.ThrowIfCancellationRequested();

                    (T item, int index) = span[i];
                    if (item is null)
                    {
                        if (!hasNull || index < nullIndex)
                        {
                            hasNull = true;
                            nullIndex = index;
                            nullItem = item;
                        }
                    }
                    else
                    {
                        var key = new Structures.Abstractions.KeyWrapper<T>(item);
                        if (!firstIndices.TryGetValue(key, out int existing) || index < existing)
                            firstIndices[key] = index;
                    }
                }
            }

            PooledBuffer<(T Item, int Index)> outBuf = new(firstIndices.Count + (hasNull ? 1 : 0));
            try
            {
                if (hasNull)
                    outBuf.Add((nullItem, nullIndex));

                foreach (KeyValuePair<Structures.Abstractions.KeyWrapper<T>, int> kvp in firstIndices)
                    outBuf.Add((kvp.Key.Value, kvp.Value));

                resultBuckets[workerId] = outBuf;
            }
            catch
            {
                outBuf.Dispose();
                throw;
            }
        }
    }
}
