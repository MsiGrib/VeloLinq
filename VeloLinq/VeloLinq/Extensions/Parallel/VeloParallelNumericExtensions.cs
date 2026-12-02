using System.Numerics;
using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Parallel.Abstractions;

namespace VeloLinq.Extensions;

public static partial class VeloParallelExtensions
{
    // --- Sum (exact 20 PLINQ overloads + generic INumber<T> + struct selector) ---

    /// <summary>
    /// Computes the sum of a parallel sequence of <see cref="int"/> values.
    /// </summary>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of <see cref="int"/> values to calculate the sum of.</param>
    /// <returns>The sum of the values in the sequence.</returns>
    public static int Sum<TSource, TEnumerator>(this VeloParallelSequence<int, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<int, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<int>
        => VeloParallelTerminals.Sum<int, TSource, TEnumerator>(source.Source, source.Options);

    /// <summary>
    /// Computes the sum of a parallel sequence of <see cref="long"/> values.
    /// </summary>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of <see cref="long"/> values to calculate the sum of.</param>
    /// <returns>The sum of the values in the sequence.</returns>
    public static long Sum<TSource, TEnumerator>(this VeloParallelSequence<long, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<long, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<long>
        => VeloParallelTerminals.Sum<long, TSource, TEnumerator>(source.Source, source.Options);

    /// <summary>
    /// Computes the sum of a parallel sequence of <see cref="float"/> values.
    /// </summary>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of <see cref="float"/> values to calculate the sum of.</param>
    /// <returns>The sum of the values in the sequence.</returns>
    public static float Sum<TSource, TEnumerator>(this VeloParallelSequence<float, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<float, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<float>
        => VeloParallelTerminals.Sum<float, TSource, TEnumerator>(source.Source, source.Options);

    /// <summary>
    /// Computes the sum of a parallel sequence of <see cref="double"/> values.
    /// </summary>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of <see cref="double"/> values to calculate the sum of.</param>
    /// <returns>The sum of the values in the sequence.</returns>
    public static double Sum<TSource, TEnumerator>(this VeloParallelSequence<double, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<double, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<double>
        => VeloParallelTerminals.Sum<double, TSource, TEnumerator>(source.Source, source.Options);

    /// <summary>
    /// Computes the sum of a parallel sequence of <see cref="decimal"/> values.
    /// </summary>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of <see cref="decimal"/> values to calculate the sum of.</param>
    /// <returns>The sum of the values in the sequence.</returns>
    public static decimal Sum<TSource, TEnumerator>(this VeloParallelSequence<decimal, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<decimal, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<decimal>
        => VeloParallelTerminals.Sum<decimal, TSource, TEnumerator>(source.Source, source.Options);

    /// <summary>
    /// Computes the sum of a parallel sequence of numeric values.
    /// </summary>
    /// <typeparam name="T">The numeric type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of values to calculate the sum of.</param>
    /// <returns>The sum of the values in the sequence.</returns>
    public static T Sum<T, TSource, TEnumerator>(this VeloParallelSequence<T, TSource, TEnumerator> source)
        where T : INumber<T>
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => VeloParallelTerminals.Sum<T, TSource, TEnumerator>(source.Source, source.Options);

    /// <summary>
    /// Computes the sum of a parallel sequence of nullable <see cref="int"/> values.
    /// </summary>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of nullable <see cref="int"/> values to calculate the sum of.</param>
    /// <returns>The sum of the non-<see langword="null"/> values in the sequence.</returns>
    public static int? Sum<TSource, TEnumerator>(this VeloParallelSequence<int?, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<int?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<int?>
        => VeloParallelTerminals.SumNullableInt32<TSource, TEnumerator>(source.Source, source.Options);

    /// <summary>
    /// Computes the sum of a parallel sequence of nullable <see cref="long"/> values.
    /// </summary>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of nullable <see cref="long"/> values to calculate the sum of.</param>
    /// <returns>The sum of the non-<see langword="null"/> values in the sequence.</returns>
    public static long? Sum<TSource, TEnumerator>(this VeloParallelSequence<long?, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<long?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<long?>
        => VeloParallelTerminals.SumNullableInt64<TSource, TEnumerator>(source.Source, source.Options);

    /// <summary>
    /// Computes the sum of a parallel sequence of nullable <see cref="float"/> values.
    /// </summary>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of nullable <see cref="float"/> values to calculate the sum of.</param>
    /// <returns>The sum of the non-<see langword="null"/> values in the sequence.</returns>
    public static float? Sum<TSource, TEnumerator>(this VeloParallelSequence<float?, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<float?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<float?>
        => VeloParallelTerminals.SumNullableSingle<TSource, TEnumerator>(source.Source, source.Options);

    /// <summary>
    /// Computes the sum of a parallel sequence of nullable <see cref="double"/> values.
    /// </summary>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of nullable <see cref="double"/> values to calculate the sum of.</param>
    /// <returns>The sum of the non-<see langword="null"/> values in the sequence.</returns>
    public static double? Sum<TSource, TEnumerator>(this VeloParallelSequence<double?, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<double?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<double?>
        => VeloParallelTerminals.SumNullableDouble<TSource, TEnumerator>(source.Source, source.Options);

    /// <summary>
    /// Computes the sum of a parallel sequence of nullable <see cref="decimal"/> values.
    /// </summary>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of nullable <see cref="decimal"/> values to calculate the sum of.</param>
    /// <returns>The sum of the non-<see langword="null"/> values in the sequence.</returns>
    public static decimal? Sum<TSource, TEnumerator>(this VeloParallelSequence<decimal?, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<decimal?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<decimal?>
        => VeloParallelTerminals.SumNullableDecimal<TSource, TEnumerator>(source.Source, source.Options);

    /// <summary>
    /// Computes the sum of the sequence of <see cref="int"/> values that are obtained by invoking a transform function on each element of a parallel sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of values that are used to calculate a sum.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The sum of the projected values.</returns>
    public static int Sum<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, int> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Sum();

    /// <summary>
    /// Computes the sum of the sequence of <see cref="long"/> values that are obtained by invoking a transform function on each element of a parallel sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of values that are used to calculate a sum.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The sum of the projected values.</returns>
    public static long Sum<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, long> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Sum();

    /// <summary>
    /// Computes the sum of the sequence of <see cref="float"/> values that are obtained by invoking a transform function on each element of a parallel sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of values that are used to calculate a sum.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The sum of the projected values.</returns>
    public static float Sum<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, float> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Sum();

    /// <summary>
    /// Computes the sum of the sequence of <see cref="double"/> values that are obtained by invoking a transform function on each element of a parallel sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of values that are used to calculate a sum.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The sum of the projected values.</returns>
    public static double Sum<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, double> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Sum();

    /// <summary>
    /// Computes the sum of the sequence of <see cref="decimal"/> values that are obtained by invoking a transform function on each element of a parallel sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of values that are used to calculate a sum.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The sum of the projected values.</returns>
    public static decimal Sum<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, decimal> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Sum();

    /// <summary>
    /// Computes the sum of the sequence of nullable <see cref="int"/> values that are obtained by invoking a transform function on each element of a parallel sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of values that are used to calculate a sum.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The sum of the non-<see langword="null"/> projected values.</returns>
    public static int? Sum<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, int?> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Sum();

    /// <summary>
    /// Computes the sum of the sequence of nullable <see cref="long"/> values that are obtained by invoking a transform function on each element of a parallel sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of values that are used to calculate a sum.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The sum of the non-<see langword="null"/> projected values.</returns>
    public static long? Sum<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, long?> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Sum();

    /// <summary>
    /// Computes the sum of the sequence of nullable <see cref="float"/> values that are obtained by invoking a transform function on each element of a parallel sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of values that are used to calculate a sum.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The sum of the non-<see langword="null"/> projected values.</returns>
    public static float? Sum<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, float?> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Sum();

    /// <summary>
    /// Computes the sum of the sequence of nullable <see cref="double"/> values that are obtained by invoking a transform function on each element of a parallel sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of values that are used to calculate a sum.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The sum of the non-<see langword="null"/> projected values.</returns>
    public static double? Sum<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, double?> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Sum();

    /// <summary>
    /// Computes the sum of the sequence of nullable <see cref="decimal"/> values that are obtained by invoking a transform function on each element of a parallel sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of values that are used to calculate a sum.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The sum of the non-<see langword="null"/> projected values.</returns>
    public static decimal? Sum<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, decimal?> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Sum();

    /// <summary>
    /// Computes the sum of the numeric values obtained by invoking a wrapped value-type selector on each element of a parallel sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TResult">The numeric type returned by <paramref name="selector"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <typeparam name="TSelector">The value type implementing <see cref="ISelector{T, TResult}"/>.</typeparam>
    /// <param name="source">A parallel sequence of values that are used to calculate a sum.</param>
    /// <param name="selector">The selector wrapper to apply to each element.</param>
    /// <returns>The sum of the projected values.</returns>
    public static TResult Sum<T, TResult, TSource, TEnumerator, TSelector>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        VeloSelector<T, TResult, TSelector> selector)
        where TResult : INumber<TResult>
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TSelector : struct, ISelector<T, TResult>
        => source.Select(selector).Sum();

    /// <summary>
    /// Computes the sum of the numeric values obtained by invoking an <see cref="ISelector{T, TResult}"/> on each element of a parallel sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TResult">The numeric type returned by <paramref name="selector"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of values that are used to calculate a sum.</param>
    /// <param name="selector">The selector instance to apply to each element.</param>
    /// <returns>The sum of the projected values.</returns>
    public static TResult Sum<T, TResult, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        ISelector<T, TResult> selector)
        where TResult : INumber<TResult>
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Sum();

    // --- Average (exact 20 PLINQ overloads) ---

    /// <summary>
    /// Computes the average of a parallel sequence of <see cref="int"/> values.
    /// </summary>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of <see cref="int"/> values to calculate the average of.</param>
    /// <returns>The average of the sequence of values.</returns>
    public static double Average<TSource, TEnumerator>(this VeloParallelSequence<int, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<int, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<int>
        => VeloParallelTerminals.AverageInt<TSource, TEnumerator>(source.Source, source.Options);

    /// <summary>
    /// Computes the average of a parallel sequence of <see cref="long"/> values.
    /// </summary>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of <see cref="long"/> values to calculate the average of.</param>
    /// <returns>The average of the sequence of values.</returns>
    public static double Average<TSource, TEnumerator>(this VeloParallelSequence<long, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<long, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<long>
        => VeloParallelTerminals.AverageLong<TSource, TEnumerator>(source.Source, source.Options);

    /// <summary>
    /// Computes the average of a parallel sequence of <see cref="float"/> values.
    /// </summary>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of <see cref="float"/> values to calculate the average of.</param>
    /// <returns>The average of the sequence of values.</returns>
    public static float Average<TSource, TEnumerator>(this VeloParallelSequence<float, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<float, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<float>
        => VeloParallelTerminals.AverageFloat<TSource, TEnumerator>(source.Source, source.Options);

    /// <summary>
    /// Computes the average of a parallel sequence of <see cref="double"/> values.
    /// </summary>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of <see cref="double"/> values to calculate the average of.</param>
    /// <returns>The average of the sequence of values.</returns>
    public static double Average<TSource, TEnumerator>(this VeloParallelSequence<double, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<double, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<double>
        => VeloParallelTerminals.AverageDouble<TSource, TEnumerator>(source.Source, source.Options);

    /// <summary>
    /// Computes the average of a parallel sequence of <see cref="decimal"/> values.
    /// </summary>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of <see cref="decimal"/> values to calculate the average of.</param>
    /// <returns>The average of the sequence of values.</returns>
    public static decimal Average<TSource, TEnumerator>(this VeloParallelSequence<decimal, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<decimal, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<decimal>
        => VeloParallelTerminals.AverageDecimal<TSource, TEnumerator>(source.Source, source.Options);

    /// <summary>
    /// Computes the average of a parallel sequence of nullable <see cref="int"/> values.
    /// </summary>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of nullable <see cref="int"/> values to calculate the average of.</param>
    /// <returns>The average of the sequence of non-<see langword="null"/> values, or <see langword="null"/> if the sequence is empty or contains only <see langword="null"/> values.</returns>
    public static double? Average<TSource, TEnumerator>(this VeloParallelSequence<int?, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<int?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<int?>
        => VeloParallelTerminals.AverageNullableInt32<TSource, TEnumerator>(source.Source, source.Options);

    /// <summary>
    /// Computes the average of a parallel sequence of nullable <see cref="long"/> values.
    /// </summary>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of nullable <see cref="long"/> values to calculate the average of.</param>
    /// <returns>The average of the sequence of non-<see langword="null"/> values, or <see langword="null"/> if the sequence is empty or contains only <see langword="null"/> values.</returns>
    public static double? Average<TSource, TEnumerator>(this VeloParallelSequence<long?, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<long?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<long?>
        => VeloParallelTerminals.AverageNullableInt64<TSource, TEnumerator>(source.Source, source.Options);

    /// <summary>
    /// Computes the average of a parallel sequence of nullable <see cref="float"/> values.
    /// </summary>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of nullable <see cref="float"/> values to calculate the average of.</param>
    /// <returns>The average of the sequence of non-<see langword="null"/> values, or <see langword="null"/> if the sequence is empty or contains only <see langword="null"/> values.</returns>
    public static float? Average<TSource, TEnumerator>(this VeloParallelSequence<float?, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<float?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<float?>
        => VeloParallelTerminals.AverageNullableSingle<TSource, TEnumerator>(source.Source, source.Options);

    /// <summary>
    /// Computes the average of a parallel sequence of nullable <see cref="double"/> values.
    /// </summary>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of nullable <see cref="double"/> values to calculate the average of.</param>
    /// <returns>The average of the sequence of non-<see langword="null"/> values, or <see langword="null"/> if the sequence is empty or contains only <see langword="null"/> values.</returns>
    public static double? Average<TSource, TEnumerator>(this VeloParallelSequence<double?, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<double?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<double?>
        => VeloParallelTerminals.AverageNullableDouble<TSource, TEnumerator>(source.Source, source.Options);

    /// <summary>
    /// Computes the average of a parallel sequence of nullable <see cref="decimal"/> values.
    /// </summary>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of nullable <see cref="decimal"/> values to calculate the average of.</param>
    /// <returns>The average of the sequence of non-<see langword="null"/> values, or <see langword="null"/> if the sequence is empty or contains only <see langword="null"/> values.</returns>
    public static decimal? Average<TSource, TEnumerator>(this VeloParallelSequence<decimal?, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<decimal?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<decimal?>
        => VeloParallelTerminals.AverageNullableDecimal<TSource, TEnumerator>(source.Source, source.Options);

    /// <summary>
    /// Computes the average of a sequence of <see cref="int"/> values that are obtained by invoking a transform function on each element of a parallel sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of values that are used to calculate an average.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The average of the projected values.</returns>
    public static double Average<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, int> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Average();

    /// <summary>
    /// Computes the average of a sequence of <see cref="long"/> values that are obtained by invoking a transform function on each element of a parallel sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of values that are used to calculate an average.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The average of the projected values.</returns>
    public static double Average<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, long> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Average();

    /// <summary>
    /// Computes the average of a sequence of <see cref="float"/> values that are obtained by invoking a transform function on each element of a parallel sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of values that are used to calculate an average.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The average of the projected values.</returns>
    public static float Average<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, float> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Average();

    /// <summary>
    /// Computes the average of a sequence of <see cref="double"/> values that are obtained by invoking a transform function on each element of a parallel sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of values that are used to calculate an average.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The average of the projected values.</returns>
    public static double Average<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, double> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Average();

    /// <summary>
    /// Computes the average of a sequence of <see cref="decimal"/> values that are obtained by invoking a transform function on each element of a parallel sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of values that are used to calculate an average.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The average of the projected values.</returns>
    public static decimal Average<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, decimal> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Average();

    /// <summary>
    /// Computes the average of a sequence of nullable <see cref="int"/> values that are obtained by invoking a transform function on each element of a parallel sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of values that are used to calculate an average.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The average of the non-<see langword="null"/> projected values, or <see langword="null"/> if the sequence is empty or all projected values are <see langword="null"/>.</returns>
    public static double? Average<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, int?> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Average();

    /// <summary>
    /// Computes the average of a sequence of nullable <see cref="long"/> values that are obtained by invoking a transform function on each element of a parallel sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of values that are used to calculate an average.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The average of the non-<see langword="null"/> projected values, or <see langword="null"/> if the sequence is empty or all projected values are <see langword="null"/>.</returns>
    public static double? Average<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, long?> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Average();

    /// <summary>
    /// Computes the average of a sequence of nullable <see cref="float"/> values that are obtained by invoking a transform function on each element of a parallel sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of values that are used to calculate an average.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The average of the non-<see langword="null"/> projected values, or <see langword="null"/> if the sequence is empty or all projected values are <see langword="null"/>.</returns>
    public static float? Average<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, float?> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Average();

    /// <summary>
    /// Computes the average of a sequence of nullable <see cref="double"/> values that are obtained by invoking a transform function on each element of a parallel sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of values that are used to calculate an average.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The average of the non-<see langword="null"/> projected values, or <see langword="null"/> if the sequence is empty or all projected values are <see langword="null"/>.</returns>
    public static double? Average<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, double?> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Average();

    /// <summary>
    /// Computes the average of a sequence of nullable <see cref="decimal"/> values that are obtained by invoking a transform function on each element of a parallel sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of values that are used to calculate an average.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The average of the non-<see langword="null"/> projected values, or <see langword="null"/> if the sequence is empty or all projected values are <see langword="null"/>.</returns>
    public static decimal? Average<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, decimal?> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Average();

    // --- Min (exact 22 PLINQ overloads + struct selector) ---

    /// <summary>
    /// Returns the minimum value in a parallel sequence of <see cref="int"/> values.
    /// </summary>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of <see cref="int"/> values to determine the minimum value of.</param>
    /// <returns>The minimum value in <paramref name="source"/>.</returns>
    public static int Min<TSource, TEnumerator>(this VeloParallelSequence<int, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<int, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<int>
        => VeloParallelTerminals.Min<int, TSource, TEnumerator>(source.Source, source.Options);

    /// <summary>
    /// Returns the minimum value in a parallel sequence of <see cref="long"/> values.
    /// </summary>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of <see cref="long"/> values to determine the minimum value of.</param>
    /// <returns>The minimum value in <paramref name="source"/>.</returns>
    public static long Min<TSource, TEnumerator>(this VeloParallelSequence<long, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<long, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<long>
        => VeloParallelTerminals.Min<long, TSource, TEnumerator>(source.Source, source.Options);

    /// <summary>
    /// Returns the minimum value in a parallel sequence of <see cref="float"/> values.
    /// </summary>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of <see cref="float"/> values to determine the minimum value of.</param>
    /// <returns>The minimum value in <paramref name="source"/>.</returns>
    public static float Min<TSource, TEnumerator>(this VeloParallelSequence<float, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<float, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<float>
        => VeloParallelTerminals.Min<float, TSource, TEnumerator>(source.Source, source.Options);

    /// <summary>
    /// Returns the minimum value in a parallel sequence of <see cref="double"/> values.
    /// </summary>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of <see cref="double"/> values to determine the minimum value of.</param>
    /// <returns>The minimum value in <paramref name="source"/>.</returns>
    public static double Min<TSource, TEnumerator>(this VeloParallelSequence<double, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<double, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<double>
        => VeloParallelTerminals.Min<double, TSource, TEnumerator>(source.Source, source.Options);

    /// <summary>
    /// Returns the minimum value in a parallel sequence of <see cref="decimal"/> values.
    /// </summary>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of <see cref="decimal"/> values to determine the minimum value of.</param>
    /// <returns>The minimum value in <paramref name="source"/>.</returns>
    public static decimal Min<TSource, TEnumerator>(this VeloParallelSequence<decimal, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<decimal, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<decimal>
        => VeloParallelTerminals.Min<decimal, TSource, TEnumerator>(source.Source, source.Options);

    /// <summary>
    /// Returns the minimum value in a parallel sequence of nullable <see cref="int"/> values.
    /// </summary>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of nullable <see cref="int"/> values to determine the minimum value of.</param>
    /// <returns>The minimum non-<see langword="null"/> value in <paramref name="source"/>, or <see langword="null"/> if the sequence is empty or contains only <see langword="null"/> values.</returns>
    public static int? Min<TSource, TEnumerator>(this VeloParallelSequence<int?, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<int?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<int?>
        => VeloParallelTerminals.Min<int?, TSource, TEnumerator>(source.Source, source.Options);

    /// <summary>
    /// Returns the minimum value in a parallel sequence of nullable <see cref="long"/> values.
    /// </summary>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of nullable <see cref="long"/> values to determine the minimum value of.</param>
    /// <returns>The minimum non-<see langword="null"/> value in <paramref name="source"/>, or <see langword="null"/> if the sequence is empty or contains only <see langword="null"/> values.</returns>
    public static long? Min<TSource, TEnumerator>(this VeloParallelSequence<long?, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<long?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<long?>
        => VeloParallelTerminals.Min<long?, TSource, TEnumerator>(source.Source, source.Options);

    /// <summary>
    /// Returns the minimum value in a parallel sequence of nullable <see cref="float"/> values.
    /// </summary>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of nullable <see cref="float"/> values to determine the minimum value of.</param>
    /// <returns>The minimum non-<see langword="null"/> value in <paramref name="source"/>, or <see langword="null"/> if the sequence is empty or contains only <see langword="null"/> values.</returns>
    public static float? Min<TSource, TEnumerator>(this VeloParallelSequence<float?, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<float?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<float?>
        => VeloParallelTerminals.Min<float?, TSource, TEnumerator>(source.Source, source.Options);

    /// <summary>
    /// Returns the minimum value in a parallel sequence of nullable <see cref="double"/> values.
    /// </summary>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of nullable <see cref="double"/> values to determine the minimum value of.</param>
    /// <returns>The minimum non-<see langword="null"/> value in <paramref name="source"/>, or <see langword="null"/> if the sequence is empty or contains only <see langword="null"/> values.</returns>
    public static double? Min<TSource, TEnumerator>(this VeloParallelSequence<double?, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<double?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<double?>
        => VeloParallelTerminals.Min<double?, TSource, TEnumerator>(source.Source, source.Options);

    /// <summary>
    /// Returns the minimum value in a parallel sequence of nullable <see cref="decimal"/> values.
    /// </summary>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of nullable <see cref="decimal"/> values to determine the minimum value of.</param>
    /// <returns>The minimum non-<see langword="null"/> value in <paramref name="source"/>, or <see langword="null"/> if the sequence is empty or contains only <see langword="null"/> values.</returns>
    public static decimal? Min<TSource, TEnumerator>(this VeloParallelSequence<decimal?, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<decimal?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<decimal?>
        => VeloParallelTerminals.Min<decimal?, TSource, TEnumerator>(source.Source, source.Options);

    /// <summary>
    /// Returns the minimum value in a generic parallel sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of values to determine the minimum value of.</param>
    /// <returns>The minimum value in <paramref name="source"/>.</returns>
    public static T Min<T, TSource, TEnumerator>(this VeloParallelSequence<T, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => VeloParallelTerminals.Min<T, TSource, TEnumerator>(source.Source, source.Options);

    /// <summary>
    /// Invokes a transform function on each element of a parallel sequence and returns the minimum <see cref="int"/> value.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of values to determine the minimum value of.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The minimum value in the projected sequence.</returns>
    public static int Min<T, TSource, TEnumerator>(this VeloParallelSequence<T, TSource, TEnumerator> source, Func<T, int> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Min();

    /// <summary>
    /// Invokes a transform function on each element of a parallel sequence and returns the minimum <see cref="long"/> value.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of values to determine the minimum value of.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The minimum value in the projected sequence.</returns>
    public static long Min<T, TSource, TEnumerator>(this VeloParallelSequence<T, TSource, TEnumerator> source, Func<T, long> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Min();

    /// <summary>
    /// Invokes a transform function on each element of a parallel sequence and returns the minimum <see cref="float"/> value.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of values to determine the minimum value of.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The minimum value in the projected sequence.</returns>
    public static float Min<T, TSource, TEnumerator>(this VeloParallelSequence<T, TSource, TEnumerator> source, Func<T, float> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Min();

    /// <summary>
    /// Invokes a transform function on each element of a parallel sequence and returns the minimum <see cref="double"/> value.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of values to determine the minimum value of.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The minimum value in the projected sequence.</returns>
    public static double Min<T, TSource, TEnumerator>(this VeloParallelSequence<T, TSource, TEnumerator> source, Func<T, double> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Min();

    /// <summary>
    /// Invokes a transform function on each element of a parallel sequence and returns the minimum <see cref="decimal"/> value.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of values to determine the minimum value of.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The minimum value in the projected sequence.</returns>
    public static decimal Min<T, TSource, TEnumerator>(this VeloParallelSequence<T, TSource, TEnumerator> source, Func<T, decimal> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Min();

    /// <summary>
    /// Invokes a transform function on each element of a parallel sequence and returns the minimum nullable <see cref="int"/> value.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of values to determine the minimum value of.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The minimum non-<see langword="null"/> projected value, or <see langword="null"/> if the sequence is empty or all projected values are <see langword="null"/>.</returns>
    public static int? Min<T, TSource, TEnumerator>(this VeloParallelSequence<T, TSource, TEnumerator> source, Func<T, int?> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Min();

    /// <summary>
    /// Invokes a transform function on each element of a parallel sequence and returns the minimum nullable <see cref="long"/> value.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of values to determine the minimum value of.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The minimum non-<see langword="null"/> projected value, or <see langword="null"/> if the sequence is empty or all projected values are <see langword="null"/>.</returns>
    public static long? Min<T, TSource, TEnumerator>(this VeloParallelSequence<T, TSource, TEnumerator> source, Func<T, long?> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Min();

    /// <summary>
    /// Invokes a transform function on each element of a parallel sequence and returns the minimum nullable <see cref="float"/> value.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of values to determine the minimum value of.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The minimum non-<see langword="null"/> projected value, or <see langword="null"/> if the sequence is empty or all projected values are <see langword="null"/>.</returns>
    public static float? Min<T, TSource, TEnumerator>(this VeloParallelSequence<T, TSource, TEnumerator> source, Func<T, float?> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Min();

    /// <summary>
    /// Invokes a transform function on each element of a parallel sequence and returns the minimum nullable <see cref="double"/> value.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of values to determine the minimum value of.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The minimum non-<see langword="null"/> projected value, or <see langword="null"/> if the sequence is empty or all projected values are <see langword="null"/>.</returns>
    public static double? Min<T, TSource, TEnumerator>(this VeloParallelSequence<T, TSource, TEnumerator> source, Func<T, double?> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Min();

    /// <summary>
    /// Invokes a transform function on each element of a parallel sequence and returns the minimum nullable <see cref="decimal"/> value.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of values to determine the minimum value of.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The minimum non-<see langword="null"/> projected value, or <see langword="null"/> if the sequence is empty or all projected values are <see langword="null"/>.</returns>
    public static decimal? Min<T, TSource, TEnumerator>(this VeloParallelSequence<T, TSource, TEnumerator> source, Func<T, decimal?> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Min();

    /// <summary>
    /// Invokes a transform function on each element of a parallel sequence and returns the minimum resulting value.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TResult">The type of the value returned by <paramref name="selector"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of values to determine the minimum value of.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The minimum value in the projected sequence.</returns>
    public static TResult Min<T, TResult, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, TResult> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Min();

    /// <summary>
    /// Invokes a wrapped value-type selector on each element of a parallel sequence and returns the minimum resulting value.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TResult">The type of the value returned by <paramref name="selector"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <typeparam name="TSelector">The value type implementing <see cref="ISelector{T, TResult}"/>.</typeparam>
    /// <param name="source">A parallel sequence of values to determine the minimum value of.</param>
    /// <param name="selector">The selector wrapper to apply to each element.</param>
    /// <returns>The minimum value in the projected sequence.</returns>
    public static TResult Min<T, TResult, TSource, TEnumerator, TSelector>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        VeloSelector<T, TResult, TSelector> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TSelector : struct, ISelector<T, TResult>
        => source.Select(selector).Min();

    /// <summary>
    /// Invokes an <see cref="ISelector{T, TResult}"/> on each element of a parallel sequence and returns the minimum resulting value.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TResult">The type of the value returned by <paramref name="selector"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of values to determine the minimum value of.</param>
    /// <param name="selector">The selector instance to apply to each element.</param>
    /// <returns>The minimum value in the projected sequence.</returns>
    public static TResult Min<T, TResult, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        ISelector<T, TResult> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Min();

    // --- Max (exact 22 PLINQ overloads + struct selector) ---

    /// <summary>
    /// Returns the maximum value in a parallel sequence of <see cref="int"/> values.
    /// </summary>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of <see cref="int"/> values to determine the maximum value of.</param>
    /// <returns>The maximum value in <paramref name="source"/>.</returns>
    public static int Max<TSource, TEnumerator>(this VeloParallelSequence<int, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<int, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<int>
        => VeloParallelTerminals.Max<int, TSource, TEnumerator>(source.Source, source.Options);

    /// <summary>
    /// Returns the maximum value in a parallel sequence of <see cref="long"/> values.
    /// </summary>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of <see cref="long"/> values to determine the maximum value of.</param>
    /// <returns>The maximum value in <paramref name="source"/>.</returns>
    public static long Max<TSource, TEnumerator>(this VeloParallelSequence<long, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<long, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<long>
        => VeloParallelTerminals.Max<long, TSource, TEnumerator>(source.Source, source.Options);

    /// <summary>
    /// Returns the maximum value in a parallel sequence of <see cref="float"/> values.
    /// </summary>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of <see cref="float"/> values to determine the maximum value of.</param>
    /// <returns>The maximum value in <paramref name="source"/>.</returns>
    public static float Max<TSource, TEnumerator>(this VeloParallelSequence<float, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<float, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<float>
        => VeloParallelTerminals.Max<float, TSource, TEnumerator>(source.Source, source.Options);

    /// <summary>
    /// Returns the maximum value in a parallel sequence of <see cref="double"/> values.
    /// </summary>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of <see cref="double"/> values to determine the maximum value of.</param>
    /// <returns>The maximum value in <paramref name="source"/>.</returns>
    public static double Max<TSource, TEnumerator>(this VeloParallelSequence<double, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<double, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<double>
        => VeloParallelTerminals.Max<double, TSource, TEnumerator>(source.Source, source.Options);

    /// <summary>
    /// Returns the maximum value in a parallel sequence of <see cref="decimal"/> values.
    /// </summary>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of <see cref="decimal"/> values to determine the maximum value of.</param>
    /// <returns>The maximum value in <paramref name="source"/>.</returns>
    public static decimal Max<TSource, TEnumerator>(this VeloParallelSequence<decimal, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<decimal, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<decimal>
        => VeloParallelTerminals.Max<decimal, TSource, TEnumerator>(source.Source, source.Options);

    /// <summary>
    /// Returns the maximum value in a parallel sequence of nullable <see cref="int"/> values.
    /// </summary>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of nullable <see cref="int"/> values to determine the maximum value of.</param>
    /// <returns>The maximum non-<see langword="null"/> value in <paramref name="source"/>, or <see langword="null"/> if the sequence is empty or contains only <see langword="null"/> values.</returns>
    public static int? Max<TSource, TEnumerator>(this VeloParallelSequence<int?, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<int?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<int?>
        => VeloParallelTerminals.Max<int?, TSource, TEnumerator>(source.Source, source.Options);

    /// <summary>
    /// Returns the maximum value in a parallel sequence of nullable <see cref="long"/> values.
    /// </summary>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of nullable <see cref="long"/> values to determine the maximum value of.</param>
    /// <returns>The maximum non-<see langword="null"/> value in <paramref name="source"/>, or <see langword="null"/> if the sequence is empty or contains only <see langword="null"/> values.</returns>
    public static long? Max<TSource, TEnumerator>(this VeloParallelSequence<long?, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<long?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<long?>
        => VeloParallelTerminals.Max<long?, TSource, TEnumerator>(source.Source, source.Options);

    /// <summary>
    /// Returns the maximum value in a parallel sequence of nullable <see cref="float"/> values.
    /// </summary>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of nullable <see cref="float"/> values to determine the maximum value of.</param>
    /// <returns>The maximum non-<see langword="null"/> value in <paramref name="source"/>, or <see langword="null"/> if the sequence is empty or contains only <see langword="null"/> values.</returns>
    public static float? Max<TSource, TEnumerator>(this VeloParallelSequence<float?, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<float?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<float?>
        => VeloParallelTerminals.Max<float?, TSource, TEnumerator>(source.Source, source.Options);

    /// <summary>
    /// Returns the maximum value in a parallel sequence of nullable <see cref="double"/> values.
    /// </summary>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of nullable <see cref="double"/> values to determine the maximum value of.</param>
    /// <returns>The maximum non-<see langword="null"/> value in <paramref name="source"/>, or <see langword="null"/> if the sequence is empty or contains only <see langword="null"/> values.</returns>
    public static double? Max<TSource, TEnumerator>(this VeloParallelSequence<double?, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<double?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<double?>
        => VeloParallelTerminals.Max<double?, TSource, TEnumerator>(source.Source, source.Options);

    /// <summary>
    /// Returns the maximum value in a parallel sequence of nullable <see cref="decimal"/> values.
    /// </summary>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of nullable <see cref="decimal"/> values to determine the maximum value of.</param>
    /// <returns>The maximum non-<see langword="null"/> value in <paramref name="source"/>, or <see langword="null"/> if the sequence is empty or contains only <see langword="null"/> values.</returns>
    public static decimal? Max<TSource, TEnumerator>(this VeloParallelSequence<decimal?, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<decimal?, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<decimal?>
        => VeloParallelTerminals.Max<decimal?, TSource, TEnumerator>(source.Source, source.Options);

    /// <summary>
    /// Returns the maximum value in a generic parallel sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of values to determine the maximum value of.</param>
    /// <returns>The maximum value in <paramref name="source"/>.</returns>
    public static T Max<T, TSource, TEnumerator>(this VeloParallelSequence<T, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => VeloParallelTerminals.Max<T, TSource, TEnumerator>(source.Source, source.Options);

    /// <summary>
    /// Invokes a transform function on each element of a parallel sequence and returns the maximum <see cref="int"/> value.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of values to determine the maximum value of.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The maximum value in the projected sequence.</returns>
    public static int Max<T, TSource, TEnumerator>(this VeloParallelSequence<T, TSource, TEnumerator> source, Func<T, int> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Max();

    /// <summary>
    /// Invokes a transform function on each element of a parallel sequence and returns the maximum <see cref="long"/> value.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of values to determine the maximum value of.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The maximum value in the projected sequence.</returns>
    public static long Max<T, TSource, TEnumerator>(this VeloParallelSequence<T, TSource, TEnumerator> source, Func<T, long> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Max();

    /// <summary>
    /// Invokes a transform function on each element of a parallel sequence and returns the maximum <see cref="float"/> value.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of values to determine the maximum value of.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The maximum value in the projected sequence.</returns>
    public static float Max<T, TSource, TEnumerator>(this VeloParallelSequence<T, TSource, TEnumerator> source, Func<T, float> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Max();

    /// <summary>
    /// Invokes a transform function on each element of a parallel sequence and returns the maximum <see cref="double"/> value.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of values to determine the maximum value of.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The maximum value in the projected sequence.</returns>
    public static double Max<T, TSource, TEnumerator>(this VeloParallelSequence<T, TSource, TEnumerator> source, Func<T, double> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Max();

    /// <summary>
    /// Invokes a transform function on each element of a parallel sequence and returns the maximum <see cref="decimal"/> value.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of values to determine the maximum value of.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The maximum value in the projected sequence.</returns>
    public static decimal Max<T, TSource, TEnumerator>(this VeloParallelSequence<T, TSource, TEnumerator> source, Func<T, decimal> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Max();

    /// <summary>
    /// Invokes a transform function on each element of a parallel sequence and returns the maximum nullable <see cref="int"/> value.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of values to determine the maximum value of.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The maximum non-<see langword="null"/> projected value, or <see langword="null"/> if the sequence is empty or all projected values are <see langword="null"/>.</returns>
    public static int? Max<T, TSource, TEnumerator>(this VeloParallelSequence<T, TSource, TEnumerator> source, Func<T, int?> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Max();

    /// <summary>
    /// Invokes a transform function on each element of a parallel sequence and returns the maximum nullable <see cref="long"/> value.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of values to determine the maximum value of.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The maximum non-<see langword="null"/> projected value, or <see langword="null"/> if the sequence is empty or all projected values are <see langword="null"/>.</returns>
    public static long? Max<T, TSource, TEnumerator>(this VeloParallelSequence<T, TSource, TEnumerator> source, Func<T, long?> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Max();

    /// <summary>
    /// Invokes a transform function on each element of a parallel sequence and returns the maximum nullable <see cref="float"/> value.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of values to determine the maximum value of.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The maximum non-<see langword="null"/> projected value, or <see langword="null"/> if the sequence is empty or all projected values are <see langword="null"/>.</returns>
    public static float? Max<T, TSource, TEnumerator>(this VeloParallelSequence<T, TSource, TEnumerator> source, Func<T, float?> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Max();

    /// <summary>
    /// Invokes a transform function on each element of a parallel sequence and returns the maximum nullable <see cref="double"/> value.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of values to determine the maximum value of.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The maximum non-<see langword="null"/> projected value, or <see langword="null"/> if the sequence is empty or all projected values are <see langword="null"/>.</returns>
    public static double? Max<T, TSource, TEnumerator>(this VeloParallelSequence<T, TSource, TEnumerator> source, Func<T, double?> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Max();

    /// <summary>
    /// Invokes a transform function on each element of a parallel sequence and returns the maximum nullable <see cref="decimal"/> value.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of values to determine the maximum value of.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The maximum non-<see langword="null"/> projected value, or <see langword="null"/> if the sequence is empty or all projected values are <see langword="null"/>.</returns>
    public static decimal? Max<T, TSource, TEnumerator>(this VeloParallelSequence<T, TSource, TEnumerator> source, Func<T, decimal?> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Max();

    /// <summary>
    /// Invokes a transform function on each element of a parallel sequence and returns the maximum resulting value.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TResult">The type of the value returned by <paramref name="selector"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of values to determine the maximum value of.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The maximum value in the projected sequence.</returns>
    public static TResult Max<T, TResult, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, TResult> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Max();

    /// <summary>
    /// Invokes a wrapped value-type selector on each element of a parallel sequence and returns the maximum resulting value.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TResult">The type of the value returned by <paramref name="selector"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <typeparam name="TSelector">The value type implementing <see cref="ISelector{T, TResult}"/>.</typeparam>
    /// <param name="source">A parallel sequence of values to determine the maximum value of.</param>
    /// <param name="selector">The selector wrapper to apply to each element.</param>
    /// <returns>The maximum value in the projected sequence.</returns>
    public static TResult Max<T, TResult, TSource, TEnumerator, TSelector>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        VeloSelector<T, TResult, TSelector> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TSelector : struct, ISelector<T, TResult>
        => source.Select(selector).Max();

    /// <summary>
    /// Invokes an <see cref="ISelector{T, TResult}"/> on each element of a parallel sequence and returns the maximum resulting value.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TResult">The type of the value returned by <paramref name="selector"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">A parallel sequence of values to determine the maximum value of.</param>
    /// <param name="selector">The selector instance to apply to each element.</param>
    /// <returns>The maximum value in the projected sequence.</returns>
    public static TResult Max<T, TResult, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        ISelector<T, TResult> selector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Max();
}
