using System.Buffers;
using System.Runtime.CompilerServices;
using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Parallel.Abstractions;

namespace VeloLinq.Structures.Parallel.Operators;

internal static class ParallelGroupingAndJoinEngine
{
    internal static IGrouping<TKey, TElement>[] ExecuteGroupBy<T, TKey, TElement, TSource, TEnumerator>(
        TSource source,
        Func<T, TKey> keySelector,
        Func<T, TElement> elementSelector,
        IEqualityComparer<TKey>? comparer,
        ParallelQueryOptions options)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        options.CancellationToken.ThrowIfCancellationRequested();

        if (source.Info.IsKnownEmpty || source.Info.ExactCount == 0)
            return [];

        if (!ParallelExecutionEngine.ShouldRunParallel(source.CanSlice ? source.SliceCount : -1, options)
            || options.IsOrdered)
        {
            LookupCache<TKey, TElement> cache = BuildSequentialLookup<T, TKey, TElement, TSource, TEnumerator>(
                source, keySelector, elementSelector, comparer, options);

            IReadOnlyList<VeloGrouping<TKey, TElement>> groups = cache.Groups;
            if (groups.Count == 0)
                return [];

            var result = new IGrouping<TKey, TElement>[groups.Count];
            for (int i = 0; i < groups.Count; i++)
                result[i] = groups[i];
            return result;
        }

        LookupCache<TKey, TElement>[] caches = BuildParallelBucketedLookups<T, TKey, TElement, TSource, TEnumerator>(
            source, keySelector, elementSelector, comparer, options);

        int totalGroups = 0;
        for (int i = 0; i < caches.Length; i++)
            totalGroups += caches[i].Groups.Count;

        if (totalGroups == 0)
            return [];

        var allGroups = new IGrouping<TKey, TElement>[totalGroups];
        int offset = 0;
        for (int i = 0; i < caches.Length; i++)
        {
            IReadOnlyList<VeloGrouping<TKey, TElement>> bucketGroups = caches[i].Groups;
            for (int j = 0; j < bucketGroups.Count; j++)
                allGroups[offset++] = bucketGroups[j];
        }

        return allGroups;
    }

    internal static TResult[] ExecuteGroupByResult<T, TKey, TElement, TResult, TSource, TEnumerator>(
        TSource source,
        Func<T, TKey> keySelector,
        Func<T, TElement> elementSelector,
        Func<TKey, IEnumerable<TElement>, TResult> resultSelector,
        IEqualityComparer<TKey>? comparer,
        ParallelQueryOptions options)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        IGrouping<TKey, TElement>[] groups = ExecuteGroupBy<T, TKey, TElement, TSource, TEnumerator>(
            source, keySelector, elementSelector, comparer, options);

        if (groups.Length == 0)
            return [];

        TResult[] results = new TResult[groups.Length];
        if (groups.Length >= 64 && ParallelExecutionEngine.ShouldRunParallel(groups.Length, options))
        {
            int workers = ParallelExecutionEngine.GetWorkerCount(groups.Length, options);
            ParallelExecutionEngine.Run(workers, options.CancellationToken,
                new ProjectGroupsAction<TKey, TElement, TResult>(groups, results, workers, resultSelector, options.CancellationToken));
        }
        else
        {
            CancellationToken ct = options.CancellationToken;
            for (int i = 0; i < groups.Length; i++)
            {
                if ((i & 255) == 0)
                    ct.ThrowIfCancellationRequested();
                IGrouping<TKey, TElement> g = groups[i];
                results[i] = resultSelector(g.Key, g);
            }
        }

        return results;
    }

    internal static ILookup<TKey, TElement> ExecuteToLookup<T, TKey, TElement, TSource, TEnumerator>(
        TSource source,
        Func<T, TKey> keySelector,
        Func<T, TElement> elementSelector,
        IEqualityComparer<TKey>? comparer,
        ParallelQueryOptions options)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        options.CancellationToken.ThrowIfCancellationRequested();

        if (source.Info.IsKnownEmpty || source.Info.ExactCount == 0)
            return new VeloLookup<TKey, TElement>(new LookupCache<TKey, TElement>(comparer));

        if (!ParallelExecutionEngine.ShouldRunParallel(source.CanSlice ? source.SliceCount : -1, options)
            || options.IsOrdered)
        {
            LookupCache<TKey, TElement> cache = BuildSequentialLookup<T, TKey, TElement, TSource, TEnumerator>(
                source, keySelector, elementSelector, comparer, options);
            return new VeloLookup<TKey, TElement>(cache);
        }

        LookupCache<TKey, TElement>[] caches = BuildParallelBucketedLookups<T, TKey, TElement, TSource, TEnumerator>(
            source, keySelector, elementSelector, comparer, options);

        return new ParallelBucketedLookup<TKey, TElement>(caches, comparer);
    }

    internal static TResult[] ExecuteJoin<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>(
        TOuterSource outer,
        TInnerSource inner,
        Func<TOuter, TKey> outerKeySelector,
        Func<TInner, TKey> innerKeySelector,
        Func<TOuter, TInner, TResult> resultSelector,
        IEqualityComparer<TKey>? comparer,
        ParallelQueryOptions options)
        where TOuterSource : struct, IVeloParallelSource<TOuter, TOuterEnumerator>
        where TOuterEnumerator : struct, IVeloEnumerator<TOuter>
        where TInnerSource : struct, IVeloParallelSource<TInner, TInnerEnumerator>
        where TInnerEnumerator : struct, IVeloEnumerator<TInner>
    {
        options.CancellationToken.ThrowIfCancellationRequested();

        if (outer.Info.IsKnownEmpty || outer.Info.ExactCount == 0
            || inner.Info.IsKnownEmpty || inner.Info.ExactCount == 0)
        {
            return [];
        }

        LookupCache<TKey, TInner> innerLookup = BuildJoinInnerLookup<TInner, TKey, TInnerSource, TInnerEnumerator>(
            inner, innerKeySelector, comparer, options);

        if (innerLookup.Groups.Count == 0)
            return [];

        if (!ParallelExecutionEngine.ShouldRunParallel(outer.CanSlice ? outer.SliceCount : -1, options))
        {
            PooledBuffer<TResult> output = new(16);
            TEnumeratorWrapper<TOuter, TOuterEnumerator> outerEnum = new(outer.GetEnumerator());
            try
            {
                try
                {
                    int i = 0;
                    CancellationToken ct = options.CancellationToken;
                    while (outerEnum.Enumerator.MoveNext())
                    {
                        if ((i++ & 255) == 0)
                            ct.ThrowIfCancellationRequested();

                        TOuter outerItem = outerEnum.Enumerator.Current;
                        TKey key = outerKeySelector(outerItem);
                        if (key is null)
                            continue;

                        if (innerLookup.TryGet(key, out VeloGrouping<TKey, TInner>? group) && group is not null)
                        {
                            List<TInner> items = group.Items;
                            for (int j = 0; j < items.Count; j++)
                                output.Add(resultSelector(outerItem, items[j]));
                        }
                    }
                }
                finally
                {
                    outerEnum.Enumerator.Dispose();
                }

                return output.ToArray();
            }
            finally
            {
                output.Dispose();
            }
        }

        if (options.IsOrdered)
        {
            ParallelSourceHelpers.MaterializePooled<TOuter, TOuterSource, TOuterEnumerator>(
                outer, options, out TOuter[] outerItems, out int count, out bool isRented, forceOrdered: true);
            if (count == 0)
                return [];

            try
            {
                int workers = ParallelExecutionEngine.GetWorkerCount(count, options);
                int chunkCount = Math.Min(count, workers * 4);
                PooledBuffer<TResult>[] chunkBuffers = new PooledBuffer<TResult>[chunkCount];
                try
                {
                    ParallelExecutionEngine.Run(Math.Min(workers, chunkCount), options.CancellationToken,
                        new OrderedJoinChunksAction<TOuter, TInner, TKey, TResult>(
                            outerItems, count, chunkCount, innerLookup, outerKeySelector, resultSelector,
                            chunkBuffers, options.CancellationToken));

                    return ParallelSourceHelpers.MergeBuffersToExactArray(chunkBuffers);
                }
                finally
                {
                    ParallelSourceHelpers.DisposeBuffers(chunkBuffers);
                }
            }
            finally
            {
                ParallelSourceHelpers.ReturnBuffer(outerItems, isRented);
            }
        }
        else
        {
            int workers = ParallelExecutionEngine.GetWorkerCount(outer.CanSlice ? outer.SliceCount : -1, options);
            PooledBuffer<TResult>[] workerBuffers = new PooledBuffer<TResult>[workers];
            object? session = outer.CanSlice ? null : outer.CreatePartitionSession(workers, ordered: false);
            try
            {
                ParallelExecutionEngine.Run(workers, options.CancellationToken,
                    new UnorderedJoinAction<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator>(
                        outer, session, workers, innerLookup, outerKeySelector, resultSelector,
                        workerBuffers, options.CancellationToken));

                return ParallelSourceHelpers.MergeBuffersToExactArray(workerBuffers);
            }
            finally
            {
                if (session is IDisposable d)
                    d.Dispose();
                ParallelSourceHelpers.DisposeBuffers(workerBuffers);
            }
        }
    }

    internal static TResult[] ExecuteGroupJoin<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>(
        TOuterSource outer,
        TInnerSource inner,
        Func<TOuter, TKey> outerKeySelector,
        Func<TInner, TKey> innerKeySelector,
        Func<TOuter, IEnumerable<TInner>, TResult> resultSelector,
        IEqualityComparer<TKey>? comparer,
        ParallelQueryOptions options)
        where TOuterSource : struct, IVeloParallelSource<TOuter, TOuterEnumerator>
        where TOuterEnumerator : struct, IVeloEnumerator<TOuter>
        where TInnerSource : struct, IVeloParallelSource<TInner, TInnerEnumerator>
        where TInnerEnumerator : struct, IVeloEnumerator<TInner>
    {
        options.CancellationToken.ThrowIfCancellationRequested();

        if (outer.Info.IsKnownEmpty || outer.Info.ExactCount == 0)
            return [];

        LookupCache<TKey, TInner> innerLookup = BuildJoinInnerLookup<TInner, TKey, TInnerSource, TInnerEnumerator>(
            inner, innerKeySelector, comparer, options);

        if (!ParallelExecutionEngine.ShouldRunParallel(outer.CanSlice ? outer.SliceCount : -1, options))
        {
            PooledBuffer<TResult> output = new(Math.Max(16, outer.Info.ExactCount ?? 16));
            TOuterEnumerator outerEnum = outer.GetEnumerator();
            try
            {
                try
                {
                    int i = 0;
                    CancellationToken ct = options.CancellationToken;
                    while (outerEnum.MoveNext())
                    {
                        if ((i++ & 255) == 0)
                            ct.ThrowIfCancellationRequested();

                        TOuter outerItem = outerEnum.Current;
                        TKey key = outerKeySelector(outerItem);
                        IEnumerable<TInner> matches = key is not null && innerLookup.TryGet(key, out VeloGrouping<TKey, TInner>? group) && group is not null
                            ? group
                            : Array.Empty<TInner>();
                        output.Add(resultSelector(outerItem, matches));
                    }
                }
                finally
                {
                    outerEnum.Dispose();
                }

                return output.ToArray();
            }
            finally
            {
                output.Dispose();
            }
        }

        if (outer.CanSlice && outer.Info.ExactCount is int exactCount && exactCount == outer.SliceCount)
        {
            TResult[] results = new TResult[exactCount];
            int workers = ParallelExecutionEngine.GetWorkerCount(exactCount, options);
            ParallelExecutionEngine.Run(workers, options.CancellationToken,
                new ExactSliceGroupJoinAction<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator>(
                    outer, results, exactCount, workers, innerLookup, outerKeySelector, resultSelector, options.CancellationToken));
            return results;
        }

        if (options.IsOrdered)
        {
            ParallelSourceHelpers.MaterializePooled<TOuter, TOuterSource, TOuterEnumerator>(
                outer, options, out TOuter[] outerItems, out int count, out bool isRented, forceOrdered: true);
            if (count == 0)
                return [];

            try
            {
                TResult[] results = new TResult[count];
                int workers = ParallelExecutionEngine.GetWorkerCount(count, options);
                ParallelExecutionEngine.Run(workers, options.CancellationToken,
                    new ArrayGroupJoinAction<TOuter, TInner, TKey, TResult>(
                        outerItems, results, count, workers, innerLookup, outerKeySelector, resultSelector, options.CancellationToken));
                return results;
            }
            finally
            {
                ParallelSourceHelpers.ReturnBuffer(outerItems, isRented);
            }
        }
        else
        {
            int workers = ParallelExecutionEngine.GetWorkerCount(-1, options);
            PooledBuffer<TResult>[] workerBuffers = new PooledBuffer<TResult>[workers];
            object? session = outer.CanSlice ? null : outer.CreatePartitionSession(workers, ordered: false);
            try
            {
                ParallelExecutionEngine.Run(workers, options.CancellationToken,
                    new UnorderedGroupJoinAction<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator>(
                        outer, session, workers, innerLookup, outerKeySelector, resultSelector,
                        workerBuffers, options.CancellationToken));

                return ParallelSourceHelpers.MergeBuffersToExactArray(workerBuffers);
            }
            finally
            {
                if (session is IDisposable d)
                    d.Dispose();
                ParallelSourceHelpers.DisposeBuffers(workerBuffers);
            }
        }
    }

    private static LookupCache<TKey, TElement> BuildSequentialLookup<T, TKey, TElement, TSource, TEnumerator>(
        TSource source,
        Func<T, TKey> keySelector,
        Func<T, TElement> elementSelector,
        IEqualityComparer<TKey>? comparer,
        ParallelQueryOptions options)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        LookupCache<TKey, TElement> cache = new(comparer);
        CancellationToken ct = options.CancellationToken;

        if (options.IsOrdered && !source.CanSlice && ParallelExecutionEngine.ShouldRunParallel(-1, options))
        {
            T[] ordered = ParallelSourceHelpers.ToArray<T, TSource, TEnumerator>(source, options, forceOrdered: true);
            for (int i = 0; i < ordered.Length; i++)
            {
                if ((i & 255) == 0)
                    ct.ThrowIfCancellationRequested();
                T item = ordered[i];
                cache.Add(keySelector(item), elementSelector(item));
            }

            return cache;
        }

        TEnumerator enumerator = source.GetEnumerator();
        try
        {
            int i = 0;
            while (enumerator.MoveNext())
            {
                if ((i++ & 255) == 0)
                    ct.ThrowIfCancellationRequested();
                T item = enumerator.Current;
                cache.Add(keySelector(item), elementSelector(item));
            }
        }
        finally
        {
            enumerator.Dispose();
        }

        return cache;
    }

    private static LookupCache<TKey, TElement>[] BuildParallelBucketedLookups<T, TKey, TElement, TSource, TEnumerator>(
        TSource source,
        Func<T, TKey> keySelector,
        Func<T, TElement> elementSelector,
        IEqualityComparer<TKey>? comparer,
        ParallelQueryOptions options)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        int workers = ParallelExecutionEngine.GetWorkerCount(source.CanSlice ? source.SliceCount : -1, options);
        IEqualityComparer<TKey> cmp = comparer ?? EqualityComparer<TKey>.Default;
        PooledBuffer<(TKey Key, TElement Element)>[] buckets = new PooledBuffer<(TKey, TElement)>[workers * workers];
        LookupCache<TKey, TElement>[] caches = new LookupCache<TKey, TElement>[workers];

        object? session = source.CanSlice ? null : source.CreatePartitionSession(workers, ordered: false);
        try
        {
            ParallelExecutionEngine.Run(workers, options.CancellationToken,
                new PartitionKeyElementsAction<T, TKey, TElement, TSource, TEnumerator>(
                    source, session, workers, keySelector, elementSelector, cmp, buckets, options.CancellationToken));

            ParallelExecutionEngine.Run(workers, options.CancellationToken,
                new BuildBucketLookupsAction<TKey, TElement>(
                    buckets, caches, workers, comparer, options.CancellationToken));

            return caches;
        }
        finally
        {
            if (session is IDisposable d)
                d.Dispose();
            ParallelSourceHelpers.DisposeBuffers(buckets);
        }
    }

    private static LookupCache<TKey, TInner> BuildJoinInnerLookup<TInner, TKey, TInnerSource, TInnerEnumerator>(
        TInnerSource inner,
        Func<TInner, TKey> innerKeySelector,
        IEqualityComparer<TKey>? comparer,
        ParallelQueryOptions options)
        where TInnerSource : struct, IVeloParallelSource<TInner, TInnerEnumerator>
        where TInnerEnumerator : struct, IVeloEnumerator<TInner>
    {
        LookupCache<TKey, TInner> lookup = new(comparer);
        ParallelSourceHelpers.MaterializePooled<TInner, TInnerSource, TInnerEnumerator>(
            inner, options, out TInner[] items, out int count, out bool isRented, forceOrdered: true);
        try
        {
            CancellationToken ct = options.CancellationToken;
            for (int i = 0; i < count; i++)
            {
                if ((i & 255) == 0)
                    ct.ThrowIfCancellationRequested();

                TInner item = items[i];
                TKey key = innerKeySelector(item);
                if (key is not null)
                    lookup.Add(key, item);
            }

            return lookup;
        }
        finally
        {
            ParallelSourceHelpers.ReturnBuffer(items, isRented);
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static int GetBucket<TKey>(TKey key, IEqualityComparer<TKey> comparer, int bucketCount)
    {
        int hash = key is null ? 0 : (comparer.GetHashCode(key) & 0x7FFFFFFF);
        return hash % bucketCount;
    }

    private struct TEnumeratorWrapper<T, TEnumerator>(TEnumerator enumerator)
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        public TEnumerator Enumerator = enumerator;
    }

    private readonly struct PartitionKeyElementsAction<T, TKey, TElement, TSource, TEnumerator>(
        TSource source,
        object? session,
        int workers,
        Func<T, TKey> keySelector,
        Func<T, TElement> elementSelector,
        IEqualityComparer<TKey> comparer,
        PooledBuffer<(TKey Key, TElement Element)>[] buckets,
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
                    TKey key = keySelector(item);
                    TElement elem = elementSelector(item);
                    int b = GetBucket(key, comparer, workers);
                    buckets[baseIdx + b].Add((key, elem));
                }
            }
            finally
            {
                enumerator.Dispose();
            }
        }
    }

    private readonly struct BuildBucketLookupsAction<TKey, TElement>(
        PooledBuffer<(TKey Key, TElement Element)>[] buckets,
        LookupCache<TKey, TElement>[] caches,
        int workers,
        IEqualityComparer<TKey>? comparer,
        CancellationToken ct) : IParallelWorkerAction
    {
        public void Execute(int workerId)
        {
            LookupCache<TKey, TElement> cache = new(comparer);
            for (int w = 0; w < workers; w++)
            {
                ReadOnlySpan<(TKey Key, TElement Element)> span = buckets[w * workers + workerId].Span;
                for (int i = 0; i < span.Length; i++)
                {
                    if ((i & 255) == 0)
                        ct.ThrowIfCancellationRequested();
                    cache.Add(span[i].Key, span[i].Element);
                }
            }

            caches[workerId] = cache;
        }
    }

    private readonly struct ProjectGroupsAction<TKey, TElement, TResult>(
        IGrouping<TKey, TElement>[] groups,
        TResult[] results,
        int workers,
        Func<TKey, IEnumerable<TElement>, TResult> resultSelector,
        CancellationToken ct) : IParallelWorkerAction
    {
        public void Execute(int workerId)
        {
            int start = (int)((long)workerId * groups.Length / workers);
            int end = (int)((long)(workerId + 1) * groups.Length / workers);
            for (int i = start; i < end; i++)
            {
                if ((i & 255) == 0)
                    ct.ThrowIfCancellationRequested();
                IGrouping<TKey, TElement> g = groups[i];
                results[i] = resultSelector(g.Key, g);
            }
        }
    }

    private readonly struct OrderedJoinChunksAction<TOuter, TInner, TKey, TResult>(
        TOuter[] outerItems,
        int count,
        int chunkCount,
        LookupCache<TKey, TInner> innerLookup,
        Func<TOuter, TKey> outerKeySelector,
        Func<TOuter, TInner, TResult> resultSelector,
        PooledBuffer<TResult>[] chunkBuffers,
        CancellationToken ct) : IParallelWorkerAction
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

                int start = (int)((long)chunkId * count / chunkCount);
                int end = (int)((long)(chunkId + 1) * count / chunkCount);
                PooledBuffer<TResult> buf = new(Math.Min(end - start, 256));
                try
                {
                    for (int i = start; i < end; i++)
                    {
                        if ((i & 255) == 0)
                            ct.ThrowIfCancellationRequested();

                        TOuter outerItem = outerItems[i];
                        TKey key = outerKeySelector(outerItem);
                        if (key is null)
                            continue;

                        if (innerLookup.TryGet(key, out VeloGrouping<TKey, TInner>? group) && group is not null)
                        {
                            List<TInner> items = group.Items;
                            for (int j = 0; j < items.Count; j++)
                                buf.Add(resultSelector(outerItem, items[j]));
                        }
                    }

                    chunkBuffers[chunkId] = buf;
                }
                catch
                {
                    buf.Dispose();
                    throw;
                }
            }
        }
    }

    private readonly struct UnorderedJoinAction<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator>(
        TOuterSource outer,
        object? session,
        int workers,
        LookupCache<TKey, TInner> innerLookup,
        Func<TOuter, TKey> outerKeySelector,
        Func<TOuter, TInner, TResult> resultSelector,
        PooledBuffer<TResult>[] workerBuffers,
        CancellationToken ct) : IParallelWorkerAction
        where TOuterSource : struct, IVeloParallelSource<TOuter, TOuterEnumerator>
        where TOuterEnumerator : struct, IVeloEnumerator<TOuter>
    {
        public void Execute(int workerId)
        {
            TOuterEnumerator enumerator;
            if (outer.CanSlice)
            {
                int total = outer.SliceCount;
                int start = (int)((long)workerId * total / workers);
                int end = (int)((long)(workerId + 1) * total / workers);
                enumerator = outer.GetSliceEnumerator(start, end - start);
            }
            else
            {
                enumerator = outer.GetPartitionEnumerator(workerId, session);
            }

            PooledBuffer<TResult> buf = new(64);
            try
            {
                try
                {
                    int i = 0;
                    while (enumerator.MoveNext())
                    {
                        if ((i++ & 255) == 0)
                            ct.ThrowIfCancellationRequested();

                        TOuter outerItem = enumerator.Current;
                        TKey key = outerKeySelector(outerItem);
                        if (key is null)
                            continue;

                        if (innerLookup.TryGet(key, out VeloGrouping<TKey, TInner>? group) && group is not null)
                        {
                            List<TInner> items = group.Items;
                            for (int j = 0; j < items.Count; j++)
                                buf.Add(resultSelector(outerItem, items[j]));
                        }
                    }
                }
                finally
                {
                    enumerator.Dispose();
                }

                workerBuffers[workerId] = buf;
            }
            catch
            {
                buf.Dispose();
                throw;
            }
        }
    }

    private readonly struct ExactSliceGroupJoinAction<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator>(
        TOuterSource outer,
        TResult[] results,
        int total,
        int workers,
        LookupCache<TKey, TInner> innerLookup,
        Func<TOuter, TKey> outerKeySelector,
        Func<TOuter, IEnumerable<TInner>, TResult> resultSelector,
        CancellationToken ct) : IParallelWorkerAction
        where TOuterSource : struct, IVeloParallelSource<TOuter, TOuterEnumerator>
        where TOuterEnumerator : struct, IVeloEnumerator<TOuter>
    {
        public void Execute(int workerId)
        {
            int start = (int)((long)workerId * total / workers);
            int end = (int)((long)(workerId + 1) * total / workers);
            int len = end - start;
            if (len <= 0)
                return;

            TOuterEnumerator enumerator = outer.GetSliceEnumerator(start, len);
            int index = start;
            try
            {
                while (enumerator.MoveNext())
                {
                    if ((index & 255) == 0)
                        ct.ThrowIfCancellationRequested();

                    TOuter outerItem = enumerator.Current;
                    TKey key = outerKeySelector(outerItem);
                    IEnumerable<TInner> matches = key is not null && innerLookup.TryGet(key, out VeloGrouping<TKey, TInner>? group) && group is not null
                        ? group
                        : Array.Empty<TInner>();
                    results[index++] = resultSelector(outerItem, matches);
                }
            }
            finally
            {
                enumerator.Dispose();
            }
        }
    }

    private readonly struct ArrayGroupJoinAction<TOuter, TInner, TKey, TResult>(
        TOuter[] outerItems,
        TResult[] results,
        int count,
        int workers,
        LookupCache<TKey, TInner> innerLookup,
        Func<TOuter, TKey> outerKeySelector,
        Func<TOuter, IEnumerable<TInner>, TResult> resultSelector,
        CancellationToken ct) : IParallelWorkerAction
    {
        public void Execute(int workerId)
        {
            int start = (int)((long)workerId * count / workers);
            int end = (int)((long)(workerId + 1) * count / workers);
            for (int i = start; i < end; i++)
            {
                if ((i & 255) == 0)
                    ct.ThrowIfCancellationRequested();

                TOuter outerItem = outerItems[i];
                TKey key = outerKeySelector(outerItem);
                IEnumerable<TInner> matches = key is not null && innerLookup.TryGet(key, out VeloGrouping<TKey, TInner>? group) && group is not null
                    ? group
                    : Array.Empty<TInner>();
                results[i] = resultSelector(outerItem, matches);
            }
        }
    }

    private readonly struct UnorderedGroupJoinAction<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator>(
        TOuterSource outer,
        object? session,
        int workers,
        LookupCache<TKey, TInner> innerLookup,
        Func<TOuter, TKey> outerKeySelector,
        Func<TOuter, IEnumerable<TInner>, TResult> resultSelector,
        PooledBuffer<TResult>[] workerBuffers,
        CancellationToken ct) : IParallelWorkerAction
        where TOuterSource : struct, IVeloParallelSource<TOuter, TOuterEnumerator>
        where TOuterEnumerator : struct, IVeloEnumerator<TOuter>
    {
        public void Execute(int workerId)
        {
            TOuterEnumerator enumerator = outer.CanSlice
                ? outer.GetSliceEnumerator(
                    (int)((long)workerId * outer.SliceCount / workers),
                    (int)((long)(workerId + 1) * outer.SliceCount / workers) - (int)((long)workerId * outer.SliceCount / workers))
                : outer.GetPartitionEnumerator(workerId, session);

            PooledBuffer<TResult> buf = new(64);
            try
            {
                try
                {
                    int i = 0;
                    while (enumerator.MoveNext())
                    {
                        if ((i++ & 255) == 0)
                            ct.ThrowIfCancellationRequested();

                        TOuter outerItem = enumerator.Current;
                        TKey key = outerKeySelector(outerItem);
                        IEnumerable<TInner> matches = key is not null && innerLookup.TryGet(key, out VeloGrouping<TKey, TInner>? group) && group is not null
                            ? group
                            : Array.Empty<TInner>();
                        buf.Add(resultSelector(outerItem, matches));
                    }
                }
                finally
                {
                    enumerator.Dispose();
                }

                workerBuffers[workerId] = buf;
            }
            catch
            {
                buf.Dispose();
                throw;
            }
        }
    }
}

internal sealed class ParallelBucketedLookup<TKey, TElement> : ILookup<TKey, TElement>
{
    private readonly LookupCache<TKey, TElement>[] _caches;
    private readonly IEqualityComparer<TKey> _comparer;
    private readonly int _count;

    public ParallelBucketedLookup(LookupCache<TKey, TElement>[] caches, IEqualityComparer<TKey>? comparer)
    {
        _caches = caches;
        _comparer = comparer ?? EqualityComparer<TKey>.Default;
        int total = 0;
        for (int i = 0; i < caches.Length; i++)
            total += caches[i].Groups.Count;
        _count = total;
    }

    public int Count => _count;

    public IEnumerable<TElement> this[TKey key]
    {
        get
        {
            int b = ParallelGroupingAndJoinEngine.GetBucket(key, _comparer, _caches.Length);
            return _caches[b].TryGet(key, out VeloGrouping<TKey, TElement>? group) && group is not null
                ? group
                : Array.Empty<TElement>();
        }
    }

    public bool Contains(TKey key)
    {
        int b = ParallelGroupingAndJoinEngine.GetBucket(key, _comparer, _caches.Length);
        return _caches[b].TryGet(key, out _);
    }

    public IEnumerator<IGrouping<TKey, TElement>> GetEnumerator()
    {
        for (int i = 0; i < _caches.Length; i++)
        {
            IReadOnlyList<VeloGrouping<TKey, TElement>> groups = _caches[i].Groups;
            for (int j = 0; j < groups.Count; j++)
                yield return groups[j];
        }
    }

    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        => GetEnumerator();
}
