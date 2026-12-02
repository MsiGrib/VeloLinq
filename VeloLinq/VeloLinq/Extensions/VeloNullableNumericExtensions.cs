using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Extensions;

public static partial class VeloExtensions
{
    /// <summary>
    /// Computes the sum of a sequence of nullable <see cref="int"/> values.
    /// </summary>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence of nullable <see cref="int"/> values to calculate the sum of.</param>
    /// <returns>The sum of the non-null values in the sequence, or <c>0</c> if the sequence contains no non-null values.</returns>
    public static int? Sum<TSource, TEnumerator>(this VeloSequence<int?, TSource, TEnumerator> source)
        where TSource : struct, IVeloSource<int?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<int?>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.SumNullableInt32(ref enumerator);
    }

    /// <summary>
    /// Computes the sum of a sequence of nullable <see cref="long"/> values.
    /// </summary>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence of nullable <see cref="long"/> values to calculate the sum of.</param>
    /// <returns>The sum of the non-null values in the sequence, or <c>0</c> if the sequence contains no non-null values.</returns>
    public static long? Sum<TSource, TEnumerator>(this VeloSequence<long?, TSource, TEnumerator> source)
        where TSource : struct, IVeloSource<long?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<long?>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.SumNullableInt64(ref enumerator);
    }

    /// <summary>
    /// Computes the sum of a sequence of nullable <see cref="float"/> values.
    /// </summary>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence of nullable <see cref="float"/> values to calculate the sum of.</param>
    /// <returns>The sum of the non-null values in the sequence, or <c>0</c> if the sequence contains no non-null values.</returns>
    public static float? Sum<TSource, TEnumerator>(this VeloSequence<float?, TSource, TEnumerator> source)
        where TSource : struct, IVeloSource<float?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<float?>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.SumNullableSingle(ref enumerator);
    }

    /// <summary>
    /// Computes the sum of a sequence of nullable <see cref="double"/> values.
    /// </summary>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence of nullable <see cref="double"/> values to calculate the sum of.</param>
    /// <returns>The sum of the non-null values in the sequence, or <c>0</c> if the sequence contains no non-null values.</returns>
    public static double? Sum<TSource, TEnumerator>(this VeloSequence<double?, TSource, TEnumerator> source)
        where TSource : struct, IVeloSource<double?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<double?>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.SumNullableDouble(ref enumerator);
    }

    /// <summary>
    /// Computes the sum of a sequence of nullable <see cref="decimal"/> values.
    /// </summary>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence of nullable <see cref="decimal"/> values to calculate the sum of.</param>
    /// <returns>The sum of the non-null values in the sequence, or <c>0</c> if the sequence contains no non-null values.</returns>
    public static decimal? Sum<TSource, TEnumerator>(this VeloSequence<decimal?, TSource, TEnumerator> source)
        where TSource : struct, IVeloSource<decimal?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<decimal?>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.SumNullableDecimal(ref enumerator);
    }

    /// <summary>
    /// Computes the sum of a sequence of nullable <see cref="int"/> values obtained by invoking a transform function on each element.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence of values to project and sum.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The sum of the non-null projected values.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="selector"/> is <see langword="null"/>.</exception>
    public static int? Sum<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, Func<T, int?> selector)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        ArgumentNullException.ThrowIfNull(selector);

        return source.Select(selector).Sum();
    }

    /// <summary>
    /// Computes the sum of a sequence of nullable <see cref="long"/> values obtained by invoking a transform function on each element.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence of values to project and sum.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The sum of the non-null projected values.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="selector"/> is <see langword="null"/>.</exception>
    public static long? Sum<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, Func<T, long?> selector)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        ArgumentNullException.ThrowIfNull(selector);

        return source.Select(selector).Sum();
    }

    /// <summary>
    /// Computes the sum of a sequence of nullable <see cref="float"/> values obtained by invoking a transform function on each element.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence of values to project and sum.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The sum of the non-null projected values.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="selector"/> is <see langword="null"/>.</exception>
    public static float? Sum<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, Func<T, float?> selector)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        ArgumentNullException.ThrowIfNull(selector);

        return source.Select(selector).Sum();
    }

    /// <summary>
    /// Computes the sum of a sequence of nullable <see cref="double"/> values obtained by invoking a transform function on each element.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence of values to project and sum.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The sum of the non-null projected values.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="selector"/> is <see langword="null"/>.</exception>
    public static double? Sum<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, Func<T, double?> selector)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        ArgumentNullException.ThrowIfNull(selector);

        return source.Select(selector).Sum();
    }

    /// <summary>
    /// Computes the sum of a sequence of nullable <see cref="decimal"/> values obtained by invoking a transform function on each element.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence of values to project and sum.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The sum of the non-null projected values.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="selector"/> is <see langword="null"/>.</exception>
    public static decimal? Sum<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, Func<T, decimal?> selector)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        ArgumentNullException.ThrowIfNull(selector);

        return source.Select(selector).Sum();
    }

    /// <summary>
    /// Computes the average of a sequence of nullable <see cref="int"/> values.
    /// </summary>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence of nullable <see cref="int"/> values to average.</param>
    /// <returns>The average of the non-null values in the sequence, or <see langword="null"/> if the sequence contains no non-null values.</returns>
    public static double? Average<TSource, TEnumerator>(this VeloSequence<int?, TSource, TEnumerator> source)
        where TSource : struct, IVeloSource<int?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<int?>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.AverageIntNullable(ref enumerator);
    }

    /// <summary>
    /// Computes the average of a sequence of nullable <see cref="long"/> values.
    /// </summary>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence of nullable <see cref="long"/> values to average.</param>
    /// <returns>The average of the non-null values in the sequence, or <see langword="null"/> if the sequence contains no non-null values.</returns>
    public static double? Average<TSource, TEnumerator>(this VeloSequence<long?, TSource, TEnumerator> source)
        where TSource : struct, IVeloSource<long?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<long?>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.AverageLongNullable(ref enumerator);
    }

    /// <summary>
    /// Computes the average of a sequence of nullable <see cref="float"/> values.
    /// </summary>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence of nullable <see cref="float"/> values to average.</param>
    /// <returns>The average of the non-null values in the sequence, or <see langword="null"/> if the sequence contains no non-null values.</returns>
    public static float? Average<TSource, TEnumerator>(this VeloSequence<float?, TSource, TEnumerator> source)
        where TSource : struct, IVeloSource<float?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<float?>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.AverageFloatNullable(ref enumerator);
    }

    /// <summary>
    /// Computes the average of a sequence of nullable <see cref="double"/> values.
    /// </summary>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence of nullable <see cref="double"/> values to average.</param>
    /// <returns>The average of the non-null values in the sequence, or <see langword="null"/> if the sequence contains no non-null values.</returns>
    public static double? Average<TSource, TEnumerator>(this VeloSequence<double?, TSource, TEnumerator> source)
        where TSource : struct, IVeloSource<double?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<double?>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.AverageDoubleNullable(ref enumerator);
    }

    /// <summary>
    /// Computes the average of a sequence of nullable <see cref="decimal"/> values.
    /// </summary>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence of nullable <see cref="decimal"/> values to average.</param>
    /// <returns>The average of the non-null values in the sequence, or <see langword="null"/> if the sequence contains no non-null values.</returns>
    public static decimal? Average<TSource, TEnumerator>(this VeloSequence<decimal?, TSource, TEnumerator> source)
        where TSource : struct, IVeloSource<decimal?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<decimal?>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.AverageDecimalNullable(ref enumerator);
    }

    /// <summary>
    /// Computes the average of a sequence of nullable <see cref="int"/> values obtained by invoking a transform function on each element.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence of values to project and average.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The average of the non-null projected values, or <see langword="null"/> if there are no non-null values.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="selector"/> is <see langword="null"/>.</exception>
    public static double? Average<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, Func<T, int?> selector)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        ArgumentNullException.ThrowIfNull(selector);

        return source.Select(selector).Average();
    }

    /// <summary>
    /// Computes the average of a sequence of nullable <see cref="long"/> values obtained by invoking a transform function on each element.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence of values to project and average.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The average of the non-null projected values, or <see langword="null"/> if there are no non-null values.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="selector"/> is <see langword="null"/>.</exception>
    public static double? Average<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, Func<T, long?> selector)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        ArgumentNullException.ThrowIfNull(selector);

        return source.Select(selector).Average();
    }

    /// <summary>
    /// Computes the average of a sequence of nullable <see cref="float"/> values obtained by invoking a transform function on each element.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence of values to project and average.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The average of the non-null projected values, or <see langword="null"/> if there are no non-null values.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="selector"/> is <see langword="null"/>.</exception>
    public static float? Average<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, Func<T, float?> selector)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        ArgumentNullException.ThrowIfNull(selector);

        return source.Select(selector).Average();
    }

    /// <summary>
    /// Computes the average of a sequence of nullable <see cref="double"/> values obtained by invoking a transform function on each element.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence of values to project and average.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The average of the non-null projected values, or <see langword="null"/> if there are no non-null values.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="selector"/> is <see langword="null"/>.</exception>
    public static double? Average<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, Func<T, double?> selector)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        ArgumentNullException.ThrowIfNull(selector);

        return source.Select(selector).Average();
    }

    /// <summary>
    /// Computes the average of a sequence of nullable <see cref="decimal"/> values obtained by invoking a transform function on each element.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence of values to project and average.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The average of the non-null projected values, or <see langword="null"/> if there are no non-null values.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="selector"/> is <see langword="null"/>.</exception>
    public static decimal? Average<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, Func<T, decimal?> selector)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        ArgumentNullException.ThrowIfNull(selector);

        return source.Select(selector).Average();
    }
}
