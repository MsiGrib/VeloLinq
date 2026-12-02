using VeloLinq.Interfaces;
using VeloLinq.Structures.Parallel.Abstractions;
using VeloLinq.Structures.Parallel.Operators;

namespace VeloLinq;

internal static partial class VeloParallelTerminals
{
    internal static T[] ToArray<T, TSource, TEnumerator>(TSource source, ParallelQueryOptions options)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => ParallelSourceHelpers.ToArray<T, TSource, TEnumerator>(source, options);

    internal static List<T> ToList<T, TSource, TEnumerator>(TSource source, ParallelQueryOptions options)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        T[] array = ParallelSourceHelpers.ToArray<T, TSource, TEnumerator>(source, options);
        List<T> list = new(array.Length);
        if (array.Length > 0)
            list.AddRange(array);
        return list;
    }

    internal static Dictionary<TKey, TElement> ToDictionary<T, TKey, TElement, TSource, TEnumerator>(
        TSource source,
        ParallelQueryOptions options,
        Func<T, TKey> keySelector,
        Func<T, TElement> elementSelector,
        IEqualityComparer<TKey>? comparer)
        where TKey : notnull
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        ArgumentNullException.ThrowIfNull(keySelector);
        ArgumentNullException.ThrowIfNull(elementSelector);
        options.CancellationToken.ThrowIfCancellationRequested();

        if (source.Info.IsKnownEmpty || source.Info.ExactCount == 0)
            return new Dictionary<TKey, TElement>(comparer);

        if (source.CanSlice && ParallelExecutionEngine.ShouldRunParallel(source.SliceCount, options))
        {
            int total = source.SliceCount;
            int workers = ParallelExecutionEngine.GetWorkerCount(total, options);
            PooledBuffer<(TKey Key, TElement Value)>[] workerBuffers = new PooledBuffer<(TKey, TElement)>[workers];
            try
            {
                ParallelExecutionEngine.Run(workers, options.CancellationToken,
                    new ExtractDictionaryPairsSliceAction<T, TKey, TElement, TSource, TEnumerator>(
                        source, total, workers, keySelector, elementSelector, workerBuffers, options.CancellationToken));

                int totalItems = 0;
                for (int w = 0; w < workers; w++)
                    totalItems += workerBuffers[w].Count;

                Dictionary<TKey, TElement> dict = new(totalItems, comparer);
                for (int w = 0; w < workers; w++)
                {
                    ReadOnlySpan<(TKey Key, TElement Value)> span = workerBuffers[w].Span;
                    for (int i = 0; i < span.Length; i++)
                        dict.Add(span[i].Key, span[i].Value);
                }

                return dict;
            }
            finally
            {
                ParallelSourceHelpers.DisposeBuffers(workerBuffers);
            }
        }

        ParallelSourceHelpers.MaterializePooled<T, TSource, TEnumerator>(
            source, options, out T[] items, out int count, out bool isRented, forceOrdered: options.IsOrdered);
        try
        {
            Dictionary<TKey, TElement> dict = new(count, comparer);
            CancellationToken ct = options.CancellationToken;
            for (int i = 0; i < count; i++)
            {
                if ((i & 255) == 0)
                    ct.ThrowIfCancellationRequested();
                T item = items[i];
                dict.Add(keySelector(item), elementSelector(item));
            }

            return dict;
        }
        finally
        {
            ParallelSourceHelpers.ReturnBuffer(items, isRented);
        }
    }

    internal static ILookup<TKey, TElement> ToLookup<T, TKey, TElement, TSource, TEnumerator>(
        TSource source,
        ParallelQueryOptions options,
        Func<T, TKey> keySelector,
        Func<T, TElement> elementSelector,
        IEqualityComparer<TKey>? comparer)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        ArgumentNullException.ThrowIfNull(keySelector);
        ArgumentNullException.ThrowIfNull(elementSelector);

        return ParallelGroupingAndJoinEngine.ExecuteToLookup<T, TKey, TElement, TSource, TEnumerator>(
            source, keySelector, elementSelector, comparer, options);
    }

    internal static IEnumerable<T> AsEnumerable<T, TSource, TEnumerator>(TSource source, ParallelQueryOptions options)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        T[] items = ParallelSourceHelpers.ToArray<T, TSource, TEnumerator>(source, options);
        for (int i = 0; i < items.Length; i++)
            yield return items[i];
    }

    internal static IEnumerable<T> AsSequential<T, TSource, TEnumerator>(TSource source, ParallelQueryOptions options)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        if (!options.CancellationToken.CanBeCanceled)
        {
            TEnumerator enumerator = source.GetEnumerator();
            return EnumerateSequential<T, TEnumerator>(enumerator);
        }

        return EnumerateSequentialWithCancellation<T, TSource, TEnumerator>(source, options.CancellationToken);
    }

    private static IEnumerable<T> EnumerateSequential<T, TEnumerator>(TEnumerator enumerator)
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        try
        {
            while (enumerator.MoveNext())
                yield return enumerator.Current;
        }
        finally
        {
            enumerator.Dispose();
        }
    }

    private static IEnumerable<T> EnumerateSequentialWithCancellation<T, TSource, TEnumerator>(
        TSource source,
        CancellationToken ct)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        TEnumerator enumerator = source.GetEnumerator();
        try
        {
            int i = 0;
            while (enumerator.MoveNext())
            {
                if ((i++ & 255) == 0)
                    ct.ThrowIfCancellationRequested();
                yield return enumerator.Current;
            }
        }
        finally
        {
            enumerator.Dispose();
        }
    }

    private readonly struct ExtractDictionaryPairsSliceAction<T, TKey, TElement, TSource, TEnumerator>(
        TSource source, int total, int workers,
        Func<T, TKey> keySelector, Func<T, TElement> elementSelector,
        PooledBuffer<(TKey Key, TElement Value)>[] workerBuffers, CancellationToken ct) : IParallelWorkerAction
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        public void Execute(int workerId)
        {
            int start = (int)((long)workerId * total / workers);
            int end = (int)((long)(workerId + 1) * total / workers);
            int len = end - start;
            if (len <= 0)
                return;

            PooledBuffer<(TKey Key, TElement Value)> buf = new(Math.Min(len, 256));
            TEnumerator e = source.GetSliceEnumerator(start, len);
            try
            {
                try
                {
                    int i = 0;
                    while (e.MoveNext())
                    {
                        if ((i++ & 255) == 0)
                            ct.ThrowIfCancellationRequested();
                        T item = e.Current;
                        buf.Add((keySelector(item), elementSelector(item)));
                    }
                }
                finally
                {
                    e.Dispose();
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
