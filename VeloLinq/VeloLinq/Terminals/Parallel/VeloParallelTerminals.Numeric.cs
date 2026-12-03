using System.Numerics;
using System.Runtime.CompilerServices;
using VeloLinq.Interfaces;
using VeloLinq.Structures.Parallel.Abstractions;

namespace VeloLinq;

internal static partial class VeloParallelTerminals
{
    internal static T Sum<T, TSource, TEnumerator>(TSource source, ParallelQueryOptions options)
        where T : INumber<T>
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        options.CancellationToken.ThrowIfCancellationRequested();

        if (source.Info.IsKnownEmpty || source.Info.ExactCount == 0)
            return T.Zero;

        if (typeof(T) == typeof(float))
        {
            double fSum = SumFloatAsDouble<T, TSource, TEnumerator>(source, options);
            return T.CreateTruncating(fSum);
        }

        if (source.CanSlice)
        {
            int total = source.SliceCount;
            if (total == 0)
                return T.Zero;

            if (!ParallelExecutionEngine.ShouldRunParallel(total, options))
            {
                var single = new T[1];
                ParallelExecutionEngine.Run(1, options.CancellationToken,
                    new SumSequentialAction<T, TSource, TEnumerator>(source, single, options.CancellationToken));
                return single[0];
            }

            int workers = ParallelExecutionEngine.GetWorkerCount(total, options);
            var sums = new T[workers];
            int chunkSize = Math.Max(64, total / (workers * 8));
            ParallelExecutionEngine.Run(workers, options.CancellationToken,
                new SumSliceAction<T, TSource, TEnumerator>(source, sums, total, chunkSize, options.CancellationToken));

            return CombineSums(sums);
        }

        if (!ParallelExecutionEngine.ShouldRunParallel(-1, options))
        {
            var single = new T[1];
            ParallelExecutionEngine.Run(1, options.CancellationToken,
                new SumSequentialAction<T, TSource, TEnumerator>(source, single, options.CancellationToken));
            return single[0];
        }

        int pWorkers = ParallelExecutionEngine.GetWorkerCount(-1, options);
        var pSums = new T[pWorkers];
        object? session = source.CreatePartitionSession(pWorkers, ordered: false);
        try
        {
            ParallelExecutionEngine.Run(pWorkers, options.CancellationToken,
                new SumPartitionAction<T, TSource, TEnumerator>(source, session, pSums, options.CancellationToken));

            return CombineSums(pSums);
        }
        finally
        {
            if (session is IDisposable d)
                d.Dispose();
        }
    }

    private static T CombineSums<T>(T[] sums)
        where T : INumber<T>
    {
        try
        {
            T total = T.Zero;
            for (int i = 0; i < sums.Length; i++)
            {
                checked
                { total += sums[i]; }
            }

            return total;
        }
        catch (OverflowException ex)
        {
            throw new AggregateException(ex);
        }
    }

    private static double SumFloatAsDouble<T, TSource, TEnumerator>(TSource source, ParallelQueryOptions options)
        where T : INumber<T>
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        if (source.CanSlice)
        {
            int total = source.SliceCount;
            if (total == 0)
                return 0d;

            if (!ParallelExecutionEngine.ShouldRunParallel(total, options))
            {
                double[] single = new double[1];
                ParallelExecutionEngine.Run(1, options.CancellationToken,
                    new SumFloatSequentialAction<T, TSource, TEnumerator>(source, single, options.CancellationToken));
                return single[0];
            }

            int workers = ParallelExecutionEngine.GetWorkerCount(total, options);
            double[] sums = new double[workers];
            int chunkSize = Math.Max(64, total / (workers * 8));
            ParallelExecutionEngine.Run(workers, options.CancellationToken,
                new SumFloatSliceAction<T, TSource, TEnumerator>(source, sums, total, chunkSize, options.CancellationToken));

            double totalSum = 0d;
            for (int i = 0; i < sums.Length; i++)
                totalSum += sums[i];
            return totalSum;
        }

        if (!ParallelExecutionEngine.ShouldRunParallel(-1, options))
        {
            double[] single = new double[1];
            ParallelExecutionEngine.Run(1, options.CancellationToken,
                new SumFloatSequentialAction<T, TSource, TEnumerator>(source, single, options.CancellationToken));
            return single[0];
        }

        int pWorkers = ParallelExecutionEngine.GetWorkerCount(-1, options);
        double[] pSums = new double[pWorkers];
        object? session = source.CreatePartitionSession(pWorkers, ordered: false);
        try
        {
            ParallelExecutionEngine.Run(pWorkers, options.CancellationToken,
                new SumFloatPartitionAction<T, TSource, TEnumerator>(source, session, pSums, options.CancellationToken));

            double totalSum = 0d;
            for (int i = 0; i < pSums.Length; i++)
                totalSum += pSums[i];
            return totalSum;
        }
        finally
        {
            if (session is IDisposable d)
                d.Dispose();
        }
    }

    internal static double AverageInt<TSource, TEnumerator>(TSource source, ParallelQueryOptions options)
        where TSource : struct, IVeloParallelSource<int, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<int>
    {
        (long sum, long count) = AccumulateLongSumAndCount<int, TSource, TEnumerator, IntToLongConverter>(source, options);
        if (count == 0)
            throw new InvalidOperationException("Sequence contains no elements.");
        return (double)sum / count;
    }

    internal static double AverageLong<TSource, TEnumerator>(TSource source, ParallelQueryOptions options)
        where TSource : struct, IVeloParallelSource<long, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<long>
    {
        (long sum, long count) = AccumulateLongSumAndCount<long, TSource, TEnumerator, LongIdentityConverter>(source, options);
        if (count == 0)
            throw new InvalidOperationException("Sequence contains no elements.");
        return (double)sum / count;
    }

    internal static float AverageFloat<TSource, TEnumerator>(TSource source, ParallelQueryOptions options)
        where TSource : struct, IVeloParallelSource<float, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<float>
    {
        (double sum, long count) = AccumulateDoubleSumAndCount<float, TSource, TEnumerator, FloatToDoubleConverter>(source, options);
        if (count == 0)
            throw new InvalidOperationException("Sequence contains no elements.");
        return (float)(sum / count);
    }

    internal static double AverageDouble<TSource, TEnumerator>(TSource source, ParallelQueryOptions options)
        where TSource : struct, IVeloParallelSource<double, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<double>
    {
        (double sum, long count) = AccumulateDoubleSumAndCount<double, TSource, TEnumerator, DoubleIdentityConverter>(source, options);
        if (count == 0)
            throw new InvalidOperationException("Sequence contains no elements.");
        return sum / count;
    }

    internal static decimal AverageDecimal<TSource, TEnumerator>(TSource source, ParallelQueryOptions options)
        where TSource : struct, IVeloParallelSource<decimal, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<decimal>
    {
        (decimal sum, long count) = AccumulateDecimalSumAndCount<TSource, TEnumerator>(source, options);
        if (count == 0)
            throw new InvalidOperationException("Sequence contains no elements.");
        return sum / count;
    }

    internal static T Min<T, TSource, TEnumerator>(TSource source, ParallelQueryOptions options)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => MinMax<T, TSource, TEnumerator>(source, options, maximum: false);

    internal static T Max<T, TSource, TEnumerator>(TSource source, ParallelQueryOptions options)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => MinMax<T, TSource, TEnumerator>(source, options, maximum: true);

    private static T MinMax<T, TSource, TEnumerator>(TSource source, ParallelQueryOptions options, bool maximum)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        options.CancellationToken.ThrowIfCancellationRequested();

        if (source.Info.IsKnownEmpty || source.Info.ExactCount == 0)
        {
            if (default(T) is null)
                return default!;
            throw new InvalidOperationException("Sequence contains no elements.");
        }

        if (!maximum && source.Info.IsSortedAscending && source.CanSlice)
        {
            var box = new T[1];
            bool[] hasAny = new bool[1];
            bool[] hasVal = new bool[1];
            ParallelExecutionEngine.Run(1, options.CancellationToken,
                new SortedMinSequentialAction<T, TSource, TEnumerator>(source, box, hasAny, hasVal, options.CancellationToken));
            if (!hasAny[0])
            {
                if (default(T) is null)
                    return default!;
                throw new InvalidOperationException("Sequence contains no elements.");
            }

            return hasVal[0] ? box[0] : default!;
        }

        if (source.CanSlice)
        {
            int total = source.SliceCount;
            if (total == 0)
            {
                if (default(T) is null)
                    return default!;
                throw new InvalidOperationException("Sequence contains no elements.");
            }

            if (!ParallelExecutionEngine.ShouldRunParallel(total, options))
                return MinMaxSequential<T, TSource, TEnumerator>(source, maximum, options.CancellationToken);

            int workers = ParallelExecutionEngine.GetWorkerCount(total, options);
            var extrema = new T[workers];
            bool[] hasAny = new bool[workers];
            bool[] hasValue = new bool[workers];
            int chunkSize = Math.Max(64, total / (workers * 8));

            ParallelExecutionEngine.Run(workers, options.CancellationToken,
                new MinMaxSliceAction<T, TSource, TEnumerator>(
                    source, maximum, extrema, hasAny, hasValue, total, chunkSize, options.CancellationToken));

            return CombineExtrema(extrema, hasAny, hasValue, maximum);
        }

        if (!ParallelExecutionEngine.ShouldRunParallel(-1, options))
            return MinMaxSequential<T, TSource, TEnumerator>(source, maximum, options.CancellationToken);

        int pWorkers = ParallelExecutionEngine.GetWorkerCount(-1, options);
        var pExtrema = new T[pWorkers];
        bool[] pHasAny = new bool[pWorkers];
        bool[] pHasValue = new bool[pWorkers];
        object? session = source.CreatePartitionSession(pWorkers, ordered: false);
        try
        {
            ParallelExecutionEngine.Run(pWorkers, options.CancellationToken,
                new MinMaxPartitionAction<T, TSource, TEnumerator>(
                    source, session, maximum, pExtrema, pHasAny, pHasValue, options.CancellationToken));

            return CombineExtrema(pExtrema, pHasAny, pHasValue, maximum);
        }
        finally
        {
            if (session is IDisposable d)
                d.Dispose();
        }
    }

    private static T MinMaxSequential<T, TSource, TEnumerator>(TSource source, bool maximum, CancellationToken ct)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        var extrema = new T[1];
        bool[] hasAny = new bool[1];
        bool[] hasValue = new bool[1];
        ParallelExecutionEngine.Run(1, ct,
            new MinMaxSequentialAction<T, TSource, TEnumerator>(source, maximum, extrema, hasAny, hasValue, ct));
        return CombineExtrema(extrema, hasAny, hasValue, maximum);
    }

    private static T CombineExtrema<T>(T[] extrema, bool[] hasAny, bool[] hasValue, bool maximum)
    {
        bool any = false;
        bool hasBest = false;
        T best = default!;
        Comparer<T> comparer = Comparer<T>.Default;

        for (int i = 0; i < extrema.Length; i++)
        {
            if (!hasAny[i])
                continue;
            any = true;
            if (!hasValue[i])
                continue;

            T candidate = extrema[i];
            if (!maximum)
            {
                if (IsNaN(candidate))
                    return candidate;
                if (!hasBest || comparer.Compare(candidate, best) < 0)
                {
                    best = candidate;
                    hasBest = true;
                }
            }
            else
            {
                if (IsNaN(candidate))
                {
                    if (!hasBest)
                    {
                        best = candidate;
                        hasBest = true;
                    }

                    continue;
                }

                if (!hasBest || IsNaN(best) || comparer.Compare(candidate, best) > 0)
                {
                    best = candidate;
                    hasBest = true;
                }
            }
        }

        if (!any)
        {
            if (default(T) is null)
                return default!;
            throw new InvalidOperationException("Sequence contains no elements.");
        }

        return best;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool IsNaN<T>(T value)
        => (value is float f && float.IsNaN(f)) || (value is double d && double.IsNaN(d));

    private interface ILongValueConverter<in T>
    {
        long ToInt64(T value);
    }

    private readonly struct IntToLongConverter : ILongValueConverter<int>
    {
        public long ToInt64(int value) => value;
    }

    private readonly struct LongIdentityConverter : ILongValueConverter<long>
    {
        public long ToInt64(long value) => value;
    }

    private interface IDoubleValueConverter<in T>
    {
        double ToDouble(T value);
    }

    private readonly struct FloatToDoubleConverter : IDoubleValueConverter<float>
    {
        public double ToDouble(float value) => value;
    }

    private readonly struct DoubleIdentityConverter : IDoubleValueConverter<double>
    {
        public double ToDouble(double value) => value;
    }

    private static (long Sum, long Count) AccumulateLongSumAndCount<T, TSource, TEnumerator, TConverter>(
        TSource source,
        ParallelQueryOptions options)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TConverter : struct, ILongValueConverter<T>
    {
        options.CancellationToken.ThrowIfCancellationRequested();
        if (source.Info.IsKnownEmpty || source.Info.ExactCount == 0)
            return (0, 0);

        if (source.CanSlice)
        {
            int total = source.SliceCount;
            if (total == 0)
                return (0, 0);

            if (!ParallelExecutionEngine.ShouldRunParallel(total, options))
            {
                var single = new (long, long)[1];
                ParallelExecutionEngine.Run(1, options.CancellationToken,
                    new LongSumCountSequentialAction<T, TSource, TEnumerator, TConverter>(source, single, options.CancellationToken));
                return single[0];
            }

            int workers = ParallelExecutionEngine.GetWorkerCount(total, options);
            (long Sum, long Count)[] partials = new (long, long)[workers];
            int chunkSize = Math.Max(64, total / (workers * 8));
            ParallelExecutionEngine.Run(workers, options.CancellationToken,
                new LongSumCountSliceAction<T, TSource, TEnumerator, TConverter>(
                    source, partials, total, chunkSize, options.CancellationToken));

            return CombineLongPairs(partials);
        }

        if (!ParallelExecutionEngine.ShouldRunParallel(-1, options))
        {
            var single = new (long, long)[1];
            ParallelExecutionEngine.Run(1, options.CancellationToken,
                new LongSumCountSequentialAction<T, TSource, TEnumerator, TConverter>(source, single, options.CancellationToken));
            return single[0];
        }

        int pWorkers = ParallelExecutionEngine.GetWorkerCount(-1, options);
        (long Sum, long Count)[] pPartials = new (long, long)[pWorkers];
        object? session = source.CreatePartitionSession(pWorkers, ordered: false);
        try
        {
            ParallelExecutionEngine.Run(pWorkers, options.CancellationToken,
                new LongSumCountPartitionAction<T, TSource, TEnumerator, TConverter>(
                    source, session, pPartials, options.CancellationToken));

            return CombineLongPairs(pPartials);
        }
        finally
        {
            if (session is IDisposable d)
                d.Dispose();
        }
    }

    private static (long Sum, long Count) CombineLongPairs((long Sum, long Count)[] partials)
    {
        try
        {
            long sum = 0;
            long count = 0;
            for (int i = 0; i < partials.Length; i++)
            {
                checked
                {
                    sum += partials[i].Sum;
                    count += partials[i].Count;
                }
            }

            return (sum, count);
        }
        catch (OverflowException ex)
        {
            throw new AggregateException(ex);
        }
    }

    private static (double Sum, long Count) AccumulateDoubleSumAndCount<T, TSource, TEnumerator, TConverter>(
        TSource source,
        ParallelQueryOptions options)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TConverter : struct, IDoubleValueConverter<T>
    {
        options.CancellationToken.ThrowIfCancellationRequested();
        if (source.Info.IsKnownEmpty || source.Info.ExactCount == 0)
            return (0d, 0);

        if (source.CanSlice)
        {
            int total = source.SliceCount;
            if (total == 0)
                return (0d, 0);

            if (!ParallelExecutionEngine.ShouldRunParallel(total, options))
            {
                var single = new (double, long)[1];
                ParallelExecutionEngine.Run(1, options.CancellationToken,
                    new DoubleSumCountSequentialAction<T, TSource, TEnumerator, TConverter>(source, single, options.CancellationToken));
                return single[0];
            }

            int workers = ParallelExecutionEngine.GetWorkerCount(total, options);
            (double Sum, long Count)[] partials = new (double, long)[workers];
            int chunkSize = Math.Max(64, total / (workers * 8));
            ParallelExecutionEngine.Run(workers, options.CancellationToken,
                new DoubleSumCountSliceAction<T, TSource, TEnumerator, TConverter>(
                    source, partials, total, chunkSize, options.CancellationToken));

            double sum = 0d;
            long count = 0;
            for (int i = 0; i < partials.Length; i++)
            {
                sum += partials[i].Sum;
                count += partials[i].Count;
            }

            return (sum, count);
        }

        if (!ParallelExecutionEngine.ShouldRunParallel(-1, options))
        {
            var single = new (double, long)[1];
            ParallelExecutionEngine.Run(1, options.CancellationToken,
                new DoubleSumCountSequentialAction<T, TSource, TEnumerator, TConverter>(source, single, options.CancellationToken));
            return single[0];
        }

        int pWorkers = ParallelExecutionEngine.GetWorkerCount(-1, options);
        (double Sum, long Count)[] pPartials = new (double, long)[pWorkers];
        object? session = source.CreatePartitionSession(pWorkers, ordered: false);
        try
        {
            ParallelExecutionEngine.Run(pWorkers, options.CancellationToken,
                new DoubleSumCountPartitionAction<T, TSource, TEnumerator, TConverter>(
                    source, session, pPartials, options.CancellationToken));

            double sum = 0d;
            long count = 0;
            for (int i = 0; i < pPartials.Length; i++)
            {
                sum += pPartials[i].Sum;
                count += pPartials[i].Count;
            }

            return (sum, count);
        }
        finally
        {
            if (session is IDisposable d)
                d.Dispose();
        }
    }

    private static (decimal Sum, long Count) AccumulateDecimalSumAndCount<TSource, TEnumerator>(
        TSource source,
        ParallelQueryOptions options)
        where TSource : struct, IVeloParallelSource<decimal, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<decimal>
    {
        options.CancellationToken.ThrowIfCancellationRequested();
        if (source.Info.IsKnownEmpty || source.Info.ExactCount == 0)
            return (0m, 0);

        if (source.CanSlice)
        {
            int total = source.SliceCount;
            if (total == 0)
                return (0m, 0);

            if (!ParallelExecutionEngine.ShouldRunParallel(total, options))
            {
                var single = new (decimal, long)[1];
                ParallelExecutionEngine.Run(1, options.CancellationToken,
                    new DecimalSumCountSequentialAction<TSource, TEnumerator>(source, single, options.CancellationToken));
                return single[0];
            }

            int workers = ParallelExecutionEngine.GetWorkerCount(total, options);
            (decimal Sum, long Count)[] partials = new (decimal, long)[workers];
            int chunkSize = Math.Max(64, total / (workers * 8));
            ParallelExecutionEngine.Run(workers, options.CancellationToken,
                new DecimalSumCountSliceAction<TSource, TEnumerator>(source, partials, total, chunkSize, options.CancellationToken));

            return CombineDecimalPairs(partials);
        }

        if (!ParallelExecutionEngine.ShouldRunParallel(-1, options))
        {
            var single = new (decimal, long)[1];
            ParallelExecutionEngine.Run(1, options.CancellationToken,
                new DecimalSumCountSequentialAction<TSource, TEnumerator>(source, single, options.CancellationToken));
            return single[0];
        }

        int pWorkers = ParallelExecutionEngine.GetWorkerCount(-1, options);
        (decimal Sum, long Count)[] pPartials = new (decimal, long)[pWorkers];
        object? session = source.CreatePartitionSession(pWorkers, ordered: false);
        try
        {
            ParallelExecutionEngine.Run(pWorkers, options.CancellationToken,
                new DecimalSumCountPartitionAction<TSource, TEnumerator>(source, session, pPartials, options.CancellationToken));

            return CombineDecimalPairs(pPartials);
        }
        finally
        {
            if (session is IDisposable d)
                d.Dispose();
        }
    }

    private static (decimal Sum, long Count) CombineDecimalPairs((decimal Sum, long Count)[] partials)
    {
        try
        {
            decimal sum = 0m;
            long count = 0;
            for (int i = 0; i < partials.Length; i++)
            {
                checked
                {
                    sum += partials[i].Sum;
                    count += partials[i].Count;
                }
            }

            return (sum, count);
        }
        catch (OverflowException ex)
        {
            throw new AggregateException(ex);
        }
    }

    private readonly struct SumSequentialAction<T, TSource, TEnumerator>(
        TSource source, T[] result, CancellationToken ct) : IParallelWorkerAction
        where T : INumber<T>
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        public void Execute(int workerId)
        {
            T sum = T.Zero;
            TEnumerator e = source.GetEnumerator();
            try
            {
                int i = 0;
                while (e.MoveNext())
                {
                    if ((i++ & 255) == 0)
                        ct.ThrowIfCancellationRequested();
                    checked
                    { sum += e.Current; }
                }
            }
            finally
            {
                e.Dispose();
            }

            result[0] = sum;
        }
    }

    private readonly struct SumSliceAction<T, TSource, TEnumerator>(
        TSource source, T[] sums, int total, int chunkSize, CancellationToken ct) : IParallelWorkerAction
        where T : INumber<T>
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        private readonly int[] _nextOffset = new int[1];

        public void Execute(int workerId)
        {
            T localSum = T.Zero;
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
                        checked
                        { localSum += e.Current; }
                    }
                }
                finally
                {
                    e.Dispose();
                }
            }

            sums[workerId] = localSum;
        }
    }

    private readonly struct SumPartitionAction<T, TSource, TEnumerator>(
        TSource source, object? session, T[] sums, CancellationToken ct) : IParallelWorkerAction
        where T : INumber<T>
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        public void Execute(int workerId)
        {
            T localSum = T.Zero;
            TEnumerator e = source.GetPartitionEnumerator(workerId, session);
            try
            {
                int i = 0;
                while (e.MoveNext())
                {
                    if ((i++ & 255) == 0)
                        ct.ThrowIfCancellationRequested();
                    checked
                    { localSum += e.Current; }
                }
            }
            finally
            {
                e.Dispose();
            }

            sums[workerId] = localSum;
        }
    }

    private readonly struct SumFloatSequentialAction<T, TSource, TEnumerator>(
        TSource source, double[] result, CancellationToken ct) : IParallelWorkerAction
        where T : INumber<T>
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        public void Execute(int workerId)
        {
            double sum = 0d;
            TEnumerator e = source.GetEnumerator();
            try
            {
                int i = 0;
                while (e.MoveNext())
                {
                    if ((i++ & 255) == 0)
                        ct.ThrowIfCancellationRequested();
                    sum += double.CreateChecked(e.Current);
                }
            }
            finally
            {
                e.Dispose();
            }

            result[0] = sum;
        }
    }

    private readonly struct SumFloatSliceAction<T, TSource, TEnumerator>(
        TSource source, double[] sums, int total, int chunkSize, CancellationToken ct) : IParallelWorkerAction
        where T : INumber<T>
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        private readonly int[] _nextOffset = new int[1];

        public void Execute(int workerId)
        {
            double localSum = 0d;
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
                        localSum += double.CreateChecked(e.Current);
                    }
                }
                finally
                {
                    e.Dispose();
                }
            }

            sums[workerId] = localSum;
        }
    }

    private readonly struct SumFloatPartitionAction<T, TSource, TEnumerator>(
        TSource source, object? session, double[] sums, CancellationToken ct) : IParallelWorkerAction
        where T : INumber<T>
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        public void Execute(int workerId)
        {
            double localSum = 0d;
            TEnumerator e = source.GetPartitionEnumerator(workerId, session);
            try
            {
                int i = 0;
                while (e.MoveNext())
                {
                    if ((i++ & 255) == 0)
                        ct.ThrowIfCancellationRequested();
                    localSum += double.CreateChecked(e.Current);
                }
            }
            finally
            {
                e.Dispose();
            }

            sums[workerId] = localSum;
        }
    }

    private readonly struct SortedMinSequentialAction<T, TSource, TEnumerator>(
        TSource source, T[] box, bool[] hasAny, bool[] hasValue, CancellationToken ct) : IParallelWorkerAction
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
                    hasAny[0] = true;
                    T current = e.Current;
                    if (current is not null)
                    {
                        box[0] = current;
                        hasValue[0] = true;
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

    private readonly struct MinMaxSequentialAction<T, TSource, TEnumerator>(
        TSource source, bool maximum, T[] extrema, bool[] hasAny, bool[] hasValue, CancellationToken ct) : IParallelWorkerAction
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        public void Execute(int workerId)
        {
            TEnumerator e = source.GetEnumerator();
            try
            {
                AccumulateMinMax(ref e, maximum, out extrema[0], out hasAny[0], out hasValue[0], ct);
            }
            finally
            {
                e.Dispose();
            }
        }
    }

    private readonly struct MinMaxSliceAction<T, TSource, TEnumerator>(
        TSource source, bool maximum, T[] extrema, bool[] hasAny, bool[] hasValue,
        int total, int chunkSize, CancellationToken ct) : IParallelWorkerAction
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        private readonly int[] _nextOffset = new int[1];

        public void Execute(int workerId)
        {
            bool any = false;
            bool hasBest = false;
            T best = default!;
            Comparer<T> comparer = Comparer<T>.Default;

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
                    UpdateMinMax(ref e, maximum, comparer, ref best, ref any, ref hasBest, ct);
                }
                finally
                {
                    e.Dispose();
                }
            }

            extrema[workerId] = best;
            hasAny[workerId] = any;
            hasValue[workerId] = hasBest;
        }
    }

    private readonly struct MinMaxPartitionAction<T, TSource, TEnumerator>(
        TSource source, object? session, bool maximum, T[] extrema, bool[] hasAny, bool[] hasValue, CancellationToken ct) : IParallelWorkerAction
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        public void Execute(int workerId)
        {
            TEnumerator e = source.GetPartitionEnumerator(workerId, session);
            try
            {
                AccumulateMinMax(ref e, maximum, out extrema[workerId], out hasAny[workerId], out hasValue[workerId], ct);
            }
            finally
            {
                e.Dispose();
            }
        }
    }

    private static void AccumulateMinMax<T, TEnumerator>(
        ref TEnumerator e,
        bool maximum,
        out T best,
        out bool any,
        out bool hasBest,
        CancellationToken ct)
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        best = default!;
        any = false;
        hasBest = false;
        UpdateMinMax(ref e, maximum, Comparer<T>.Default, ref best, ref any, ref hasBest, ct);
    }

    private static void UpdateMinMax<T, TEnumerator>(
        ref TEnumerator e,
        bool maximum,
        Comparer<T> comparer,
        ref T best,
        ref bool any,
        ref bool hasBest,
        CancellationToken ct)
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        int i = 0;
        while (e.MoveNext())
        {
            if ((i++ & 255) == 0)
                ct.ThrowIfCancellationRequested();

            T current = e.Current;
            any = true;
            if (current is null)
                continue;

            if (!maximum)
            {
                if (IsNaN(current))
                {
                    best = current;
                    hasBest = true;
                    return;
                }

                if (!hasBest || comparer.Compare(current, best) < 0)
                {
                    best = current;
                    hasBest = true;
                }
            }
            else
            {
                if (IsNaN(current))
                {
                    if (!hasBest)
                    {
                        best = current;
                        hasBest = true;
                    }

                    continue;
                }

                if (!hasBest || IsNaN(best) || comparer.Compare(current, best) > 0)
                {
                    best = current;
                    hasBest = true;
                }
            }
        }
    }

    private readonly struct LongSumCountSequentialAction<T, TSource, TEnumerator, TConverter>(
        TSource source, (long Sum, long Count)[] result, CancellationToken ct) : IParallelWorkerAction
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TConverter : struct, ILongValueConverter<T>
    {
        public void Execute(int workerId)
        {
            TConverter conv = default;
            long sum = 0;
            long count = 0;
            TEnumerator e = source.GetEnumerator();
            try
            {
                int i = 0;
                while (e.MoveNext())
                {
                    if ((i++ & 255) == 0)
                        ct.ThrowIfCancellationRequested();
                    checked
                    {
                        sum += conv.ToInt64(e.Current);
                        count++;
                    }
                }
            }
            finally
            {
                e.Dispose();
            }

            result[0] = (sum, count);
        }
    }

    private readonly struct LongSumCountSliceAction<T, TSource, TEnumerator, TConverter>(
        TSource source, (long Sum, long Count)[] partials, int total, int chunkSize, CancellationToken ct) : IParallelWorkerAction
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TConverter : struct, ILongValueConverter<T>
    {
        private readonly int[] _nextOffset = new int[1];

        public void Execute(int workerId)
        {
            TConverter conv = default;
            long sum = 0;
            long count = 0;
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
                        checked
                        {
                            sum += conv.ToInt64(e.Current);
                            count++;
                        }
                    }
                }
                finally
                {
                    e.Dispose();
                }
            }

            partials[workerId] = (sum, count);
        }
    }

    private readonly struct LongSumCountPartitionAction<T, TSource, TEnumerator, TConverter>(
        TSource source, object? session, (long Sum, long Count)[] partials, CancellationToken ct) : IParallelWorkerAction
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TConverter : struct, ILongValueConverter<T>
    {
        public void Execute(int workerId)
        {
            TConverter conv = default;
            long sum = 0;
            long count = 0;
            TEnumerator e = source.GetPartitionEnumerator(workerId, session);
            try
            {
                int i = 0;
                while (e.MoveNext())
                {
                    if ((i++ & 255) == 0)
                        ct.ThrowIfCancellationRequested();
                    checked
                    {
                        sum += conv.ToInt64(e.Current);
                        count++;
                    }
                }
            }
            finally
            {
                e.Dispose();
            }

            partials[workerId] = (sum, count);
        }
    }

    private readonly struct DoubleSumCountSequentialAction<T, TSource, TEnumerator, TConverter>(
        TSource source, (double Sum, long Count)[] result, CancellationToken ct) : IParallelWorkerAction
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TConverter : struct, IDoubleValueConverter<T>
    {
        public void Execute(int workerId)
        {
            TConverter conv = default;
            double sum = 0d;
            long count = 0;
            TEnumerator e = source.GetEnumerator();
            try
            {
                int i = 0;
                while (e.MoveNext())
                {
                    if ((i++ & 255) == 0)
                        ct.ThrowIfCancellationRequested();
                    sum += conv.ToDouble(e.Current);
                    count++;
                }
            }
            finally
            {
                e.Dispose();
            }

            result[0] = (sum, count);
        }
    }

    private readonly struct DoubleSumCountSliceAction<T, TSource, TEnumerator, TConverter>(
        TSource source, (double Sum, long Count)[] partials, int total, int chunkSize, CancellationToken ct) : IParallelWorkerAction
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TConverter : struct, IDoubleValueConverter<T>
    {
        private readonly int[] _nextOffset = new int[1];

        public void Execute(int workerId)
        {
            TConverter conv = default;
            double sum = 0d;
            long count = 0;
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
                        sum += conv.ToDouble(e.Current);
                        count++;
                    }
                }
                finally
                {
                    e.Dispose();
                }
            }

            partials[workerId] = (sum, count);
        }
    }

    private readonly struct DoubleSumCountPartitionAction<T, TSource, TEnumerator, TConverter>(
        TSource source, object? session, (double Sum, long Count)[] partials, CancellationToken ct) : IParallelWorkerAction
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TConverter : struct, IDoubleValueConverter<T>
    {
        public void Execute(int workerId)
        {
            TConverter conv = default;
            double sum = 0d;
            long count = 0;
            TEnumerator e = source.GetPartitionEnumerator(workerId, session);
            try
            {
                int i = 0;
                while (e.MoveNext())
                {
                    if ((i++ & 255) == 0)
                        ct.ThrowIfCancellationRequested();
                    sum += conv.ToDouble(e.Current);
                    count++;
                }
            }
            finally
            {
                e.Dispose();
            }

            partials[workerId] = (sum, count);
        }
    }

    private readonly struct DecimalSumCountSequentialAction<TSource, TEnumerator>(
        TSource source, (decimal Sum, long Count)[] result, CancellationToken ct) : IParallelWorkerAction
        where TSource : struct, IVeloParallelSource<decimal, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<decimal>
    {
        public void Execute(int workerId)
        {
            decimal sum = 0m;
            long count = 0;
            TEnumerator e = source.GetEnumerator();
            try
            {
                int i = 0;
                while (e.MoveNext())
                {
                    if ((i++ & 255) == 0)
                        ct.ThrowIfCancellationRequested();
                    checked
                    {
                        sum += e.Current;
                        count++;
                    }
                }
            }
            finally
            {
                e.Dispose();
            }

            result[0] = (sum, count);
        }
    }

    private readonly struct DecimalSumCountSliceAction<TSource, TEnumerator>(
        TSource source, (decimal Sum, long Count)[] partials, int total, int chunkSize, CancellationToken ct) : IParallelWorkerAction
        where TSource : struct, IVeloParallelSource<decimal, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<decimal>
    {
        private readonly int[] _nextOffset = new int[1];

        public void Execute(int workerId)
        {
            decimal sum = 0m;
            long count = 0;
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
                        checked
                        {
                            sum += e.Current;
                            count++;
                        }
                    }
                }
                finally
                {
                    e.Dispose();
                }
            }

            partials[workerId] = (sum, count);
        }
    }

    private readonly struct DecimalSumCountPartitionAction<TSource, TEnumerator>(
        TSource source, object? session, (decimal Sum, long Count)[] partials, CancellationToken ct) : IParallelWorkerAction
        where TSource : struct, IVeloParallelSource<decimal, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<decimal>
    {
        public void Execute(int workerId)
        {
            decimal sum = 0m;
            long count = 0;
            TEnumerator e = source.GetPartitionEnumerator(workerId, session);
            try
            {
                int i = 0;
                while (e.MoveNext())
                {
                    if ((i++ & 255) == 0)
                        ct.ThrowIfCancellationRequested();
                    checked
                    {
                        sum += e.Current;
                        count++;
                    }
                }
            }
            finally
            {
                e.Dispose();
            }

            partials[workerId] = (sum, count);
        }
    }
}
