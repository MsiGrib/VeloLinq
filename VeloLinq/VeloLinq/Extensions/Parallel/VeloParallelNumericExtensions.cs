using System.Numerics;
using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Parallel.Abstractions;

namespace VeloLinq.Extensions;

public static partial class VeloParallelExtensions
{
    // --- Sum (exact 20 PLINQ overloads + generic INumber<T> + struct selector) ---

    public static int Sum<TSource, TEnumerator>(this VeloParallelSequence<int, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<int, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<int>
        => VeloParallelTerminals.Sum<int, TSource, TEnumerator>(source.Source, source.Options);

    public static long Sum<TSource, TEnumerator>(this VeloParallelSequence<long, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<long, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<long>
        => VeloParallelTerminals.Sum<long, TSource, TEnumerator>(source.Source, source.Options);

    public static float Sum<TSource, TEnumerator>(this VeloParallelSequence<float, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<float, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<float>
        => VeloParallelTerminals.Sum<float, TSource, TEnumerator>(source.Source, source.Options);

    public static double Sum<TSource, TEnumerator>(this VeloParallelSequence<double, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<double, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<double>
        => VeloParallelTerminals.Sum<double, TSource, TEnumerator>(source.Source, source.Options);

    public static decimal Sum<TSource, TEnumerator>(this VeloParallelSequence<decimal, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<decimal, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<decimal>
        => VeloParallelTerminals.Sum<decimal, TSource, TEnumerator>(source.Source, source.Options);

    public static T Sum<T, TSource, TEnumerator>(this VeloParallelSequence<T, TSource, TEnumerator> source)
        where T : INumber<T>
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => VeloParallelTerminals.Sum<T, TSource, TEnumerator>(source.Source, source.Options);

    public static int? Sum<TSource, TEnumerator>(this VeloParallelSequence<int?, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<int?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<int?>
        => VeloParallelTerminals.SumNullableInt32<TSource, TEnumerator>(source.Source, source.Options);

    public static long? Sum<TSource, TEnumerator>(this VeloParallelSequence<long?, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<long?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<long?>
        => VeloParallelTerminals.SumNullableInt64<TSource, TEnumerator>(source.Source, source.Options);

    public static float? Sum<TSource, TEnumerator>(this VeloParallelSequence<float?, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<float?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<float?>
        => VeloParallelTerminals.SumNullableSingle<TSource, TEnumerator>(source.Source, source.Options);

    public static double? Sum<TSource, TEnumerator>(this VeloParallelSequence<double?, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<double?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<double?>
        => VeloParallelTerminals.SumNullableDouble<TSource, TEnumerator>(source.Source, source.Options);

    public static decimal? Sum<TSource, TEnumerator>(this VeloParallelSequence<decimal?, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<decimal?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<decimal?>
        => VeloParallelTerminals.SumNullableDecimal<TSource, TEnumerator>(source.Source, source.Options);

    public static int Sum<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, int> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Sum();

    public static long Sum<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, long> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Sum();

    public static float Sum<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, float> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Sum();

    public static double Sum<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, double> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Sum();

    public static decimal Sum<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, decimal> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Sum();

    public static int? Sum<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, int?> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Sum();

    public static long? Sum<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, long?> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Sum();

    public static float? Sum<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, float?> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Sum();

    public static double? Sum<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, double?> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Sum();

    public static decimal? Sum<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, decimal?> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Sum();

    public static TResult Sum<T, TResult, TSource, TEnumerator, TSelector>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        VeloSelector<T, TResult, TSelector> selector)
        where TResult : INumber<TResult>
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TSelector : struct, ISelector<T, TResult>
        => source.Select(selector).Sum();

    public static TResult Sum<T, TResult, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        ISelector<T, TResult> selector)
        where TResult : INumber<TResult>
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Sum();

    // --- Average (exact 20 PLINQ overloads) ---

    public static double Average<TSource, TEnumerator>(this VeloParallelSequence<int, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<int, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<int>
        => VeloParallelTerminals.AverageInt<TSource, TEnumerator>(source.Source, source.Options);

    public static double Average<TSource, TEnumerator>(this VeloParallelSequence<long, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<long, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<long>
        => VeloParallelTerminals.AverageLong<TSource, TEnumerator>(source.Source, source.Options);

    public static float Average<TSource, TEnumerator>(this VeloParallelSequence<float, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<float, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<float>
        => VeloParallelTerminals.AverageFloat<TSource, TEnumerator>(source.Source, source.Options);

    public static double Average<TSource, TEnumerator>(this VeloParallelSequence<double, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<double, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<double>
        => VeloParallelTerminals.AverageDouble<TSource, TEnumerator>(source.Source, source.Options);

    public static decimal Average<TSource, TEnumerator>(this VeloParallelSequence<decimal, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<decimal, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<decimal>
        => VeloParallelTerminals.AverageDecimal<TSource, TEnumerator>(source.Source, source.Options);

    public static double? Average<TSource, TEnumerator>(this VeloParallelSequence<int?, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<int?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<int?>
        => VeloParallelTerminals.AverageNullableInt32<TSource, TEnumerator>(source.Source, source.Options);

    public static double? Average<TSource, TEnumerator>(this VeloParallelSequence<long?, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<long?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<long?>
        => VeloParallelTerminals.AverageNullableInt64<TSource, TEnumerator>(source.Source, source.Options);

    public static float? Average<TSource, TEnumerator>(this VeloParallelSequence<float?, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<float?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<float?>
        => VeloParallelTerminals.AverageNullableSingle<TSource, TEnumerator>(source.Source, source.Options);

    public static double? Average<TSource, TEnumerator>(this VeloParallelSequence<double?, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<double?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<double?>
        => VeloParallelTerminals.AverageNullableDouble<TSource, TEnumerator>(source.Source, source.Options);

    public static decimal? Average<TSource, TEnumerator>(this VeloParallelSequence<decimal?, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<decimal?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<decimal?>
        => VeloParallelTerminals.AverageNullableDecimal<TSource, TEnumerator>(source.Source, source.Options);

    public static double Average<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, int> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Average();

    public static double Average<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, long> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Average();

    public static float Average<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, float> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Average();

    public static double Average<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, double> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Average();

    public static decimal Average<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, decimal> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Average();

    public static double? Average<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, int?> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Average();

    public static double? Average<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, long?> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Average();

    public static float? Average<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, float?> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Average();

    public static double? Average<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, double?> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Average();

    public static decimal? Average<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, decimal?> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Average();

    // --- Min (exact 22 PLINQ overloads + struct selector) ---

    public static int Min<TSource, TEnumerator>(this VeloParallelSequence<int, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<int, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<int>
        => VeloParallelTerminals.Min<int, TSource, TEnumerator>(source.Source, source.Options);

    public static long Min<TSource, TEnumerator>(this VeloParallelSequence<long, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<long, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<long>
        => VeloParallelTerminals.Min<long, TSource, TEnumerator>(source.Source, source.Options);

    public static float Min<TSource, TEnumerator>(this VeloParallelSequence<float, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<float, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<float>
        => VeloParallelTerminals.Min<float, TSource, TEnumerator>(source.Source, source.Options);

    public static double Min<TSource, TEnumerator>(this VeloParallelSequence<double, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<double, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<double>
        => VeloParallelTerminals.Min<double, TSource, TEnumerator>(source.Source, source.Options);

    public static decimal Min<TSource, TEnumerator>(this VeloParallelSequence<decimal, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<decimal, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<decimal>
        => VeloParallelTerminals.Min<decimal, TSource, TEnumerator>(source.Source, source.Options);

    public static int? Min<TSource, TEnumerator>(this VeloParallelSequence<int?, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<int?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<int?>
        => VeloParallelTerminals.Min<int?, TSource, TEnumerator>(source.Source, source.Options);

    public static long? Min<TSource, TEnumerator>(this VeloParallelSequence<long?, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<long?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<long?>
        => VeloParallelTerminals.Min<long?, TSource, TEnumerator>(source.Source, source.Options);

    public static float? Min<TSource, TEnumerator>(this VeloParallelSequence<float?, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<float?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<float?>
        => VeloParallelTerminals.Min<float?, TSource, TEnumerator>(source.Source, source.Options);

    public static double? Min<TSource, TEnumerator>(this VeloParallelSequence<double?, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<double?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<double?>
        => VeloParallelTerminals.Min<double?, TSource, TEnumerator>(source.Source, source.Options);

    public static decimal? Min<TSource, TEnumerator>(this VeloParallelSequence<decimal?, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<decimal?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<decimal?>
        => VeloParallelTerminals.Min<decimal?, TSource, TEnumerator>(source.Source, source.Options);

    public static T Min<T, TSource, TEnumerator>(this VeloParallelSequence<T, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => VeloParallelTerminals.Min<T, TSource, TEnumerator>(source.Source, source.Options);

    public static int Min<T, TSource, TEnumerator>(this VeloParallelSequence<T, TSource, TEnumerator> source, Func<T, int> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Min();

    public static long Min<T, TSource, TEnumerator>(this VeloParallelSequence<T, TSource, TEnumerator> source, Func<T, long> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Min();

    public static float Min<T, TSource, TEnumerator>(this VeloParallelSequence<T, TSource, TEnumerator> source, Func<T, float> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Min();

    public static double Min<T, TSource, TEnumerator>(this VeloParallelSequence<T, TSource, TEnumerator> source, Func<T, double> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Min();

    public static decimal Min<T, TSource, TEnumerator>(this VeloParallelSequence<T, TSource, TEnumerator> source, Func<T, decimal> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Min();

    public static int? Min<T, TSource, TEnumerator>(this VeloParallelSequence<T, TSource, TEnumerator> source, Func<T, int?> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Min();

    public static long? Min<T, TSource, TEnumerator>(this VeloParallelSequence<T, TSource, TEnumerator> source, Func<T, long?> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Min();

    public static float? Min<T, TSource, TEnumerator>(this VeloParallelSequence<T, TSource, TEnumerator> source, Func<T, float?> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Min();

    public static double? Min<T, TSource, TEnumerator>(this VeloParallelSequence<T, TSource, TEnumerator> source, Func<T, double?> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Min();

    public static decimal? Min<T, TSource, TEnumerator>(this VeloParallelSequence<T, TSource, TEnumerator> source, Func<T, decimal?> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Min();

    public static TResult Min<T, TResult, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, TResult> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Min();

    public static TResult Min<T, TResult, TSource, TEnumerator, TSelector>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        VeloSelector<T, TResult, TSelector> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TSelector : struct, ISelector<T, TResult>
        => source.Select(selector).Min();

    public static TResult Min<T, TResult, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        ISelector<T, TResult> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Min();

    // --- Max (exact 22 PLINQ overloads + struct selector) ---

    public static int Max<TSource, TEnumerator>(this VeloParallelSequence<int, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<int, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<int>
        => VeloParallelTerminals.Max<int, TSource, TEnumerator>(source.Source, source.Options);

    public static long Max<TSource, TEnumerator>(this VeloParallelSequence<long, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<long, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<long>
        => VeloParallelTerminals.Max<long, TSource, TEnumerator>(source.Source, source.Options);

    public static float Max<TSource, TEnumerator>(this VeloParallelSequence<float, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<float, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<float>
        => VeloParallelTerminals.Max<float, TSource, TEnumerator>(source.Source, source.Options);

    public static double Max<TSource, TEnumerator>(this VeloParallelSequence<double, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<double, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<double>
        => VeloParallelTerminals.Max<double, TSource, TEnumerator>(source.Source, source.Options);

    public static decimal Max<TSource, TEnumerator>(this VeloParallelSequence<decimal, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<decimal, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<decimal>
        => VeloParallelTerminals.Max<decimal, TSource, TEnumerator>(source.Source, source.Options);

    public static int? Max<TSource, TEnumerator>(this VeloParallelSequence<int?, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<int?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<int?>
        => VeloParallelTerminals.Max<int?, TSource, TEnumerator>(source.Source, source.Options);

    public static long? Max<TSource, TEnumerator>(this VeloParallelSequence<long?, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<long?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<long?>
        => VeloParallelTerminals.Max<long?, TSource, TEnumerator>(source.Source, source.Options);

    public static float? Max<TSource, TEnumerator>(this VeloParallelSequence<float?, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<float?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<float?>
        => VeloParallelTerminals.Max<float?, TSource, TEnumerator>(source.Source, source.Options);

    public static double? Max<TSource, TEnumerator>(this VeloParallelSequence<double?, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<double?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<double?>
        => VeloParallelTerminals.Max<double?, TSource, TEnumerator>(source.Source, source.Options);

    public static decimal? Max<TSource, TEnumerator>(this VeloParallelSequence<decimal?, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<decimal?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<decimal?>
        => VeloParallelTerminals.Max<decimal?, TSource, TEnumerator>(source.Source, source.Options);

    public static T Max<T, TSource, TEnumerator>(this VeloParallelSequence<T, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => VeloParallelTerminals.Max<T, TSource, TEnumerator>(source.Source, source.Options);

    public static int Max<T, TSource, TEnumerator>(this VeloParallelSequence<T, TSource, TEnumerator> source, Func<T, int> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Max();

    public static long Max<T, TSource, TEnumerator>(this VeloParallelSequence<T, TSource, TEnumerator> source, Func<T, long> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Max();

    public static float Max<T, TSource, TEnumerator>(this VeloParallelSequence<T, TSource, TEnumerator> source, Func<T, float> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Max();

    public static double Max<T, TSource, TEnumerator>(this VeloParallelSequence<T, TSource, TEnumerator> source, Func<T, double> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Max();

    public static decimal Max<T, TSource, TEnumerator>(this VeloParallelSequence<T, TSource, TEnumerator> source, Func<T, decimal> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Max();

    public static int? Max<T, TSource, TEnumerator>(this VeloParallelSequence<T, TSource, TEnumerator> source, Func<T, int?> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Max();

    public static long? Max<T, TSource, TEnumerator>(this VeloParallelSequence<T, TSource, TEnumerator> source, Func<T, long?> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Max();

    public static float? Max<T, TSource, TEnumerator>(this VeloParallelSequence<T, TSource, TEnumerator> source, Func<T, float?> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Max();

    public static double? Max<T, TSource, TEnumerator>(this VeloParallelSequence<T, TSource, TEnumerator> source, Func<T, double?> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Max();

    public static decimal? Max<T, TSource, TEnumerator>(this VeloParallelSequence<T, TSource, TEnumerator> source, Func<T, decimal?> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Max();

    public static TResult Max<T, TResult, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, TResult> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Max();

    public static TResult Max<T, TResult, TSource, TEnumerator, TSelector>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        VeloSelector<T, TResult, TSelector> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TSelector : struct, ISelector<T, TResult>
        => source.Select(selector).Max();

    public static TResult Max<T, TResult, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        ISelector<T, TResult> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Max();
}
