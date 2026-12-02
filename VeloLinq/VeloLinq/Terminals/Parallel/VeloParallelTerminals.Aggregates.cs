using VeloLinq.Interfaces;
using VeloLinq.Structures.Parallel.Abstractions;

namespace VeloLinq;

internal static partial class VeloParallelTerminals
{
    internal static T Aggregate<T, TSource, TEnumerator>(
        TSource source,
        ParallelQueryOptions options,
        Func<T, T, T> func)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        ArgumentNullException.ThrowIfNull(func);
        options.CancellationToken.ThrowIfCancellationRequested();

        if (source.Info.IsKnownEmpty || source.Info.ExactCount == 0)
            throw new InvalidOperationException("Sequence contains no elements.");

        if (source.CanSlice)
        {
            int total = source.SliceCount;
            if (total == 0)
                throw new InvalidOperationException("Sequence contains no elements.");

            int workers = ParallelExecutionEngine.ShouldRunParallel(total, options)
                ? ParallelExecutionEngine.GetWorkerCount(total, options)
                : 1;

            T[] results = new T[workers];
            bool[] hasAny = new bool[workers];

            ParallelExecutionEngine.Run(workers, options.CancellationToken,
                new ReduceSliceAction<T, TSource, TEnumerator>(
                    source, total, workers, func, results, hasAny, options.CancellationToken));

            bool initialized = false;
            T acc = default!;
            for (int w = 0; w < workers; w++)
            {
                if (!hasAny[w])
                    continue;

                if (!initialized)
                {
                    acc = results[w];
                    initialized = true;
                }
                else
                {
                    acc = func(acc, results[w]);
                }
            }

            if (!initialized)
                throw new InvalidOperationException("Sequence contains no elements.");

            return acc;
        }

        if (!ParallelExecutionEngine.ShouldRunParallel(-1, options) || options.IsOrdered)
        {
            T[] box = new T[1];
            bool[] has = new bool[1];

            if (options.IsOrdered && ParallelExecutionEngine.ShouldRunParallel(-1, options))
            {
                T[] items = ParallelSourceHelpers.ToArray<T, TSource, TEnumerator>(source, options, forceOrdered: true);
                if (items.Length == 0)
                    throw new InvalidOperationException("Sequence contains no elements.");

                T acc = items[0];
                CancellationToken ct = options.CancellationToken;
                for (int i = 1; i < items.Length; i++)
                {
                    if ((i & 255) == 0)
                        ct.ThrowIfCancellationRequested();
                    acc = func(acc, items[i]);
                }

                return acc;
            }

            ParallelExecutionEngine.Run(1, options.CancellationToken,
                new ReduceSequentialAction<T, TSource, TEnumerator>(source, func, box, has, options.CancellationToken));

            if (!has[0])
                throw new InvalidOperationException("Sequence contains no elements.");

            return box[0];
        }

        int pWorkers = ParallelExecutionEngine.GetWorkerCount(-1, options);
        T[] pResults = new T[pWorkers];
        bool[] pHasAny = new bool[pWorkers];
        object? session = source.CreatePartitionSession(pWorkers, ordered: false);
        try
        {
            ParallelExecutionEngine.Run(pWorkers, options.CancellationToken,
                new ReducePartitionAction<T, TSource, TEnumerator>(
                    source, session, func, pResults, pHasAny, options.CancellationToken));

            bool initialized = false;
            T acc = default!;
            for (int w = 0; w < pWorkers; w++)
            {
                if (!pHasAny[w])
                    continue;

                if (!initialized)
                {
                    acc = pResults[w];
                    initialized = true;
                }
                else
                {
                    acc = func(acc, pResults[w]);
                }
            }

            if (!initialized)
                throw new InvalidOperationException("Sequence contains no elements.");

            return acc;
        }
        finally
        {
            if (session is IDisposable d)
                d.Dispose();
        }
    }

    internal static TAccumulate Aggregate<T, TAccumulate, TSource, TEnumerator>(
        TSource source,
        ParallelQueryOptions options,
        TAccumulate seed,
        Func<TAccumulate, T, TAccumulate> func)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        ArgumentNullException.ThrowIfNull(func);
        options.CancellationToken.ThrowIfCancellationRequested();

        if (source.Info.IsKnownEmpty || source.Info.ExactCount == 0)
            return seed;

        if (options.IsOrdered && !source.CanSlice && ParallelExecutionEngine.ShouldRunParallel(-1, options))
        {
            T[] items = ParallelSourceHelpers.ToArray<T, TSource, TEnumerator>(source, options, forceOrdered: true);
            TAccumulate acc = seed;
            CancellationToken ct = options.CancellationToken;
            for (int i = 0; i < items.Length; i++)
            {
                if ((i & 255) == 0)
                    ct.ThrowIfCancellationRequested();
                acc = func(acc, items[i]);
            }

            return acc;
        }

        TAccumulate[] box = [seed];
        ParallelExecutionEngine.Run(1, options.CancellationToken,
            new FoldSequentialAction<T, TAccumulate, TSource, TEnumerator>(
                source, func, box, options.CancellationToken));
        return box[0];
    }

    internal static TResult Aggregate<T, TAccumulate, TResult, TSource, TEnumerator>(
        TSource source,
        ParallelQueryOptions options,
        TAccumulate seed,
        Func<TAccumulate, T, TAccumulate> func,
        Func<TAccumulate, TResult> resultSelector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        ArgumentNullException.ThrowIfNull(resultSelector);
        TAccumulate acc = Aggregate<T, TAccumulate, TSource, TEnumerator>(source, options, seed, func);
        return resultSelector(acc);
    }

    internal static TResult Aggregate<T, TAccumulate, TResult, TSource, TEnumerator>(
        TSource source,
        ParallelQueryOptions options,
        TAccumulate seed,
        Func<TAccumulate, T, TAccumulate> updateAccumulatorFunc,
        Func<TAccumulate, TAccumulate, TAccumulate> combineAccumulatorsFunc,
        Func<TAccumulate, TResult> resultSelector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        ArgumentNullException.ThrowIfNull(updateAccumulatorFunc);
        ArgumentNullException.ThrowIfNull(combineAccumulatorsFunc);
        ArgumentNullException.ThrowIfNull(resultSelector);
        options.CancellationToken.ThrowIfCancellationRequested();

        if (source.Info.IsKnownEmpty || source.Info.ExactCount == 0)
            return resultSelector(seed);

        if (source.CanSlice)
        {
            int total = source.SliceCount;
            if (total == 0)
                return resultSelector(seed);

            int workers = ParallelExecutionEngine.ShouldRunParallel(total, options)
                ? ParallelExecutionEngine.GetWorkerCount(total, options)
                : 1;

            TAccumulate[] results = new TAccumulate[workers];
            bool[] hasAny = new bool[workers];

            ParallelExecutionEngine.Run(workers, options.CancellationToken,
                new SeedAggregateSliceAction<T, TAccumulate, TSource, TEnumerator>(
                    source, total, workers, seed, updateAccumulatorFunc, results, hasAny, options.CancellationToken));

            return CombineAndSelect(seed, null, results, hasAny, combineAccumulatorsFunc, resultSelector);
        }

        if (!ParallelExecutionEngine.ShouldRunParallel(-1, options))
        {
            TAccumulate[] results = new TAccumulate[1];
            bool[] hasAny = new bool[1];
            ParallelExecutionEngine.Run(1, options.CancellationToken,
                new SeedAggregateSequentialAction<T, TAccumulate, TSource, TEnumerator>(
                    source, seed, updateAccumulatorFunc, results, hasAny, options.CancellationToken));
            return CombineAndSelect(seed, null, results, hasAny, combineAccumulatorsFunc, resultSelector);
        }

        int pWorkers = ParallelExecutionEngine.GetWorkerCount(-1, options);
        TAccumulate[] pResults = new TAccumulate[pWorkers];
        bool[] pHasAny = new bool[pWorkers];
        object? session = source.CreatePartitionSession(pWorkers, ordered: false);
        try
        {
            ParallelExecutionEngine.Run(pWorkers, options.CancellationToken,
                new SeedAggregatePartitionAction<T, TAccumulate, TSource, TEnumerator>(
                    source, session, seed, updateAccumulatorFunc, pResults, pHasAny, options.CancellationToken));

            return CombineAndSelect(seed, null, pResults, pHasAny, combineAccumulatorsFunc, resultSelector);
        }
        finally
        {
            if (session is IDisposable d)
                d.Dispose();
        }
    }

    internal static TResult Aggregate<T, TAccumulate, TResult, TSource, TEnumerator>(
        TSource source,
        ParallelQueryOptions options,
        Func<TAccumulate> seedFactory,
        Func<TAccumulate, T, TAccumulate> updateAccumulatorFunc,
        Func<TAccumulate, TAccumulate, TAccumulate> combineAccumulatorsFunc,
        Func<TAccumulate, TResult> resultSelector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        ArgumentNullException.ThrowIfNull(seedFactory);
        ArgumentNullException.ThrowIfNull(updateAccumulatorFunc);
        ArgumentNullException.ThrowIfNull(combineAccumulatorsFunc);
        ArgumentNullException.ThrowIfNull(resultSelector);
        options.CancellationToken.ThrowIfCancellationRequested();

        if (source.Info.IsKnownEmpty || source.Info.ExactCount == 0)
            return resultSelector(seedFactory());

        if (source.CanSlice)
        {
            int total = source.SliceCount;
            if (total == 0)
                return resultSelector(seedFactory());

            int workers = ParallelExecutionEngine.ShouldRunParallel(total, options)
                ? ParallelExecutionEngine.GetWorkerCount(total, options)
                : 1;

            TAccumulate[] results = new TAccumulate[workers];
            bool[] hasAny = new bool[workers];

            ParallelExecutionEngine.Run(workers, options.CancellationToken,
                new FactoryAggregateSliceAction<T, TAccumulate, TSource, TEnumerator>(
                    source, total, workers, seedFactory, updateAccumulatorFunc, results, hasAny, options.CancellationToken));

            return CombineAndSelect(default!, seedFactory, results, hasAny, combineAccumulatorsFunc, resultSelector);
        }

        if (!ParallelExecutionEngine.ShouldRunParallel(-1, options))
        {
            TAccumulate[] results = new TAccumulate[1];
            bool[] hasAny = new bool[1];
            ParallelExecutionEngine.Run(1, options.CancellationToken,
                new FactoryAggregateSequentialAction<T, TAccumulate, TSource, TEnumerator>(
                    source, seedFactory, updateAccumulatorFunc, results, hasAny, options.CancellationToken));
            return CombineAndSelect(default!, seedFactory, results, hasAny, combineAccumulatorsFunc, resultSelector);
        }

        int pWorkers = ParallelExecutionEngine.GetWorkerCount(-1, options);
        TAccumulate[] pResults = new TAccumulate[pWorkers];
        bool[] pHasAny = new bool[pWorkers];
        object? session = source.CreatePartitionSession(pWorkers, ordered: false);
        try
        {
            ParallelExecutionEngine.Run(pWorkers, options.CancellationToken,
                new FactoryAggregatePartitionAction<T, TAccumulate, TSource, TEnumerator>(
                    source, session, seedFactory, updateAccumulatorFunc, pResults, pHasAny, options.CancellationToken));

            return CombineAndSelect(default!, seedFactory, pResults, pHasAny, combineAccumulatorsFunc, resultSelector);
        }
        finally
        {
            if (session is IDisposable d)
                d.Dispose();
        }
    }

    private static TResult CombineAndSelect<TAccumulate, TResult>(
        TAccumulate seed,
        Func<TAccumulate>? seedFactory,
        TAccumulate[] results,
        bool[] hasAny,
        Func<TAccumulate, TAccumulate, TAccumulate> combine,
        Func<TAccumulate, TResult> resultSelector)
    {
        bool initialized = false;
        TAccumulate acc = default!;
        for (int w = 0; w < results.Length; w++)
        {
            if (!hasAny[w])
                continue;

            if (!initialized)
            {
                acc = results[w];
                initialized = true;
            }
            else
            {
                acc = combine(acc, results[w]);
            }
        }

        if (!initialized)
            acc = seedFactory is not null ? seedFactory() : seed;

        return resultSelector(acc);
    }

    private readonly struct ReduceSliceAction<T, TSource, TEnumerator>(
        TSource source, int total, int workers, Func<T, T, T> func,
        T[] results, bool[] hasAny, CancellationToken ct) : IParallelWorkerAction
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

            TEnumerator e = source.GetSliceEnumerator(start, len);
            try
            {
                if (!e.MoveNext())
                    return;

                T acc = e.Current;
                int i = 0;
                while (e.MoveNext())
                {
                    if ((i++ & 255) == 0)
                        ct.ThrowIfCancellationRequested();
                    acc = func(acc, e.Current);
                }

                results[workerId] = acc;
                hasAny[workerId] = true;
            }
            finally
            {
                e.Dispose();
            }
        }
    }

    private readonly struct ReduceSequentialAction<T, TSource, TEnumerator>(
        TSource source, Func<T, T, T> func, T[] box, bool[] has, CancellationToken ct) : IParallelWorkerAction
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        public void Execute(int workerId)
        {
            TEnumerator e = source.GetEnumerator();
            try
            {
                if (!e.MoveNext())
                    return;

                T acc = e.Current;
                int i = 0;
                while (e.MoveNext())
                {
                    if ((i++ & 255) == 0)
                        ct.ThrowIfCancellationRequested();
                    acc = func(acc, e.Current);
                }

                box[0] = acc;
                has[0] = true;
            }
            finally
            {
                e.Dispose();
            }
        }
    }

    private readonly struct ReducePartitionAction<T, TSource, TEnumerator>(
        TSource source, object? session, Func<T, T, T> func,
        T[] results, bool[] hasAny, CancellationToken ct) : IParallelWorkerAction
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        public void Execute(int workerId)
        {
            TEnumerator e = source.GetPartitionEnumerator(workerId, session);
            try
            {
                if (!e.MoveNext())
                    return;

                T acc = e.Current;
                int i = 0;
                while (e.MoveNext())
                {
                    if ((i++ & 255) == 0)
                        ct.ThrowIfCancellationRequested();
                    acc = func(acc, e.Current);
                }

                results[workerId] = acc;
                hasAny[workerId] = true;
            }
            finally
            {
                e.Dispose();
            }
        }
    }

    private readonly struct FoldSequentialAction<T, TAccumulate, TSource, TEnumerator>(
        TSource source, Func<TAccumulate, T, TAccumulate> func,
        TAccumulate[] box, CancellationToken ct) : IParallelWorkerAction
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        public void Execute(int workerId)
        {
            TAccumulate acc = box[0];
            TEnumerator e = source.GetEnumerator();
            try
            {
                int i = 0;
                while (e.MoveNext())
                {
                    if ((i++ & 255) == 0)
                        ct.ThrowIfCancellationRequested();
                    acc = func(acc, e.Current);
                }
            }
            finally
            {
                e.Dispose();
            }

            box[0] = acc;
        }
    }

    private readonly struct SeedAggregateSliceAction<T, TAccumulate, TSource, TEnumerator>(
        TSource source, int total, int workers, TAccumulate seed,
        Func<TAccumulate, T, TAccumulate> update, TAccumulate[] results, bool[] hasAny, CancellationToken ct) : IParallelWorkerAction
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

            TEnumerator e = source.GetSliceEnumerator(start, len);
            try
            {
                if (!e.MoveNext())
                    return;

                TAccumulate acc = update(seed, e.Current);
                int i = 0;
                while (e.MoveNext())
                {
                    if ((i++ & 255) == 0)
                        ct.ThrowIfCancellationRequested();
                    acc = update(acc, e.Current);
                }

                results[workerId] = acc;
                hasAny[workerId] = true;
            }
            finally
            {
                e.Dispose();
            }
        }
    }

    private readonly struct SeedAggregateSequentialAction<T, TAccumulate, TSource, TEnumerator>(
        TSource source, TAccumulate seed, Func<TAccumulate, T, TAccumulate> update,
        TAccumulate[] results, bool[] hasAny, CancellationToken ct) : IParallelWorkerAction
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        public void Execute(int workerId)
        {
            TEnumerator e = source.GetEnumerator();
            try
            {
                if (!e.MoveNext())
                    return;

                TAccumulate acc = update(seed, e.Current);
                int i = 0;
                while (e.MoveNext())
                {
                    if ((i++ & 255) == 0)
                        ct.ThrowIfCancellationRequested();
                    acc = update(acc, e.Current);
                }

                results[0] = acc;
                hasAny[0] = true;
            }
            finally
            {
                e.Dispose();
            }
        }
    }

    private readonly struct SeedAggregatePartitionAction<T, TAccumulate, TSource, TEnumerator>(
        TSource source, object? session, TAccumulate seed, Func<TAccumulate, T, TAccumulate> update,
        TAccumulate[] results, bool[] hasAny, CancellationToken ct) : IParallelWorkerAction
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        public void Execute(int workerId)
        {
            TEnumerator e = source.GetPartitionEnumerator(workerId, session);
            try
            {
                if (!e.MoveNext())
                    return;

                TAccumulate acc = update(seed, e.Current);
                int i = 0;
                while (e.MoveNext())
                {
                    if ((i++ & 255) == 0)
                        ct.ThrowIfCancellationRequested();
                    acc = update(acc, e.Current);
                }

                results[workerId] = acc;
                hasAny[workerId] = true;
            }
            finally
            {
                e.Dispose();
            }
        }
    }

    private readonly struct FactoryAggregateSliceAction<T, TAccumulate, TSource, TEnumerator>(
        TSource source, int total, int workers, Func<TAccumulate> seedFactory,
        Func<TAccumulate, T, TAccumulate> update, TAccumulate[] results, bool[] hasAny, CancellationToken ct) : IParallelWorkerAction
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

            TEnumerator e = source.GetSliceEnumerator(start, len);
            try
            {
                if (!e.MoveNext())
                    return;

                TAccumulate acc = update(seedFactory(), e.Current);
                int i = 0;
                while (e.MoveNext())
                {
                    if ((i++ & 255) == 0)
                        ct.ThrowIfCancellationRequested();
                    acc = update(acc, e.Current);
                }

                results[workerId] = acc;
                hasAny[workerId] = true;
            }
            finally
            {
                e.Dispose();
            }
        }
    }

    private readonly struct FactoryAggregateSequentialAction<T, TAccumulate, TSource, TEnumerator>(
        TSource source, Func<TAccumulate> seedFactory, Func<TAccumulate, T, TAccumulate> update,
        TAccumulate[] results, bool[] hasAny, CancellationToken ct) : IParallelWorkerAction
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        public void Execute(int workerId)
        {
            TEnumerator e = source.GetEnumerator();
            try
            {
                if (!e.MoveNext())
                    return;

                TAccumulate acc = update(seedFactory(), e.Current);
                int i = 0;
                while (e.MoveNext())
                {
                    if ((i++ & 255) == 0)
                        ct.ThrowIfCancellationRequested();
                    acc = update(acc, e.Current);
                }

                results[0] = acc;
                hasAny[0] = true;
            }
            finally
            {
                e.Dispose();
            }
        }
    }

    private readonly struct FactoryAggregatePartitionAction<T, TAccumulate, TSource, TEnumerator>(
        TSource source, object? session, Func<TAccumulate> seedFactory, Func<TAccumulate, T, TAccumulate> update,
        TAccumulate[] results, bool[] hasAny, CancellationToken ct) : IParallelWorkerAction
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        public void Execute(int workerId)
        {
            TEnumerator e = source.GetPartitionEnumerator(workerId, session);
            try
            {
                if (!e.MoveNext())
                    return;

                TAccumulate acc = update(seedFactory(), e.Current);
                int i = 0;
                while (e.MoveNext())
                {
                    if ((i++ & 255) == 0)
                        ct.ThrowIfCancellationRequested();
                    acc = update(acc, e.Current);
                }

                results[workerId] = acc;
                hasAny[workerId] = true;
            }
            finally
            {
                e.Dispose();
            }
        }
    }
}
