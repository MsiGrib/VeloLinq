using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Extensions;

public static partial class VeloExtensions
{
    /// <summary>
    /// Invokes a transform function on each element of a sequence and returns the minimum resulting value.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TResult">The type of the value returned by <paramref name="selector"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence of values to determine the minimum value of.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The minimum value in the projected sequence.</returns>
    /// <exception cref="InvalidOperationException">Thrown when <paramref name="source"/> contains no elements and <typeparamref name="TResult"/> is a non-nullable value type.</exception>
    public static TResult Min<T, TResult, TSource, TEnumerator>(
            this VeloSequence<T, TSource, TEnumerator> source,
            Func<T, TResult> selector)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Min();

    /// <summary>
    /// Invokes a transform function on each element of a sequence and returns the maximum resulting value.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TResult">The type of the value returned by <paramref name="selector"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence of values to determine the maximum value of.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The maximum value in the projected sequence.</returns>
    /// <exception cref="InvalidOperationException">Thrown when <paramref name="source"/> contains no elements and <typeparamref name="TResult"/> is a non-nullable value type.</exception>
    public static TResult Max<T, TResult, TSource, TEnumerator>(
            this VeloSequence<T, TSource, TEnumerator> source,
            Func<T, TResult> selector)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Max();

    /// <summary>
    /// Invokes a transform function on each element of a span-backed sequence and returns the minimum resulting value.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TResult">The type of the value returned by <paramref name="selector"/>.</typeparam>
    /// <typeparam name="TSource">The ref-struct-compatible sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The ref-struct-compatible enumerator.</typeparam>
    /// <param name="source">A span-backed sequence of values to determine the minimum value of.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The minimum value in the projected sequence.</returns>
    /// <exception cref="InvalidOperationException">Thrown when <paramref name="source"/> contains no elements and <typeparamref name="TResult"/> is a non-nullable value type.</exception>
    public static TResult Min<T, TResult, TSource, TEnumerator>(
            this VeloSpanSequence<T, TSource, TEnumerator> source,
            Func<T, TResult> selector)
            where TSource : IVeloSource<T, TEnumerator>, allows ref struct
            where TEnumerator : IVeloEnumerator<T>, allows ref struct
        => source.Select(selector).Min();

    /// <summary>
    /// Invokes a transform function on each element of a span-backed sequence and returns the maximum resulting value.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TResult">The type of the value returned by <paramref name="selector"/>.</typeparam>
    /// <typeparam name="TSource">The ref-struct-compatible sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The ref-struct-compatible enumerator.</typeparam>
    /// <param name="source">A span-backed sequence of values to determine the maximum value of.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The maximum value in the projected sequence.</returns>
    /// <exception cref="InvalidOperationException">Thrown when <paramref name="source"/> contains no elements and <typeparamref name="TResult"/> is a non-nullable value type.</exception>
    public static TResult Max<T, TResult, TSource, TEnumerator>(
            this VeloSpanSequence<T, TSource, TEnumerator> source,
            Func<T, TResult> selector)
            where TSource : IVeloSource<T, TEnumerator>, allows ref struct
            where TEnumerator : IVeloEnumerator<T>, allows ref struct
        => source.Select(selector).Max();

    /// <summary>
    /// Computes the average of a sequence of <see cref="int"/> values obtained by invoking a transform function on each element.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence of elements to project and average.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The average of the projected values.</returns>
    /// <exception cref="InvalidOperationException">Thrown when <paramref name="source"/> contains no elements.</exception>
    public static double Average<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, Func<T, int> selector)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Average();

    /// <summary>
    /// Computes the average of a sequence of <see cref="long"/> values obtained by invoking a transform function on each element.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence of elements to project and average.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The average of the projected values.</returns>
    /// <exception cref="InvalidOperationException">Thrown when <paramref name="source"/> contains no elements.</exception>
    public static double Average<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, Func<T, long> selector)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Average();

    /// <summary>
    /// Computes the average of a sequence of <see cref="float"/> values obtained by invoking a transform function on each element.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence of elements to project and average.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The average of the projected values.</returns>
    /// <exception cref="InvalidOperationException">Thrown when <paramref name="source"/> contains no elements.</exception>
    public static float Average<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, Func<T, float> selector)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Average();

    /// <summary>
    /// Computes the average of a sequence of <see cref="double"/> values obtained by invoking a transform function on each element.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence of elements to project and average.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The average of the projected values.</returns>
    /// <exception cref="InvalidOperationException">Thrown when <paramref name="source"/> contains no elements.</exception>
    public static double Average<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, Func<T, double> selector)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Average();

    /// <summary>
    /// Computes the average of a sequence of <see cref="decimal"/> values obtained by invoking a transform function on each element.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence of elements to project and average.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The average of the projected values.</returns>
    /// <exception cref="InvalidOperationException">Thrown when <paramref name="source"/> contains no elements.</exception>
    public static decimal Average<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, Func<T, decimal> selector)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Average();

    /// <summary>
    /// Computes the average of a span-backed sequence of <see cref="int"/> values obtained by invoking a transform function on each element.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The ref-struct-compatible sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The ref-struct-compatible enumerator.</typeparam>
    /// <param name="source">A span-backed sequence of elements to project and average.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The average of the projected values.</returns>
    /// <exception cref="InvalidOperationException">Thrown when <paramref name="source"/> contains no elements.</exception>
    public static double Average<T, TSource, TEnumerator>(this VeloSpanSequence<T, TSource, TEnumerator> source, Func<T, int> selector)
            where TSource : IVeloSource<T, TEnumerator>, allows ref struct
            where TEnumerator : IVeloEnumerator<T>, allows ref struct
        => source.Select(selector).Average();

    /// <summary>
    /// Computes the average of a span-backed sequence of <see cref="long"/> values obtained by invoking a transform function on each element.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The ref-struct-compatible sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The ref-struct-compatible enumerator.</typeparam>
    /// <param name="source">A span-backed sequence of elements to project and average.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The average of the projected values.</returns>
    /// <exception cref="InvalidOperationException">Thrown when <paramref name="source"/> contains no elements.</exception>
    public static double Average<T, TSource, TEnumerator>(this VeloSpanSequence<T, TSource, TEnumerator> source, Func<T, long> selector)
            where TSource : IVeloSource<T, TEnumerator>, allows ref struct
            where TEnumerator : IVeloEnumerator<T>, allows ref struct
        => source.Select(selector).Average();

    /// <summary>
    /// Computes the average of a span-backed sequence of <see cref="float"/> values obtained by invoking a transform function on each element.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The ref-struct-compatible sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The ref-struct-compatible enumerator.</typeparam>
    /// <param name="source">A span-backed sequence of elements to project and average.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The average of the projected values.</returns>
    /// <exception cref="InvalidOperationException">Thrown when <paramref name="source"/> contains no elements.</exception>
    public static float Average<T, TSource, TEnumerator>(this VeloSpanSequence<T, TSource, TEnumerator> source, Func<T, float> selector)
            where TSource : IVeloSource<T, TEnumerator>, allows ref struct
            where TEnumerator : IVeloEnumerator<T>, allows ref struct
        => source.Select(selector).Average();

    /// <summary>
    /// Computes the average of a span-backed sequence of <see cref="double"/> values obtained by invoking a transform function on each element.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The ref-struct-compatible sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The ref-struct-compatible enumerator.</typeparam>
    /// <param name="source">A span-backed sequence of elements to project and average.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The average of the projected values.</returns>
    /// <exception cref="InvalidOperationException">Thrown when <paramref name="source"/> contains no elements.</exception>
    public static double Average<T, TSource, TEnumerator>(this VeloSpanSequence<T, TSource, TEnumerator> source, Func<T, double> selector)
            where TSource : IVeloSource<T, TEnumerator>, allows ref struct
            where TEnumerator : IVeloEnumerator<T>, allows ref struct
        => source.Select(selector).Average();

    /// <summary>
    /// Computes the average of a span-backed sequence of <see cref="decimal"/> values obtained by invoking a transform function on each element.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The ref-struct-compatible sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The ref-struct-compatible enumerator.</typeparam>
    /// <param name="source">A span-backed sequence of elements to project and average.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The average of the projected values.</returns>
    /// <exception cref="InvalidOperationException">Thrown when <paramref name="source"/> contains no elements.</exception>
    public static decimal Average<T, TSource, TEnumerator>(this VeloSpanSequence<T, TSource, TEnumerator> source, Func<T, decimal> selector)
            where TSource : IVeloSource<T, TEnumerator>, allows ref struct
            where TEnumerator : IVeloEnumerator<T>, allows ref struct
        => source.Select(selector).Average();
}
