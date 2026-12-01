using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Extensions;

public static partial class VeloExtensions
{
    public static int? Sum<TSource, TEnumerator>(this VeloSequence<int?, TSource, TEnumerator> source)
        where TSource : struct, IVeloSource<int?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<int?>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.SumNullableInt32(ref enumerator);
    }

    public static long? Sum<TSource, TEnumerator>(this VeloSequence<long?, TSource, TEnumerator> source)
        where TSource : struct, IVeloSource<long?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<long?>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.SumNullableInt64(ref enumerator);
    }

    public static float? Sum<TSource, TEnumerator>(this VeloSequence<float?, TSource, TEnumerator> source)
        where TSource : struct, IVeloSource<float?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<float?>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.SumNullableSingle(ref enumerator);
    }

    public static double? Sum<TSource, TEnumerator>(this VeloSequence<double?, TSource, TEnumerator> source)
        where TSource : struct, IVeloSource<double?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<double?>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.SumNullableDouble(ref enumerator);
    }

    public static decimal? Sum<TSource, TEnumerator>(this VeloSequence<decimal?, TSource, TEnumerator> source)
        where TSource : struct, IVeloSource<decimal?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<decimal?>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.SumNullableDecimal(ref enumerator);
    }

    public static int? Sum<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, Func<T, int?> selector)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        ArgumentNullException.ThrowIfNull(selector);

        return source.Select(selector).Sum();
    }

    public static long? Sum<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, Func<T, long?> selector)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        ArgumentNullException.ThrowIfNull(selector);

        return source.Select(selector).Sum();
    }

    public static float? Sum<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, Func<T, float?> selector)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        ArgumentNullException.ThrowIfNull(selector);

        return source.Select(selector).Sum();
    }

    public static double? Sum<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, Func<T, double?> selector)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        ArgumentNullException.ThrowIfNull(selector);

        return source.Select(selector).Sum();
    }

    public static decimal? Sum<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, Func<T, decimal?> selector)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        ArgumentNullException.ThrowIfNull(selector);

        return source.Select(selector).Sum();
    }

    public static double? Average<TSource, TEnumerator>(this VeloSequence<int?, TSource, TEnumerator> source)
        where TSource : struct, IVeloSource<int?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<int?>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.AverageIntNullable(ref enumerator);
    }

    public static double? Average<TSource, TEnumerator>(this VeloSequence<long?, TSource, TEnumerator> source)
        where TSource : struct, IVeloSource<long?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<long?>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.AverageLongNullable(ref enumerator);
    }

    public static float? Average<TSource, TEnumerator>(this VeloSequence<float?, TSource, TEnumerator> source)
        where TSource : struct, IVeloSource<float?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<float?>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.AverageFloatNullable(ref enumerator);
    }

    public static double? Average<TSource, TEnumerator>(this VeloSequence<double?, TSource, TEnumerator> source)
        where TSource : struct, IVeloSource<double?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<double?>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.AverageDoubleNullable(ref enumerator);
    }

    public static decimal? Average<TSource, TEnumerator>(this VeloSequence<decimal?, TSource, TEnumerator> source)
        where TSource : struct, IVeloSource<decimal?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<decimal?>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.AverageDecimalNullable(ref enumerator);
    }

    public static double? Average<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, Func<T, int?> selector)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        ArgumentNullException.ThrowIfNull(selector);

        return source.Select(selector).Average();
    }

    public static double? Average<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, Func<T, long?> selector)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        ArgumentNullException.ThrowIfNull(selector);

        return source.Select(selector).Average();
    }

    public static float? Average<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, Func<T, float?> selector)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        ArgumentNullException.ThrowIfNull(selector);

        return source.Select(selector).Average();
    }

    public static double? Average<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, Func<T, double?> selector)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        ArgumentNullException.ThrowIfNull(selector);

        return source.Select(selector).Average();
    }

    public static decimal? Average<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, Func<T, decimal?> selector)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        ArgumentNullException.ThrowIfNull(selector);

        return source.Select(selector).Average();
    }
}
