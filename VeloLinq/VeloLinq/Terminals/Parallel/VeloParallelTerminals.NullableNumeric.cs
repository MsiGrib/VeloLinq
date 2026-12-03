using System.Runtime.CompilerServices;
using VeloLinq.Interfaces;
using VeloLinq.Structures.Parallel.Abstractions;

namespace VeloLinq;

internal static partial class VeloParallelTerminals
{
    private interface INullableNumericOps<TValue, TAcc>
        where TValue : struct
        where TAcc : struct
    {
        static abstract TAcc Zero { get; }
        static abstract TAcc Add(TAcc acc, TValue value);
        static abstract TAcc Combine(TAcc left, TAcc right);
    }

    private readonly struct Int32NullableSumOps : INullableNumericOps<int, int>
    {
        public static int Zero => 0;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int Add(int acc, int value) => checked(acc + value);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int Combine(int left, int right) => checked(left + right);
    }

    private readonly struct Int32NullableAvgOps : INullableNumericOps<int, long>
    {
        public static long Zero => 0L;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static long Add(long acc, int value) => checked(acc + value);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static long Combine(long left, long right) => checked(left + right);
    }

    private readonly struct Int64NullableOps : INullableNumericOps<long, long>
    {
        public static long Zero => 0L;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static long Add(long acc, long value) => checked(acc + value);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static long Combine(long left, long right) => checked(left + right);
    }

    private readonly struct SingleNullableOps : INullableNumericOps<float, double>
    {
        public static double Zero => 0d;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double Add(double acc, float value) => acc + value;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double Combine(double left, double right) => left + right;
    }

    private readonly struct DoubleNullableOps : INullableNumericOps<double, double>
    {
        public static double Zero => 0d;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double Add(double acc, double value) => acc + value;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double Combine(double left, double right) => left + right;
    }

    private readonly struct DecimalNullableOps : INullableNumericOps<decimal, decimal>
    {
        public static decimal Zero => 0m;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static decimal Add(decimal acc, decimal value) => checked(acc + value);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static decimal Combine(decimal left, decimal right) => checked(left + right);
    }

    internal static int? SumNullableInt32<TSource, TEnumerator>(TSource source, ParallelQueryOptions options)
        where TSource : struct, IVeloParallelSource<int?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<int?>
        => AccumulateNullable<int, int, TSource, TEnumerator, Int32NullableSumOps>(source, options).Sum;

    internal static long? SumNullableInt64<TSource, TEnumerator>(TSource source, ParallelQueryOptions options)
        where TSource : struct, IVeloParallelSource<long?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<long?>
        => AccumulateNullable<long, long, TSource, TEnumerator, Int64NullableOps>(source, options).Sum;

    internal static float? SumNullableSingle<TSource, TEnumerator>(TSource source, ParallelQueryOptions options)
        where TSource : struct, IVeloParallelSource<float?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<float?>
        => (float)AccumulateNullable<float, double, TSource, TEnumerator, SingleNullableOps>(source, options).Sum;

    internal static double? SumNullableDouble<TSource, TEnumerator>(TSource source, ParallelQueryOptions options)
        where TSource : struct, IVeloParallelSource<double?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<double?>
        => AccumulateNullable<double, double, TSource, TEnumerator, DoubleNullableOps>(source, options).Sum;

    internal static decimal? SumNullableDecimal<TSource, TEnumerator>(TSource source, ParallelQueryOptions options)
        where TSource : struct, IVeloParallelSource<decimal?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<decimal?>
        => AccumulateNullable<decimal, decimal, TSource, TEnumerator, DecimalNullableOps>(source, options).Sum;

    internal static double? AverageNullableInt32<TSource, TEnumerator>(TSource source, ParallelQueryOptions options)
        where TSource : struct, IVeloParallelSource<int?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<int?>
    {
        (long sum, long count) = AccumulateNullable<int, long, TSource, TEnumerator, Int32NullableAvgOps>(source, options);
        return count == 0 ? null : (double)sum / count;
    }

    internal static double? AverageNullableInt64<TSource, TEnumerator>(TSource source, ParallelQueryOptions options)
        where TSource : struct, IVeloParallelSource<long?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<long?>
    {
        (long sum, long count) = AccumulateNullable<long, long, TSource, TEnumerator, Int64NullableOps>(source, options);
        return count == 0 ? null : (double)sum / count;
    }

    internal static float? AverageNullableSingle<TSource, TEnumerator>(TSource source, ParallelQueryOptions options)
        where TSource : struct, IVeloParallelSource<float?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<float?>
    {
        (double sum, long count) = AccumulateNullable<float, double, TSource, TEnumerator, SingleNullableOps>(source, options);
        return count == 0 ? null : (float)(sum / count);
    }

    internal static double? AverageNullableDouble<TSource, TEnumerator>(TSource source, ParallelQueryOptions options)
        where TSource : struct, IVeloParallelSource<double?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<double?>
    {
        (double sum, long count) = AccumulateNullable<double, double, TSource, TEnumerator, DoubleNullableOps>(source, options);
        return count == 0 ? null : sum / count;
    }

    internal static decimal? AverageNullableDecimal<TSource, TEnumerator>(TSource source, ParallelQueryOptions options)
        where TSource : struct, IVeloParallelSource<decimal?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<decimal?>
    {
        (decimal sum, long count) = AccumulateNullable<decimal, decimal, TSource, TEnumerator, DecimalNullableOps>(source, options);
        return count == 0 ? null : sum / count;
    }

    private static (TAcc Sum, long Count) AccumulateNullable<TNullable, TAcc, TSource, TEnumerator, TOps>(
        TSource source,
        ParallelQueryOptions options)
        where TNullable : struct
        where TAcc : struct
        where TSource : struct, IVeloParallelSource<TNullable?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<TNullable?>
        where TOps : struct, INullableNumericOps<TNullable, TAcc>
    {
        options.CancellationToken.ThrowIfCancellationRequested();

        if (source.Info.IsKnownEmpty || source.Info.ExactCount == 0)
            return (TOps.Zero, 0L);

        if (source.CanSlice)
        {
            int total = source.SliceCount;
            if (total == 0)
                return (TOps.Zero, 0L);

            if (!ParallelExecutionEngine.ShouldRunParallel(total, options))
            {
                var single = new (TAcc, long)[1];
                ParallelExecutionEngine.Run(1, options.CancellationToken,
                    new NullableSequentialAction<TNullable, TAcc, TSource, TEnumerator, TOps>(
                        source, single, options.CancellationToken));
                return single[0];
            }

            int workers = ParallelExecutionEngine.GetWorkerCount(total, options);
            (TAcc Sum, long Count)[] partials = new (TAcc, long)[workers];
            int chunkSize = Math.Max(64, total / (workers * 8));
            ParallelExecutionEngine.Run(workers, options.CancellationToken,
                new NullableSliceAction<TNullable, TAcc, TSource, TEnumerator, TOps>(
                    source, partials, total, chunkSize, options.CancellationToken));

            return CombineNullablePairs<TNullable, TAcc, TOps>(partials);
        }

        if (!ParallelExecutionEngine.ShouldRunParallel(-1, options))
        {
            var single = new (TAcc, long)[1];
            ParallelExecutionEngine.Run(1, options.CancellationToken,
                new NullableSequentialAction<TNullable, TAcc, TSource, TEnumerator, TOps>(
                    source, single, options.CancellationToken));
            return single[0];
        }

        int pWorkers = ParallelExecutionEngine.GetWorkerCount(-1, options);
        (TAcc Sum, long Count)[] pPartials = new (TAcc, long)[pWorkers];
        object? session = source.CreatePartitionSession(pWorkers, ordered: false);
        try
        {
            ParallelExecutionEngine.Run(pWorkers, options.CancellationToken,
                new NullablePartitionAction<TNullable, TAcc, TSource, TEnumerator, TOps>(
                    source, session, pPartials, options.CancellationToken));

            return CombineNullablePairs<TNullable, TAcc, TOps>(pPartials);
        }
        finally
        {
            if (session is IDisposable d)
                d.Dispose();
        }
    }

    private static (TAcc Sum, long Count) CombineNullablePairs<TNullable, TAcc, TOps>((TAcc Sum, long Count)[] partials)
        where TNullable : struct
        where TAcc : struct
        where TOps : struct, INullableNumericOps<TNullable, TAcc>
    {
        try
        {
            TAcc sum = TOps.Zero;
            long count = 0;
            for (int i = 0; i < partials.Length; i++)
            {
                sum = TOps.Combine(sum, partials[i].Sum);
                checked
                { count += partials[i].Count; }
            }

            return (sum, count);
        }
        catch (OverflowException ex)
        {
            throw new AggregateException(ex);
        }
    }

    private readonly struct NullableSequentialAction<TNullable, TAcc, TSource, TEnumerator, TOps>(
        TSource source, (TAcc Sum, long Count)[] result, CancellationToken ct) : IParallelWorkerAction
        where TNullable : struct
        where TAcc : struct
        where TSource : struct, IVeloParallelSource<TNullable?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<TNullable?>
        where TOps : struct, INullableNumericOps<TNullable, TAcc>
    {
        public void Execute(int workerId)
        {
            TAcc sum = TOps.Zero;
            long count = 0;
            TEnumerator e = source.GetEnumerator();
            try
            {
                int i = 0;
                while (e.MoveNext())
                {
                    if ((i++ & 255) == 0)
                        ct.ThrowIfCancellationRequested();
                    TNullable? current = e.Current;
                    if (current.HasValue)
                    {
                        sum = TOps.Add(sum, current.Value);
                        checked
                        { count++; }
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

    private readonly struct NullableSliceAction<TNullable, TAcc, TSource, TEnumerator, TOps>(
        TSource source, (TAcc Sum, long Count)[] partials, int total, int chunkSize, CancellationToken ct) : IParallelWorkerAction
        where TNullable : struct
        where TAcc : struct
        where TSource : struct, IVeloParallelSource<TNullable?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<TNullable?>
        where TOps : struct, INullableNumericOps<TNullable, TAcc>
    {
        private readonly int[] _nextOffset = new int[1];

        public void Execute(int workerId)
        {
            TAcc sum = TOps.Zero;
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
                        TNullable? current = e.Current;
                        if (current.HasValue)
                        {
                            sum = TOps.Add(sum, current.Value);
                            checked
                            { count++; }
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

    private readonly struct NullablePartitionAction<TNullable, TAcc, TSource, TEnumerator, TOps>(
        TSource source, object? session, (TAcc Sum, long Count)[] partials, CancellationToken ct) : IParallelWorkerAction
        where TNullable : struct
        where TAcc : struct
        where TSource : struct, IVeloParallelSource<TNullable?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<TNullable?>
        where TOps : struct, INullableNumericOps<TNullable, TAcc>
    {
        public void Execute(int workerId)
        {
            TAcc sum = TOps.Zero;
            long count = 0;
            TEnumerator e = source.GetPartitionEnumerator(workerId, session);
            try
            {
                int i = 0;
                while (e.MoveNext())
                {
                    if ((i++ & 255) == 0)
                        ct.ThrowIfCancellationRequested();
                    TNullable? current = e.Current;
                    if (current.HasValue)
                    {
                        sum = TOps.Add(sum, current.Value);
                        checked
                        { count++; }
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
