using System.Runtime.CompilerServices;
using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Parallel.Abstractions;

namespace VeloLinq;

internal static partial class VeloParallelTerminals
{
    private sealed class SharedBoolFlag
    {
        public volatile bool Value;
    }

    private sealed class SharedBestInt
    {
        private int _value;

        public SharedBestInt(int initial) => _value = initial;

        public int Read() => Volatile.Read(ref _value);

        public void TryMinimize(int candidate)
        {
            while (true)
            {
                int current = Volatile.Read(ref _value);
                if (candidate >= current)
                    return;
                if (Interlocked.CompareExchange(ref _value, candidate, current) == current)
                    return;
            }
        }

        public void TryMaximize(int candidate)
        {
            while (true)
            {
                int current = Volatile.Read(ref _value);
                if (candidate <= current)
                    return;
                if (Interlocked.CompareExchange(ref _value, candidate, current) == current)
                    return;
            }
        }
    }

    internal static void ForAll<T, TSource, TEnumerator>(
        TSource source,
        ParallelQueryOptions options,
        Action<T> action)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        ArgumentNullException.ThrowIfNull(action);
        options.CancellationToken.ThrowIfCancellationRequested();

        if (source.Info.IsKnownEmpty || source.Info.ExactCount == 0)
            return;

        if (source.CanSlice)
        {
            int total = source.SliceCount;
            if (total == 0)
                return;

            int workers = ParallelExecutionEngine.ShouldRunParallel(total, options)
                ? ParallelExecutionEngine.GetWorkerCount(total, options)
                : 1;

            ParallelExecutionEngine.Run(workers, options.CancellationToken,
                new ForAllSliceAction<T, TSource, TEnumerator>(source, total, workers, action, options.CancellationToken));
            return;
        }

        int nonSliceWorkers = ParallelExecutionEngine.ShouldRunParallel(-1, options)
            ? ParallelExecutionEngine.GetWorkerCount(-1, options)
            : 1;

        if (nonSliceWorkers <= 1)
        {
            ParallelExecutionEngine.Run(1, options.CancellationToken,
                new ForAllSequentialAction<T, TSource, TEnumerator>(source, action, options.CancellationToken));
            return;
        }

        object? session = source.CreatePartitionSession(nonSliceWorkers, ordered: false);
        try
        {
            ParallelExecutionEngine.Run(nonSliceWorkers, options.CancellationToken,
                new ForAllPartitionAction<T, TSource, TEnumerator>(source, session, action, options.CancellationToken));
        }
        finally
        {
            if (session is IDisposable d)
                d.Dispose();
        }
    }

    internal static int Count<T, TSource, TEnumerator>(TSource source, ParallelQueryOptions options)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        options.CancellationToken.ThrowIfCancellationRequested();

        if (source.Info.ExactCount is int exact && !options.CancellationToken.CanBeCanceled)
            return exact;

        if (source.Info.IsKnownEmpty)
            return 0;

        long count = LongCount<T, TSource, TEnumerator>(source, options);
        return checked((int)count);
    }

    internal static int Count<T, TSource, TEnumerator, TPredicate>(
        TSource source,
        ParallelQueryOptions options,
        TPredicate predicate)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : struct, IPredicate<T>
    {
        long count = LongCount<T, TSource, TEnumerator, TPredicate>(source, options, predicate);
        return checked((int)count);
    }

    internal static long LongCount<T, TSource, TEnumerator>(TSource source, ParallelQueryOptions options)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        options.CancellationToken.ThrowIfCancellationRequested();

        if (source.Info.ExactCount is int exact && !options.CancellationToken.CanBeCanceled)
            return exact;

        if (source.Info.IsKnownEmpty)
            return 0L;

        return LongCount<T, TSource, TEnumerator, TruePredicate<T>>(source, options, default);
    }

    internal static long LongCount<T, TSource, TEnumerator, TPredicate>(
        TSource source,
        ParallelQueryOptions options,
        TPredicate predicate)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : struct, IPredicate<T>
    {
        options.CancellationToken.ThrowIfCancellationRequested();

        if (source.Info.IsKnownEmpty || source.Info.ExactCount == 0)
            return 0L;

        if (source.CanSlice)
        {
            int total = source.SliceCount;
            if (total == 0)
                return 0L;

            if (!ParallelExecutionEngine.ShouldRunParallel(total, options))
            {
                long[] single = new long[1];
                ParallelExecutionEngine.Run(1, options.CancellationToken,
                    new CountSequentialAction<T, TSource, TEnumerator, TPredicate>(
                        source, predicate, single, options.CancellationToken));
                return single[0];
            }

            int workers = ParallelExecutionEngine.GetWorkerCount(total, options);
            long[] counts = new long[workers];
            int chunkSize = Math.Max(64, total / (workers * 8));
            ParallelExecutionEngine.Run(workers, options.CancellationToken,
                new CountSliceAction<T, TSource, TEnumerator, TPredicate>(
                    source, predicate, counts, total, chunkSize, options.CancellationToken));

            long sum = 0;
            for (int i = 0; i < counts.Length; i++)
                sum = checked(sum + counts[i]);
            return sum;
        }

        if (!ParallelExecutionEngine.ShouldRunParallel(-1, options))
        {
            long[] single = new long[1];
            ParallelExecutionEngine.Run(1, options.CancellationToken,
                new CountSequentialAction<T, TSource, TEnumerator, TPredicate>(
                    source, predicate, single, options.CancellationToken));
            return single[0];
        }

        int pWorkers = ParallelExecutionEngine.GetWorkerCount(-1, options);
        long[] pCounts = new long[pWorkers];
        object? session = source.CreatePartitionSession(pWorkers, ordered: false);
        try
        {
            ParallelExecutionEngine.Run(pWorkers, options.CancellationToken,
                new CountPartitionAction<T, TSource, TEnumerator, TPredicate>(
                    source, session, predicate, pCounts, options.CancellationToken));

            long sum = 0;
            for (int i = 0; i < pCounts.Length; i++)
                sum = checked(sum + pCounts[i]);
            return sum;
        }
        finally
        {
            if (session is IDisposable d)
                d.Dispose();
        }
    }

    internal static bool Any<T, TSource, TEnumerator>(TSource source, ParallelQueryOptions options)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        options.CancellationToken.ThrowIfCancellationRequested();

        if (source.Info.IsKnownEmpty || source.Info.ExactCount == 0)
            return false;

        return Any<T, TSource, TEnumerator, TruePredicate<T>>(source, options, default);
    }

    internal static bool Any<T, TSource, TEnumerator, TPredicate>(
        TSource source,
        ParallelQueryOptions options,
        TPredicate predicate)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : struct, IPredicate<T>
    {
        options.CancellationToken.ThrowIfCancellationRequested();

        if (source.Info.IsKnownEmpty || source.Info.ExactCount == 0)
            return false;

        SharedBoolFlag found = new();

        if (source.CanSlice)
        {
            int total = source.SliceCount;
            if (total == 0)
                return false;

            int workers = ParallelExecutionEngine.ShouldRunParallel(total, options)
                ? ParallelExecutionEngine.GetWorkerCount(total, options)
                : 1;

            int chunkSize = Math.Max(64, total / (workers * 8));
            ParallelExecutionEngine.Run(workers, options.CancellationToken,
                new AnySliceAction<T, TSource, TEnumerator, TPredicate>(
                    source, predicate, found, total, chunkSize, options.CancellationToken));
            return found.Value;
        }

        if (!ParallelExecutionEngine.ShouldRunParallel(-1, options))
        {
            ParallelExecutionEngine.Run(1, options.CancellationToken,
                new AnySequentialAction<T, TSource, TEnumerator, TPredicate>(
                    source, predicate, found, options.CancellationToken));
            return found.Value;
        }

        int pWorkers = ParallelExecutionEngine.GetWorkerCount(-1, options);
        object? session = source.CreatePartitionSession(pWorkers, ordered: false);
        try
        {
            ParallelExecutionEngine.Run(pWorkers, options.CancellationToken,
                new AnyPartitionAction<T, TSource, TEnumerator, TPredicate>(
                    source, session, predicate, found, options.CancellationToken));
            return found.Value;
        }
        finally
        {
            if (session is IDisposable d)
                d.Dispose();
        }
    }

    internal static bool All<T, TSource, TEnumerator, TPredicate>(
        TSource source,
        ParallelQueryOptions options,
        TPredicate predicate)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : struct, IPredicate<T>
    {
        options.CancellationToken.ThrowIfCancellationRequested();

        if (source.Info.IsKnownEmpty || source.Info.ExactCount == 0)
            return true;

        return !Any<T, TSource, TEnumerator, NegatedPredicate<T, TPredicate>>(
            source, options, new NegatedPredicate<T, TPredicate>(predicate));
    }

    internal static bool Contains<T, TSource, TEnumerator>(
        TSource source,
        ParallelQueryOptions options,
        T value,
        IEqualityComparer<T>? comparer = null)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        return Any<T, TSource, TEnumerator, EqualsPredicate<T>>(
            source, options, new EqualsPredicate<T>(value, comparer ?? EqualityComparer<T>.Default));
    }

    internal static T First<T, TSource, TEnumerator>(TSource source, ParallelQueryOptions options)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        if (!TryFirst<T, TSource, TEnumerator, TruePredicate<T>>(source, options, default, out T result))
            throw new InvalidOperationException("Sequence contains no elements.");

        return result;
    }

    internal static T First<T, TSource, TEnumerator, TPredicate>(
        TSource source,
        ParallelQueryOptions options,
        TPredicate predicate)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : struct, IPredicate<T>
    {
        if (!TryFirst<T, TSource, TEnumerator, TPredicate>(source, options, predicate, out T result))
            throw new InvalidOperationException("Sequence contains no matching element.");

        return result;
    }

    internal static T? FirstOrDefault<T, TSource, TEnumerator>(TSource source, ParallelQueryOptions options)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => TryFirst<T, TSource, TEnumerator, TruePredicate<T>>(source, options, default, out T result)
            ? result
            : default;

    internal static T? FirstOrDefault<T, TSource, TEnumerator, TPredicate>(
        TSource source,
        ParallelQueryOptions options,
        TPredicate predicate)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : struct, IPredicate<T>
        => TryFirst<T, TSource, TEnumerator, TPredicate>(source, options, predicate, out T result) ? result : default;

    internal static T Last<T, TSource, TEnumerator>(TSource source, ParallelQueryOptions options)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        if (!TryLast<T, TSource, TEnumerator, TruePredicate<T>>(source, options, default, out T result))
            throw new InvalidOperationException("Sequence contains no elements.");

        return result;
    }

    internal static T Last<T, TSource, TEnumerator, TPredicate>(
        TSource source,
        ParallelQueryOptions options,
        TPredicate predicate)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : struct, IPredicate<T>
    {
        if (!TryLast<T, TSource, TEnumerator, TPredicate>(source, options, predicate, out T result))
            throw new InvalidOperationException("Sequence contains no matching element.");

        return result;
    }

    internal static T? LastOrDefault<T, TSource, TEnumerator>(TSource source, ParallelQueryOptions options)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => TryLast<T, TSource, TEnumerator, TruePredicate<T>>(source, options, default, out T result)
            ? result
            : default;

    internal static T? LastOrDefault<T, TSource, TEnumerator, TPredicate>(
        TSource source,
        ParallelQueryOptions options,
        TPredicate predicate)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : struct, IPredicate<T>
        => TryLast<T, TSource, TEnumerator, TPredicate>(source, options, predicate, out T result) ? result : default;

    internal static T Single<T, TSource, TEnumerator>(TSource source, ParallelQueryOptions options)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => Single<T, TSource, TEnumerator, TruePredicate<T>>(source, options, default);

    internal static T Single<T, TSource, TEnumerator, TPredicate>(
        TSource source,
        ParallelQueryOptions options,
        TPredicate predicate)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : struct, IPredicate<T>
    {
        int status = TrySingle<T, TSource, TEnumerator, TPredicate>(source, options, predicate, out T result);
        if (status == 0)
            throw new InvalidOperationException("Sequence contains no matching element.");
        if (status > 1)
            throw new InvalidOperationException("Sequence contains more than one matching element.");

        return result;
    }

    internal static T? SingleOrDefault<T, TSource, TEnumerator>(TSource source, ParallelQueryOptions options)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => SingleOrDefault<T, TSource, TEnumerator, TruePredicate<T>>(source, options, default);

    internal static T? SingleOrDefault<T, TSource, TEnumerator, TPredicate>(
        TSource source,
        ParallelQueryOptions options,
        TPredicate predicate)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : struct, IPredicate<T>
    {
        int status = TrySingle<T, TSource, TEnumerator, TPredicate>(source, options, predicate, out T result);
        if (status > 1)
            throw new InvalidOperationException("Sequence contains more than one matching element.");

        return status == 1 ? result : default;
    }

    internal static T ElementAt<T, TSource, TEnumerator>(TSource source, ParallelQueryOptions options, int index)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        if (index < 0)
            throw new ArgumentOutOfRangeException(nameof(index));

        if (!TryElementAt<T, TSource, TEnumerator>(source, options, index, out T result))
            throw new ArgumentOutOfRangeException(nameof(index));

        return result;
    }

    internal static T? ElementAtOrDefault<T, TSource, TEnumerator>(TSource source, ParallelQueryOptions options, int index)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        options.CancellationToken.ThrowIfCancellationRequested();
        if (index < 0)
            return default;

        return TryElementAt<T, TSource, TEnumerator>(source, options, index, out T result) ? result : default;
    }

    internal static bool SequenceEqual<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>(
        TFirstSource first,
        ParallelQueryOptions firstOptions,
        TSecondSource second,
        ParallelQueryOptions secondOptions,
        IEqualityComparer<T>? comparer = null)
        where TFirstSource : struct, IVeloParallelSource<T, TFirstEnumerator>
        where TFirstEnumerator : struct, IVeloEnumerator<T>
        where TSecondSource : struct, IVeloParallelSource<T, TSecondEnumerator>
        where TSecondEnumerator : struct, IVeloEnumerator<T>
    {
        firstOptions.CancellationToken.ThrowIfCancellationRequested();
        secondOptions.CancellationToken.ThrowIfCancellationRequested();

        IEqualityComparer<T> cmp = comparer ?? EqualityComparer<T>.Default;

        if (first.CanSlice && second.CanSlice)
        {
            int count1 = first.SliceCount;
            int count2 = second.SliceCount;

            if (first.Info.ExactCount is int e1 && second.Info.ExactCount is int e2 && e1 == count1 && e2 == count2)
            {
                if (count1 != count2)
                    return false;

                if (count1 == 0)
                    return true;

                if (!ParallelExecutionEngine.ShouldRunParallel(count1, firstOptions))
                {
                    bool[] eq = [true];
                    ParallelExecutionEngine.Run(1, firstOptions.CancellationToken,
                        new SequenceEqualSequentialAction<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>(
                            first, second, cmp, eq, firstOptions.CancellationToken));
                    return eq[0];
                }

                int workers = ParallelExecutionEngine.GetWorkerCount(count1, firstOptions);
                SharedBoolFlag mismatch = new();
                int chunkSize = Math.Max(64, count1 / (workers * 4));
                ParallelExecutionEngine.Run(workers, firstOptions.CancellationToken,
                    new SequenceEqualSliceAction<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>(
                        first, second, cmp, mismatch, count1, chunkSize, firstOptions.CancellationToken));
                return !mismatch.Value;
            }
        }

        T[] arr1 = ParallelSourceHelpers.ToArray<T, TFirstSource, TFirstEnumerator>(first, firstOptions, forceOrdered: true);
        T[] arr2 = ParallelSourceHelpers.ToArray<T, TSecondSource, TSecondEnumerator>(second, secondOptions, forceOrdered: true);

        if (arr1.Length != arr2.Length)
            return false;

        if (arr1.Length == 0)
            return true;

        if (arr1.Length >= 512 && ParallelExecutionEngine.ShouldRunParallel(arr1.Length, firstOptions))
        {
            int workers = ParallelExecutionEngine.GetWorkerCount(arr1.Length, firstOptions);
            SharedBoolFlag mismatch = new();
            ParallelExecutionEngine.Run(workers, firstOptions.CancellationToken,
                new SequenceEqualArrayAction<T>(arr1, arr2, cmp, mismatch, workers, firstOptions.CancellationToken));
            return !mismatch.Value;
        }

        CancellationToken ct = firstOptions.CancellationToken;
        for (int i = 0; i < arr1.Length; i++)
        {
            if ((i & 255) == 0)
                ct.ThrowIfCancellationRequested();
            if (!cmp.Equals(arr1[i], arr2[i]))
                return false;
        }

        return true;
    }

    private static bool TryFirst<T, TSource, TEnumerator, TPredicate>(
        TSource source,
        ParallelQueryOptions options,
        TPredicate predicate,
        out T result)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : struct, IPredicate<T>
    {
        options.CancellationToken.ThrowIfCancellationRequested();

        if (source.Info.IsKnownEmpty || source.Info.ExactCount == 0)
        {
            result = default!;
            return false;
        }

        if (source.CanSlice)
        {
            int total = source.SliceCount;
            if (total == 0)
            {
                result = default!;
                return false;
            }

            if (!ParallelExecutionEngine.ShouldRunParallel(total, options))
                return TryFirstSequential<T, TSource, TEnumerator, TPredicate>(source, options.CancellationToken, predicate, out result);

            int workers = ParallelExecutionEngine.GetWorkerCount(total, options);
            if (options.IsOrdered)
            {
                int chunkCount = Math.Min(total, workers * 4);
                SharedBestInt bestChunk = new(chunkCount);
                T[] chunkMatches = new T[chunkCount];
                bool[] chunkFound = new bool[chunkCount];

                ParallelExecutionEngine.Run(Math.Min(workers, chunkCount), options.CancellationToken,
                    new OrderedFirstSliceAction<T, TSource, TEnumerator, TPredicate>(
                        source, predicate, total, chunkCount, bestChunk, chunkMatches, chunkFound, options.CancellationToken));

                int best = bestChunk.Read();
                if (best < chunkCount && chunkFound[best])
                {
                    result = chunkMatches[best];
                    return true;
                }

                result = default!;
                return false;
            }
            else
            {
                SharedBoolFlag found = new();
                T[] workerMatches = new T[workers];
                bool[] workerFound = new bool[workers];
                int chunkSize = Math.Max(64, total / (workers * 8));

                ParallelExecutionEngine.Run(workers, options.CancellationToken,
                    new UnorderedFirstSliceAction<T, TSource, TEnumerator, TPredicate>(
                        source, predicate, found, workerMatches, workerFound, total, chunkSize, options.CancellationToken));

                for (int w = 0; w < workers; w++)
                {
                    if (workerFound[w])
                    {
                        result = workerMatches[w];
                        return true;
                    }
                }

                result = default!;
                return false;
            }
        }

        if (options.IsOrdered && ParallelExecutionEngine.ShouldRunParallel(-1, options))
        {
            T[] items = ParallelSourceHelpers.ToArray<T, TSource, TEnumerator>(source, options, forceOrdered: true);
            for (int i = 0; i < items.Length; i++)
            {
                if (predicate.Invoke(items[i]))
                {
                    result = items[i];
                    return true;
                }
            }

            result = default!;
            return false;
        }

        if (!ParallelExecutionEngine.ShouldRunParallel(-1, options))
            return TryFirstSequential<T, TSource, TEnumerator, TPredicate>(source, options.CancellationToken, predicate, out result);

        int pWorkers = ParallelExecutionEngine.GetWorkerCount(-1, options);
        SharedBoolFlag pFound = new();
        T[] pMatches = new T[pWorkers];
        bool[] pHasMatch = new bool[pWorkers];
        object? session = source.CreatePartitionSession(pWorkers, ordered: false);
        try
        {
            ParallelExecutionEngine.Run(pWorkers, options.CancellationToken,
                new UnorderedFirstPartitionAction<T, TSource, TEnumerator, TPredicate>(
                    source, session, predicate, pFound, pMatches, pHasMatch, options.CancellationToken));

            for (int w = 0; w < pWorkers; w++)
            {
                if (pHasMatch[w])
                {
                    result = pMatches[w];
                    return true;
                }
            }

            result = default!;
            return false;
        }
        finally
        {
            if (session is IDisposable d)
                d.Dispose();
        }
    }

    private static bool TryFirstSequential<T, TSource, TEnumerator, TPredicate>(
        TSource source,
        CancellationToken ct,
        TPredicate predicate,
        out T result)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : struct, IPredicate<T>
    {
        T[] box = new T[1];
        bool[] has = new bool[1];
        ParallelExecutionEngine.Run(1, ct,
            new FirstSequentialAction<T, TSource, TEnumerator, TPredicate>(source, predicate, box, has, ct));
        result = box[0];
        return has[0];
    }

    private static bool TryLast<T, TSource, TEnumerator, TPredicate>(
        TSource source,
        ParallelQueryOptions options,
        TPredicate predicate,
        out T result)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : struct, IPredicate<T>
    {
        options.CancellationToken.ThrowIfCancellationRequested();

        if (source.Info.IsKnownEmpty || source.Info.ExactCount == 0)
        {
            result = default!;
            return false;
        }

        if (!options.IsOrdered)
            return TryFirst<T, TSource, TEnumerator, TPredicate>(source, options, predicate, out result);

        if (source.CanSlice)
        {
            int total = source.SliceCount;
            if (total == 0)
            {
                result = default!;
                return false;
            }

            if (!ParallelExecutionEngine.ShouldRunParallel(total, options))
                return TryLastSequential<T, TSource, TEnumerator, TPredicate>(source, options.CancellationToken, predicate, out result);

            int workers = ParallelExecutionEngine.GetWorkerCount(total, options);
            int chunkCount = Math.Min(total, workers * 4);
            SharedBestInt bestChunk = new(-1);
            T[] chunkMatches = new T[chunkCount];
            bool[] chunkFound = new bool[chunkCount];

            ParallelExecutionEngine.Run(Math.Min(workers, chunkCount), options.CancellationToken,
                new OrderedLastSliceAction<T, TSource, TEnumerator, TPredicate>(
                    source, predicate, total, chunkCount, bestChunk, chunkMatches, chunkFound, options.CancellationToken));

            int best = bestChunk.Read();
            if (best >= 0 && chunkFound[best])
            {
                result = chunkMatches[best];
                return true;
            }

            result = default!;
            return false;
        }

        if (ParallelExecutionEngine.ShouldRunParallel(-1, options))
        {
            T[] items = ParallelSourceHelpers.ToArray<T, TSource, TEnumerator>(source, options, forceOrdered: true);
            for (int i = items.Length - 1; i >= 0; i--)
            {
                if (predicate.Invoke(items[i]))
                {
                    result = items[i];
                    return true;
                }
            }

            result = default!;
            return false;
        }

        return TryLastSequential<T, TSource, TEnumerator, TPredicate>(source, options.CancellationToken, predicate, out result);
    }

    private static bool TryLastSequential<T, TSource, TEnumerator, TPredicate>(
        TSource source,
        CancellationToken ct,
        TPredicate predicate,
        out T result)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : struct, IPredicate<T>
    {
        T[] box = new T[1];
        bool[] has = new bool[1];
        ParallelExecutionEngine.Run(1, ct,
            new LastSequentialAction<T, TSource, TEnumerator, TPredicate>(source, predicate, box, has, ct));
        result = box[0];
        return has[0];
    }

    private static int TrySingle<T, TSource, TEnumerator, TPredicate>(
        TSource source,
        ParallelQueryOptions options,
        TPredicate predicate,
        out T result)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : struct, IPredicate<T>
    {
        options.CancellationToken.ThrowIfCancellationRequested();

        if (source.Info.IsKnownEmpty || source.Info.ExactCount == 0)
        {
            result = default!;
            return 0;
        }

        if (source.CanSlice)
        {
            int total = source.SliceCount;
            if (total == 0)
            {
                result = default!;
                return 0;
            }

            int workers = ParallelExecutionEngine.ShouldRunParallel(total, options)
                ? ParallelExecutionEngine.GetWorkerCount(total, options)
                : 1;

            int[] matchCount = new int[1];
            T[] workerResult = new T[workers];
            int[] workerMatches = new int[workers];
            int chunkSize = Math.Max(64, total / (workers * 8));

            ParallelExecutionEngine.Run(workers, options.CancellationToken,
                new SingleSliceAction<T, TSource, TEnumerator, TPredicate>(
                    source, predicate, matchCount, workerResult, workerMatches, total, chunkSize, options.CancellationToken));

            int totalFound = 0;
            T foundVal = default!;
            for (int w = 0; w < workers; w++)
            {
                if (workerMatches[w] > 0)
                {
                    totalFound += workerMatches[w];
                    foundVal = workerResult[w];
                }
            }

            result = totalFound == 1 ? foundVal : default!;
            return totalFound;
        }

        if (!ParallelExecutionEngine.ShouldRunParallel(-1, options))
        {
            int[] matchCount = new int[1];
            T[] box = new T[1];
            ParallelExecutionEngine.Run(1, options.CancellationToken,
                new SingleSequentialAction<T, TSource, TEnumerator, TPredicate>(
                    source, predicate, matchCount, box, options.CancellationToken));
            result = matchCount[0] == 1 ? box[0] : default!;
            return matchCount[0];
        }

        int pWorkers = ParallelExecutionEngine.GetWorkerCount(-1, options);
        int[] pMatchCount = new int[1];
        T[] pWorkerResult = new T[pWorkers];
        int[] pWorkerMatches = new int[pWorkers];
        object? session = source.CreatePartitionSession(pWorkers, ordered: false);
        try
        {
            ParallelExecutionEngine.Run(pWorkers, options.CancellationToken,
                new SinglePartitionAction<T, TSource, TEnumerator, TPredicate>(
                    source, session, predicate, pMatchCount, pWorkerResult, pWorkerMatches, options.CancellationToken));

            int totalFound = 0;
            T foundVal = default!;
            for (int w = 0; w < pWorkers; w++)
            {
                if (pWorkerMatches[w] > 0)
                {
                    totalFound += pWorkerMatches[w];
                    foundVal = pWorkerResult[w];
                }
            }

            result = totalFound == 1 ? foundVal : default!;
            return totalFound;
        }
        finally
        {
            if (session is IDisposable d)
                d.Dispose();
        }
    }

    private static bool TryElementAt<T, TSource, TEnumerator>(
        TSource source,
        ParallelQueryOptions options,
        int index,
        out T result)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        options.CancellationToken.ThrowIfCancellationRequested();

        if (source.Info.IsKnownEmpty || source.Info.ExactCount == 0)
        {
            result = default!;
            return false;
        }

        if (source.CanSlice && source.Info.ExactCount is int exactCount && exactCount == source.SliceCount)
        {
            if (index >= exactCount)
            {
                result = default!;
                return false;
            }

            TEnumerator e = source.GetSliceEnumerator(index, 1);
            try
            {
                if (e.MoveNext())
                {
                    result = e.Current;
                    return true;
                }

                result = default!;
                return false;
            }
            finally
            {
                e.Dispose();
            }
        }

        if (options.IsOrdered && ParallelExecutionEngine.ShouldRunParallel(-1, options))
        {
            T[] items = ParallelSourceHelpers.ToArray<T, TSource, TEnumerator>(source, options, forceOrdered: true);
            if ((uint)index < (uint)items.Length)
            {
                result = items[index];
                return true;
            }

            result = default!;
            return false;
        }

        T[] box = new T[1];
        bool[] found = new bool[1];
        ParallelExecutionEngine.Run(1, options.CancellationToken,
            new ElementAtSequentialAction<T, TSource, TEnumerator>(
                source, index, box, found, options.CancellationToken));
        result = box[0];
        return found[0];
    }

    internal readonly struct TruePredicate<T> : IPredicate<T>
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Invoke(T value) => true;
    }

    internal readonly struct NegatedPredicate<T, TPredicate>(TPredicate inner) : IPredicate<T>
        where TPredicate : struct, IPredicate<T>
    {
        private readonly TPredicate _inner = inner;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Invoke(T value) => !_inner.Invoke(value);
    }

    internal readonly struct EqualsPredicate<T>(T target, IEqualityComparer<T> comparer) : IPredicate<T>
    {
        private readonly T _target = target;
        private readonly IEqualityComparer<T> _comparer = comparer;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Invoke(T value) => _comparer.Equals(value, _target);
    }

    private readonly struct ForAllSliceAction<T, TSource, TEnumerator>(
        TSource source, int total, int workers, Action<T> action, CancellationToken ct) : IParallelWorkerAction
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
                int i = 0;
                while (e.MoveNext())
                {
                    if ((i++ & 255) == 0)
                        ct.ThrowIfCancellationRequested();
                    action(e.Current);
                }
            }
            finally
            {
                e.Dispose();
            }
        }
    }

    private readonly struct ForAllSequentialAction<T, TSource, TEnumerator>(
        TSource source, Action<T> action, CancellationToken ct) : IParallelWorkerAction
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        public void Execute(int workerId)
        {
            TEnumerator e = source.GetEnumerator();
            try
            {
                int i = 0;
                while (e.MoveNext())
                {
                    if ((i++ & 255) == 0)
                        ct.ThrowIfCancellationRequested();
                    action(e.Current);
                }
            }
            finally
            {
                e.Dispose();
            }
        }
    }

    private readonly struct ForAllPartitionAction<T, TSource, TEnumerator>(
        TSource source, object? session, Action<T> action, CancellationToken ct) : IParallelWorkerAction
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        public void Execute(int workerId)
        {
            TEnumerator e = source.GetPartitionEnumerator(workerId, session);
            try
            {
                int i = 0;
                while (e.MoveNext())
                {
                    if ((i++ & 255) == 0)
                        ct.ThrowIfCancellationRequested();
                    action(e.Current);
                }
            }
            finally
            {
                e.Dispose();
            }
        }
    }

    private readonly struct CountSequentialAction<T, TSource, TEnumerator, TPredicate>(
        TSource source, TPredicate predicate, long[] result, CancellationToken ct) : IParallelWorkerAction
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : struct, IPredicate<T>
    {
        public void Execute(int workerId)
        {
            long count = 0;
            TEnumerator e = source.GetEnumerator();
            TPredicate pred = predicate;
            try
            {
                int i = 0;
                while (e.MoveNext())
                {
                    if ((i++ & 255) == 0)
                        ct.ThrowIfCancellationRequested();
                    if (pred.Invoke(e.Current))
                        count++;
                }
            }
            finally
            {
                e.Dispose();
            }

            result[0] = count;
        }
    }

    private readonly struct CountSliceAction<T, TSource, TEnumerator, TPredicate>(
        TSource source, TPredicate predicate, long[] counts, int total, int chunkSize, CancellationToken ct) : IParallelWorkerAction
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : struct, IPredicate<T>
    {
        private readonly int[] _nextOffset = new int[1];

        public void Execute(int workerId)
        {
            long localCount = 0;
            TPredicate pred = predicate;
            while (true)
            {
                ct.ThrowIfCancellationRequested();
                int end = Interlocked.Add(ref _nextOffset[0], chunkSize);
                int start = end - chunkSize;
                if (start >= total)
                    break;

                int len = Math.Min(chunkSize, total - start);
                TEnumerator e = source.GetSliceEnumerator(start, len);
                try
                {
                    int i = 0;
                    while (e.MoveNext())
                    {
                        if ((i++ & 255) == 0)
                            ct.ThrowIfCancellationRequested();
                        if (pred.Invoke(e.Current))
                            localCount++;
                    }
                }
                finally
                {
                    e.Dispose();
                }
            }

            counts[workerId] = localCount;
        }
    }

    private readonly struct CountPartitionAction<T, TSource, TEnumerator, TPredicate>(
        TSource source, object? session, TPredicate predicate, long[] counts, CancellationToken ct) : IParallelWorkerAction
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : struct, IPredicate<T>
    {
        public void Execute(int workerId)
        {
            long localCount = 0;
            TPredicate pred = predicate;
            TEnumerator e = source.GetPartitionEnumerator(workerId, session);
            try
            {
                int i = 0;
                while (e.MoveNext())
                {
                    if ((i++ & 255) == 0)
                        ct.ThrowIfCancellationRequested();
                    if (pred.Invoke(e.Current))
                        localCount++;
                }
            }
            finally
            {
                e.Dispose();
            }

            counts[workerId] = localCount;
        }
    }

    private readonly struct AnySliceAction<T, TSource, TEnumerator, TPredicate>(
        TSource source, TPredicate predicate, SharedBoolFlag found, int total, int chunkSize, CancellationToken ct) : IParallelWorkerAction
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : struct, IPredicate<T>
    {
        private readonly int[] _nextOffset = new int[1];

        public void Execute(int workerId)
        {
            TPredicate pred = predicate;
            while (!found.Value)
            {
                ct.ThrowIfCancellationRequested();
                int end = Interlocked.Add(ref _nextOffset[0], chunkSize);
                int start = end - chunkSize;
                if (start >= total)
                    return;

                int len = Math.Min(chunkSize, total - start);
                TEnumerator e = source.GetSliceEnumerator(start, len);
                try
                {
                    int i = 0;
                    while (e.MoveNext())
                    {
                        if ((i++ & 255) == 0)
                        {
                            ct.ThrowIfCancellationRequested();
                            if (found.Value)
                                return;
                        }

                        if (pred.Invoke(e.Current))
                        {
                            found.Value = true;
                            return;
                        }
                    }
                }
                finally
                {
                    e.Dispose();
                }
            }
        }
    }

    private readonly struct AnySequentialAction<T, TSource, TEnumerator, TPredicate>(
        TSource source, TPredicate predicate, SharedBoolFlag found, CancellationToken ct) : IParallelWorkerAction
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : struct, IPredicate<T>
    {
        public void Execute(int workerId)
        {
            TPredicate pred = predicate;
            TEnumerator e = source.GetEnumerator();
            try
            {
                int i = 0;
                while (e.MoveNext())
                {
                    if ((i++ & 255) == 0)
                        ct.ThrowIfCancellationRequested();
                    if (pred.Invoke(e.Current))
                    {
                        found.Value = true;
                        return;
                    }
                }
            }
            finally
            {
                e.Dispose();
            }
        }
    }

    private readonly struct AnyPartitionAction<T, TSource, TEnumerator, TPredicate>(
        TSource source, object? session, TPredicate predicate, SharedBoolFlag found, CancellationToken ct) : IParallelWorkerAction
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : struct, IPredicate<T>
    {
        public void Execute(int workerId)
        {
            TPredicate pred = predicate;
            TEnumerator e = source.GetPartitionEnumerator(workerId, session);
            try
            {
                int i = 0;
                while (e.MoveNext())
                {
                    if ((i++ & 255) == 0)
                    {
                        ct.ThrowIfCancellationRequested();
                        if (found.Value)
                            return;
                    }

                    if (pred.Invoke(e.Current))
                    {
                        found.Value = true;
                        return;
                    }
                }
            }
            finally
            {
                e.Dispose();
            }
        }
    }

    private readonly struct OrderedFirstSliceAction<T, TSource, TEnumerator, TPredicate>(
        TSource source, TPredicate predicate, int total, int chunkCount,
        SharedBestInt bestChunk, T[] chunkMatches, bool[] chunkFound, CancellationToken ct) : IParallelWorkerAction
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : struct, IPredicate<T>
    {
        private readonly int[] _nextChunk = new int[1];

        public void Execute(int workerId)
        {
            TPredicate pred = predicate;
            while (true)
            {
                ct.ThrowIfCancellationRequested();
                int chunkId = Interlocked.Increment(ref _nextChunk[0]) - 1;
                if (chunkId >= chunkCount || chunkId >= bestChunk.Read())
                    return;

                int start = (int)((long)chunkId * total / chunkCount);
                int end = (int)((long)(chunkId + 1) * total / chunkCount);
                int len = end - start;
                if (len <= 0)
                    continue;

                TEnumerator e = source.GetSliceEnumerator(start, len);
                try
                {
                    int i = 0;
                    while (e.MoveNext())
                    {
                        if ((i++ & 255) == 0)
                        {
                            ct.ThrowIfCancellationRequested();
                            if (chunkId >= bestChunk.Read())
                                return;
                        }

                        T current = e.Current;
                        if (pred.Invoke(current))
                        {
                            chunkMatches[chunkId] = current;
                            chunkFound[chunkId] = true;
                            bestChunk.TryMinimize(chunkId);
                            return;
                        }
                    }
                }
                finally
                {
                    e.Dispose();
                }
            }
        }
    }

    private readonly struct UnorderedFirstSliceAction<T, TSource, TEnumerator, TPredicate>(
        TSource source, TPredicate predicate, SharedBoolFlag found,
        T[] workerMatches, bool[] workerFound, int total, int chunkSize, CancellationToken ct) : IParallelWorkerAction
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : struct, IPredicate<T>
    {
        private readonly int[] _nextOffset = new int[1];

        public void Execute(int workerId)
        {
            TPredicate pred = predicate;
            while (!found.Value)
            {
                ct.ThrowIfCancellationRequested();
                int end = Interlocked.Add(ref _nextOffset[0], chunkSize);
                int start = end - chunkSize;
                if (start >= total)
                    return;

                int len = Math.Min(chunkSize, total - start);
                TEnumerator e = source.GetSliceEnumerator(start, len);
                try
                {
                    int i = 0;
                    while (e.MoveNext())
                    {
                        if ((i++ & 255) == 0)
                        {
                            ct.ThrowIfCancellationRequested();
                            if (found.Value)
                                return;
                        }

                        T current = e.Current;
                        if (pred.Invoke(current))
                        {
                            workerMatches[workerId] = current;
                            workerFound[workerId] = true;
                            found.Value = true;
                            return;
                        }
                    }
                }
                finally
                {
                    e.Dispose();
                }
            }
        }
    }

    private readonly struct UnorderedFirstPartitionAction<T, TSource, TEnumerator, TPredicate>(
        TSource source, object? session, TPredicate predicate, SharedBoolFlag found,
        T[] workerMatches, bool[] workerFound, CancellationToken ct) : IParallelWorkerAction
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : struct, IPredicate<T>
    {
        public void Execute(int workerId)
        {
            TPredicate pred = predicate;
            TEnumerator e = source.GetPartitionEnumerator(workerId, session);
            try
            {
                int i = 0;
                while (e.MoveNext())
                {
                    if ((i++ & 255) == 0)
                    {
                        ct.ThrowIfCancellationRequested();
                        if (found.Value)
                            return;
                    }

                    T current = e.Current;
                    if (pred.Invoke(current))
                    {
                        workerMatches[workerId] = current;
                        workerFound[workerId] = true;
                        found.Value = true;
                        return;
                    }
                }
            }
            finally
            {
                e.Dispose();
            }
        }
    }

    private readonly struct FirstSequentialAction<T, TSource, TEnumerator, TPredicate>(
        TSource source, TPredicate predicate, T[] box, bool[] has, CancellationToken ct) : IParallelWorkerAction
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : struct, IPredicate<T>
    {
        public void Execute(int workerId)
        {
            TPredicate pred = predicate;
            TEnumerator e = source.GetEnumerator();
            try
            {
                int i = 0;
                while (e.MoveNext())
                {
                    if ((i++ & 255) == 0)
                        ct.ThrowIfCancellationRequested();
                    T current = e.Current;
                    if (pred.Invoke(current))
                    {
                        box[0] = current;
                        has[0] = true;
                        return;
                    }
                }
            }
            finally
            {
                e.Dispose();
            }
        }
    }

    private readonly struct OrderedLastSliceAction<T, TSource, TEnumerator, TPredicate>(
        TSource source, TPredicate predicate, int total, int chunkCount,
        SharedBestInt bestChunk, T[] chunkMatches, bool[] chunkFound, CancellationToken ct) : IParallelWorkerAction
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : struct, IPredicate<T>
    {
        private readonly int[] _nextChunkFromEnd = [chunkCount - 1];

        public void Execute(int workerId)
        {
            TPredicate pred = predicate;
            while (true)
            {
                ct.ThrowIfCancellationRequested();
                int chunkId = Interlocked.Decrement(ref _nextChunkFromEnd[0]) + 1;
                if (chunkId < 0 || chunkId <= bestChunk.Read())
                    return;

                int start = (int)((long)chunkId * total / chunkCount);
                int end = (int)((long)(chunkId + 1) * total / chunkCount);
                int len = end - start;
                if (len <= 0)
                    continue;

                TEnumerator e = source.GetSliceEnumerator(start, len);
                try
                {
                    bool foundInChunk = false;
                    T lastInChunk = default!;
                    int i = 0;
                    while (e.MoveNext())
                    {
                        if ((i++ & 255) == 0)
                        {
                            ct.ThrowIfCancellationRequested();
                            if (chunkId <= bestChunk.Read())
                                return;
                        }

                        T current = e.Current;
                        if (pred.Invoke(current))
                        {
                            lastInChunk = current;
                            foundInChunk = true;
                        }
                    }

                    if (foundInChunk)
                    {
                        chunkMatches[chunkId] = lastInChunk;
                        chunkFound[chunkId] = true;
                        bestChunk.TryMaximize(chunkId);
                    }
                }
                finally
                {
                    e.Dispose();
                }
            }
        }
    }

    private readonly struct LastSequentialAction<T, TSource, TEnumerator, TPredicate>(
        TSource source, TPredicate predicate, T[] box, bool[] has, CancellationToken ct) : IParallelWorkerAction
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : struct, IPredicate<T>
    {
        public void Execute(int workerId)
        {
            TPredicate pred = predicate;
            TEnumerator e = source.GetEnumerator();
            try
            {
                int i = 0;
                while (e.MoveNext())
                {
                    if ((i++ & 255) == 0)
                        ct.ThrowIfCancellationRequested();
                    T current = e.Current;
                    if (pred.Invoke(current))
                    {
                        box[0] = current;
                        has[0] = true;
                    }
                }
            }
            finally
            {
                e.Dispose();
            }
        }
    }

    private readonly struct SingleSliceAction<T, TSource, TEnumerator, TPredicate>(
        TSource source, TPredicate predicate, int[] globalCount,
        T[] workerResult, int[] workerMatches, int total, int chunkSize, CancellationToken ct) : IParallelWorkerAction
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : struct, IPredicate<T>
    {
        private readonly int[] _nextOffset = new int[1];

        public void Execute(int workerId)
        {
            TPredicate pred = predicate;
            while (Volatile.Read(ref globalCount[0]) <= 1)
            {
                ct.ThrowIfCancellationRequested();
                int end = Interlocked.Add(ref _nextOffset[0], chunkSize);
                int start = end - chunkSize;
                if (start >= total)
                    return;

                int len = Math.Min(chunkSize, total - start);
                TEnumerator e = source.GetSliceEnumerator(start, len);
                try
                {
                    int i = 0;
                    while (e.MoveNext())
                    {
                        if ((i++ & 255) == 0)
                        {
                            ct.ThrowIfCancellationRequested();
                            if (Volatile.Read(ref globalCount[0]) > 1)
                                return;
                        }

                        T current = e.Current;
                        if (pred.Invoke(current))
                        {
                            workerResult[workerId] = current;
                            workerMatches[workerId]++;
                            if (Interlocked.Increment(ref globalCount[0]) > 1)
                                return;
                        }
                    }
                }
                finally
                {
                    e.Dispose();
                }
            }
        }
    }

    private readonly struct SinglePartitionAction<T, TSource, TEnumerator, TPredicate>(
        TSource source, object? session, TPredicate predicate, int[] globalCount,
        T[] workerResult, int[] workerMatches, CancellationToken ct) : IParallelWorkerAction
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : struct, IPredicate<T>
    {
        public void Execute(int workerId)
        {
            TPredicate pred = predicate;
            TEnumerator e = source.GetPartitionEnumerator(workerId, session);
            try
            {
                int i = 0;
                while (e.MoveNext())
                {
                    if ((i++ & 255) == 0)
                    {
                        ct.ThrowIfCancellationRequested();
                        if (Volatile.Read(ref globalCount[0]) > 1)
                            return;
                    }

                    T current = e.Current;
                    if (pred.Invoke(current))
                    {
                        workerResult[workerId] = current;
                        workerMatches[workerId]++;
                        if (Interlocked.Increment(ref globalCount[0]) > 1)
                            return;
                    }
                }
            }
            finally
            {
                e.Dispose();
            }
        }
    }

    private readonly struct SingleSequentialAction<T, TSource, TEnumerator, TPredicate>(
        TSource source, TPredicate predicate, int[] matchCount, T[] box, CancellationToken ct) : IParallelWorkerAction
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : struct, IPredicate<T>
    {
        public void Execute(int workerId)
        {
            TPredicate pred = predicate;
            TEnumerator e = source.GetEnumerator();
            try
            {
                int i = 0;
                while (e.MoveNext())
                {
                    if ((i++ & 255) == 0)
                        ct.ThrowIfCancellationRequested();
                    T current = e.Current;
                    if (pred.Invoke(current))
                    {
                        box[0] = current;
                        matchCount[0]++;
                        if (matchCount[0] > 1)
                            return;
                    }
                }
            }
            finally
            {
                e.Dispose();
            }
        }
    }

    private readonly struct ElementAtSequentialAction<T, TSource, TEnumerator>(
        TSource source, int targetIndex, T[] box, bool[] found, CancellationToken ct) : IParallelWorkerAction
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        public void Execute(int workerId)
        {
            TEnumerator e = source.GetEnumerator();
            try
            {
                int i = 0;
                while (e.MoveNext())
                {
                    if ((i & 255) == 0)
                        ct.ThrowIfCancellationRequested();
                    if (i == targetIndex)
                    {
                        box[0] = e.Current;
                        found[0] = true;
                        return;
                    }

                    i++;
                }
            }
            finally
            {
                e.Dispose();
            }
        }
    }

    private readonly struct SequenceEqualSequentialAction<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>(
        TFirstSource first, TSecondSource second, IEqualityComparer<T> comparer, bool[] equal, CancellationToken ct) : IParallelWorkerAction
        where TFirstSource : struct, IVeloParallelSource<T, TFirstEnumerator>
        where TFirstEnumerator : struct, IVeloEnumerator<T>
        where TSecondSource : struct, IVeloParallelSource<T, TSecondEnumerator>
        where TSecondEnumerator : struct, IVeloEnumerator<T>
    {
        public void Execute(int workerId)
        {
            TFirstEnumerator e1 = first.GetEnumerator();
            TSecondEnumerator e2 = second.GetEnumerator();
            try
            {
                int i = 0;
                while (true)
                {
                    if ((i++ & 255) == 0)
                        ct.ThrowIfCancellationRequested();

                    bool m1 = e1.MoveNext();
                    bool m2 = e2.MoveNext();
                    if (m1 != m2)
                    {
                        equal[0] = false;
                        return;
                    }

                    if (!m1)
                        return;

                    if (!comparer.Equals(e1.Current, e2.Current))
                    {
                        equal[0] = false;
                        return;
                    }
                }
            }
            finally
            {
                e1.Dispose();
                e2.Dispose();
            }
        }
    }

    private readonly struct SequenceEqualSliceAction<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>(
        TFirstSource first, TSecondSource second, IEqualityComparer<T> comparer,
        SharedBoolFlag mismatch, int total, int chunkSize, CancellationToken ct) : IParallelWorkerAction
        where TFirstSource : struct, IVeloParallelSource<T, TFirstEnumerator>
        where TFirstEnumerator : struct, IVeloEnumerator<T>
        where TSecondSource : struct, IVeloParallelSource<T, TSecondEnumerator>
        where TSecondEnumerator : struct, IVeloEnumerator<T>
    {
        private readonly int[] _nextOffset = new int[1];

        public void Execute(int workerId)
        {
            while (!mismatch.Value)
            {
                ct.ThrowIfCancellationRequested();
                int end = Interlocked.Add(ref _nextOffset[0], chunkSize);
                int start = end - chunkSize;
                if (start >= total)
                    return;

                int len = Math.Min(chunkSize, total - start);
                TFirstEnumerator e1 = first.GetSliceEnumerator(start, len);
                TSecondEnumerator e2 = second.GetSliceEnumerator(start, len);
                try
                {
                    int i = 0;
                    while (e1.MoveNext() && e2.MoveNext())
                    {
                        if ((i++ & 255) == 0)
                        {
                            ct.ThrowIfCancellationRequested();
                            if (mismatch.Value)
                                return;
                        }

                        if (!comparer.Equals(e1.Current, e2.Current))
                        {
                            mismatch.Value = true;
                            return;
                        }
                    }
                }
                finally
                {
                    e1.Dispose();
                    e2.Dispose();
                }
            }
        }
    }

    private readonly struct SequenceEqualArrayAction<T>(
        T[] first, T[] second, IEqualityComparer<T> comparer, SharedBoolFlag mismatch, int workers, CancellationToken ct) : IParallelWorkerAction
    {
        public void Execute(int workerId)
        {
            int start = (int)((long)workerId * first.Length / workers);
            int end = (int)((long)(workerId + 1) * first.Length / workers);
            for (int i = start; i < end; i++)
            {
                if ((i & 255) == 0)
                {
                    ct.ThrowIfCancellationRequested();
                    if (mismatch.Value)
                        return;
                }

                if (!comparer.Equals(first[i], second[i]))
                {
                    mismatch.Value = true;
                    return;
                }
            }
        }
    }
}
