using System.Numerics;
using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Operators;
using VeloLinq.Structures.Sources;

namespace VeloLinq.Extensions;

/// <summary>
/// Provides high-performance, low-allocation LINQ extension methods for <see cref="VeloSequence{T, TSource, TEnumerator}"/> and <see cref="VeloSpanSequence{T, TSource, TEnumerator}"/>.
/// </summary>
public static partial class VeloExtensions
{
    /// <summary>
    /// Wraps an array as a <see cref="VeloSequence{T, TSource, TEnumerator}"/>.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <param name="source">The array to wrap.</param>
    /// <returns>A <see cref="VeloSequence{T, TSource, TEnumerator}"/> backed by <paramref name="source"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="source"/> is <see langword="null"/>.</exception>
    /// <example>
    /// <code>
    /// int sum = new[] { 1, 2, 3 }.AsVelo().Where(x =&gt; x &gt; 1).Sum();
    /// </code>
    /// </example>
    public static VeloSequence<T, ArraySource<T>, ArrayEnumerator<T>> AsVelo<T>(this T[] source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return new VeloSequence<T, ArraySource<T>, ArrayEnumerator<T>>(new ArraySource<T>(source));
    }

    /// <summary>
    /// Wraps a <see cref="List{T}"/> as a <see cref="VeloSequence{T, TSource, TEnumerator}"/>.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <param name="source">The list to wrap.</param>
    /// <returns>A <see cref="VeloSequence{T, TSource, TEnumerator}"/> backed by <paramref name="source"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="source"/> is <see langword="null"/>.</exception>
    public static VeloSequence<T, ListSource<T>, ListEnumerator<T>> AsVelo<T>(this List<T> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return new VeloSequence<T, ListSource<T>, ListEnumerator<T>>(new ListSource<T>(source));
    }

    /// <summary>
    /// Wraps a <see cref="ReadOnlySpan{T}"/> as a <see cref="VeloSpanSequence{T, TSource, TEnumerator}"/>.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <param name="source">The read-only span to wrap.</param>
    /// <returns>A <see cref="VeloSpanSequence{T, TSource, TEnumerator}"/> backed by <paramref name="source"/>.</returns>
    /// <example>
    /// <code>
    /// ReadOnlySpan&lt;int&gt; span = [1, 2, 3];
    /// int max = span.AsVelo().Max();
    /// </code>
    /// </example>
    public static VeloSpanSequence<T, SpanSource<T>, SpanEnumerator<T>> AsVelo<T>(this ReadOnlySpan<T> source)
        => new(new SpanSource<T>(source));

    /// <summary>
    /// Wraps a non-generic <see cref="System.Collections.IEnumerable"/> as a <see cref="VeloSequence{T, TSource, TEnumerator}"/> of <see cref="object"/>.
    /// </summary>
    /// <param name="source">The non-generic enumerable to wrap.</param>
    /// <returns>A <see cref="VeloSequence{T, TSource, TEnumerator}"/> yielding the elements of <paramref name="source"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="source"/> is <see langword="null"/>.</exception>
    public static VeloSequence<object?, NonGenericEnumerableSource, NonGenericEnumerableEnumerator> AsVelo(
        this System.Collections.IEnumerable source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return new(new NonGenericEnumerableSource(source));
    }

    /// <summary>
    /// Filters a sequence of values based on a value-type predicate.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <typeparam name="TPredicate">The value-type predicate implementing <see cref="IPredicate{T}"/>.</typeparam>
    /// <param name="source">A sequence to filter.</param>
    /// <param name="predicate">A value-type predicate to test each element for a condition.</param>
    /// <returns>A sequence that contains elements from the input sequence that satisfy the condition.</returns>
    public static
        VeloSequence<T, WhereSource<T, TSource, TEnumerator, TPredicate>, WhereEnumerator<T, TEnumerator, TPredicate>>
        Where<T, TSource, TEnumerator, TPredicate>(
            this VeloSequence<T, TSource, TEnumerator> source,
            TPredicate predicate)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
            where TPredicate : struct, IPredicate<T>
        => new(new WhereSource<T, TSource, TEnumerator, TPredicate>(source.Source, predicate));

    /// <summary>
    /// Filters a sequence of values based on a predicate.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence to filter.</param>
    /// <param name="predicate">A function to test each element for a condition.</param>
    /// <returns>A sequence that contains elements from the input sequence that satisfy the condition.</returns>
    /// <example>
    /// <code>
    /// var evens = new[] { 1, 2, 3, 4 }.AsVelo().Where(x =&gt; x % 2 == 0).ToArray();
    /// </code>
    /// </example>
    public static VeloSequence<T, WhereSource<T, TSource, TEnumerator, DelegatePredicate<T>>, WhereEnumerator<T, TEnumerator, DelegatePredicate<T>>>
        Where<T, TSource, TEnumerator>(
            this VeloSequence<T, TSource, TEnumerator> source,
            Func<T, bool> predicate)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.Where(new DelegatePredicate<T>(predicate));

    /// <summary>
    /// Projects each element of a sequence into a new form using a value-type selector.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TResult">The type of the value returned by <paramref name="selector"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <typeparam name="TSelector">The value-type selector implementing <see cref="ISelector{T, TResult}"/>.</typeparam>
    /// <param name="source">A sequence of values to invoke a transform on.</param>
    /// <param name="selector">A value-type selector to apply to each element.</param>
    /// <returns>A sequence whose elements are the result of invoking the transform on each element of <paramref name="source"/>.</returns>
    public static
        VeloSequence<
            TResult,
            SelectSource<T, TResult, TSource, TEnumerator, VeloSelector<T, TResult, TSelector>>,
            SelectEnumerator<T, TResult, TEnumerator, VeloSelector<T, TResult, TSelector>>>
        Select<T, TResult, TSource, TEnumerator, TSelector>(
            this VeloSequence<T, TSource, TEnumerator> source,
            VeloSelector<T, TResult, TSelector> selector)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
            where TSelector : struct, ISelector<T, TResult>
        => new(new SelectSource<T, TResult, TSource, TEnumerator, VeloSelector<T, TResult, TSelector>>(source.Source, selector));

    /// <summary>
    /// Projects each element of a sequence into a new form using an <see cref="ISelector{T, TResult}"/> instance.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TResult">The type of the value returned by <paramref name="selector"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence of values to invoke a transform on.</param>
    /// <param name="selector">An <see cref="ISelector{T, TResult}"/> to apply to each element.</param>
    /// <returns>A sequence whose elements are the result of invoking the transform on each element of <paramref name="source"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="selector"/> is <see langword="null"/>.</exception>
    public static
        VeloSequence<
            TResult,
            SelectSource<T, TResult, TSource, TEnumerator, ISelector<T, TResult>>,
            SelectEnumerator<T, TResult, TEnumerator, ISelector<T, TResult>>>
        Select<T, TResult, TSource, TEnumerator>(
            this VeloSequence<T, TSource, TEnumerator> source,
            ISelector<T, TResult> selector)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
    {
        ArgumentNullException.ThrowIfNull(selector);

        return new(new SelectSource<T, TResult, TSource, TEnumerator, ISelector<T, TResult>>(source.Source, selector));
    }

    /// <summary>
    /// Projects each element of a sequence into a new form.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TResult">The type of the value returned by <paramref name="selector"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence of values to invoke a transform function on.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>A sequence whose elements are the result of invoking the transform function on each element of <paramref name="source"/>.</returns>
    /// <example>
    /// <code>
    /// var lengths = new[] { "a", "bb" }.AsVelo().Select(s =&gt; s.Length).ToArray();
    /// </code>
    /// </example>
    public static
        VeloSequence<
            TResult,
            SelectSource<T, TResult, TSource, TEnumerator, VeloSelector<T, TResult, DelegateSelector<T, TResult>>>,
            SelectEnumerator<T, TResult, TEnumerator, VeloSelector<T, TResult, DelegateSelector<T, TResult>>>>
        Select<T, TResult, TSource, TEnumerator>(
            this VeloSequence<T, TSource, TEnumerator> source,
            Func<T, TResult> selector)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(VeloSelector.Create<T, TResult, DelegateSelector<T, TResult>>(new DelegateSelector<T, TResult>(selector)));

    /// <summary>
    /// Filters a span-backed sequence of values based on a value-type predicate.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The ref-struct-compatible sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The ref-struct-compatible enumerator.</typeparam>
    /// <typeparam name="TPredicate">The value-type predicate implementing <see cref="IPredicate{T}"/>.</typeparam>
    /// <param name="source">A span-backed sequence to filter.</param>
    /// <param name="predicate">A value-type predicate to test each element for a condition.</param>
    /// <returns>A span-backed sequence that contains elements from the input sequence that satisfy the condition.</returns>
    public static VeloSpanSequence<T, SpanWhereSource<T, TSource, TEnumerator, TPredicate>, SpanWhereEnumerator<T, TEnumerator, TPredicate>>
        Where<T, TSource, TEnumerator, TPredicate>(
            this VeloSpanSequence<T, TSource, TEnumerator> source,
            TPredicate predicate)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
        where TPredicate : struct, IPredicate<T>
        => new(new SpanWhereSource<T, TSource, TEnumerator, TPredicate>(source.Source, predicate));

    /// <summary>
    /// Filters a span-backed sequence of values based on a predicate.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The ref-struct-compatible sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The ref-struct-compatible enumerator.</typeparam>
    /// <param name="source">A span-backed sequence to filter.</param>
    /// <param name="predicate">A function to test each element for a condition.</param>
    /// <returns>A span-backed sequence that contains elements from the input sequence that satisfy the condition.</returns>
    public static
        VeloSpanSequence<
            T,
            SpanWhereSource<T, TSource, TEnumerator, DelegatePredicate<T>>,
            SpanWhereEnumerator<T, TEnumerator, DelegatePredicate<T>>>
        Where<T, TSource, TEnumerator>(
            this VeloSpanSequence<T, TSource, TEnumerator> source,
            Func<T, bool> predicate)
            where TSource : IVeloSource<T, TEnumerator>, allows ref struct
            where TEnumerator : IVeloEnumerator<T>, allows ref struct
        => source.Where(new DelegatePredicate<T>(predicate));

    /// <summary>
    /// Projects each element of a span-backed sequence into a new form using a value-type selector.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TResult">The type of the value returned by <paramref name="selector"/>.</typeparam>
    /// <typeparam name="TSource">The ref-struct-compatible sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The ref-struct-compatible enumerator.</typeparam>
    /// <typeparam name="TSelector">The value-type selector implementing <see cref="ISelector{T, TResult}"/>.</typeparam>
    /// <param name="source">A span-backed sequence of values to invoke a transform on.</param>
    /// <param name="selector">A value-type selector to apply to each element.</param>
    /// <returns>A span-backed sequence whose elements are the result of invoking the transform on each element of <paramref name="source"/>.</returns>
    public static
        VeloSpanSequence<
            TResult,
            SpanSelectSource<T, TResult, TSource, TEnumerator, VeloSelector<T, TResult, TSelector>>,
            SpanSelectEnumerator<T, TResult, TEnumerator, VeloSelector<T, TResult, TSelector>>>
        Select<T, TResult, TSource, TEnumerator, TSelector>(
            this VeloSpanSequence<T, TSource, TEnumerator> source,
            VeloSelector<T, TResult, TSelector> selector)
            where TSource : IVeloSource<T, TEnumerator>, allows ref struct
            where TEnumerator : IVeloEnumerator<T>, allows ref struct
            where TSelector : struct, ISelector<T, TResult>
        => new(new SpanSelectSource<T, TResult, TSource, TEnumerator, VeloSelector<T, TResult, TSelector>>(source.Source, selector));

    /// <summary>
    /// Projects each element of a span-backed sequence into a new form using an <see cref="ISelector{T, TResult}"/> instance.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TResult">The type of the value returned by <paramref name="selector"/>.</typeparam>
    /// <typeparam name="TSource">The ref-struct-compatible sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The ref-struct-compatible enumerator.</typeparam>
    /// <param name="source">A span-backed sequence of values to invoke a transform on.</param>
    /// <param name="selector">An <see cref="ISelector{T, TResult}"/> to apply to each element.</param>
    /// <returns>A span-backed sequence whose elements are the result of invoking the transform on each element of <paramref name="source"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="selector"/> is <see langword="null"/>.</exception>
    public static
        VeloSpanSequence<
            TResult,
            SpanSelectSource<T, TResult, TSource, TEnumerator, ISelector<T, TResult>>,
            SpanSelectEnumerator<T, TResult, TEnumerator, ISelector<T, TResult>>>
        Select<T, TResult, TSource, TEnumerator>(
            this VeloSpanSequence<T, TSource, TEnumerator> source,
            ISelector<T, TResult> selector)
            where TSource : IVeloSource<T, TEnumerator>, allows ref struct
            where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        ArgumentNullException.ThrowIfNull(selector);

        return new(new SpanSelectSource<T, TResult, TSource, TEnumerator, ISelector<T, TResult>>(source.Source, selector));
    }

    /// <summary>
    /// Projects each element of a span-backed sequence into a new form.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TResult">The type of the value returned by <paramref name="selector"/>.</typeparam>
    /// <typeparam name="TSource">The ref-struct-compatible sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The ref-struct-compatible enumerator.</typeparam>
    /// <param name="source">A span-backed sequence of values to invoke a transform function on.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>A span-backed sequence whose elements are the result of invoking the transform function on each element of <paramref name="source"/>.</returns>
    public static
        VeloSpanSequence<
            TResult,
            SpanSelectSource<T, TResult, TSource, TEnumerator, VeloSelector<T, TResult, DelegateSelector<T, TResult>>>,
            SpanSelectEnumerator<T, TResult, TEnumerator, VeloSelector<T, TResult, DelegateSelector<T, TResult>>>>
        Select<T, TResult, TSource, TEnumerator>(
            this VeloSpanSequence<T, TSource, TEnumerator> source,
            Func<T, TResult> selector)
            where TSource : IVeloSource<T, TEnumerator>, allows ref struct
            where TEnumerator : IVeloEnumerator<T>, allows ref struct
        => source.Select(VeloSelector.Create<T, TResult, DelegateSelector<T, TResult>>(new DelegateSelector<T, TResult>(selector)));

    /// <summary>
    /// Annotates a sequence with metadata indicating that its elements are already sorted in ascending order.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence known to be sorted in ascending order.</param>
    /// <returns>A sequence wrapping <paramref name="source"/> with ascending-sort metadata enabled.</returns>
    public static VeloSequence<T, MetadataSource<T, TSource, TEnumerator>, TEnumerator>
        AssumeSortedAscending<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new MetadataSource<T, TSource, TEnumerator>(source.Source));

    /// <summary>
    /// Returns the number of elements in a sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence that contains elements to be counted.</param>
    /// <returns>The number of elements in the input sequence.</returns>
    public static int Count<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        SequenceInfo info = source.Info;

        if (info.ExactCount is int exact)
            return exact;

        if (info.IsKnownEmpty)
            return 0;

        return source.Source.Count();
    }

    /// <summary>
    /// Returns the number of elements in a span-backed sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The ref-struct-compatible sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The ref-struct-compatible enumerator.</typeparam>
    /// <param name="source">A span-backed sequence that contains elements to be counted.</param>
    /// <returns>The number of elements in the input sequence.</returns>
    public static int Count<T, TSource, TEnumerator>(this VeloSpanSequence<T, TSource, TEnumerator> source)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        SequenceInfo info = source.Info;

        if (info.ExactCount is int exact)
            return exact;

        if (info.IsKnownEmpty)
            return 0;

        return source.Source.Count();
    }

    /// <summary>
    /// Computes the sum of a sequence of numeric values.
    /// </summary>
    /// <typeparam name="T">The numeric element type implementing <see cref="INumber{T}"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence of numeric values to calculate the sum of.</param>
    /// <returns>The sum of the values in the sequence.</returns>
    public static T Sum<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source)
        where T : INumber<T>
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        if (source.Info.IsKnownEmpty || source.Info.ExactCount == 0)
            return T.Zero;

        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.Sum<T, TEnumerator>(ref enumerator);
    }

    /// <summary>
    /// Computes the sum of a span-backed sequence of numeric values.
    /// </summary>
    /// <typeparam name="T">The numeric element type implementing <see cref="INumber{T}"/>.</typeparam>
    /// <typeparam name="TSource">The ref-struct-compatible sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The ref-struct-compatible enumerator.</typeparam>
    /// <param name="source">A span-backed sequence of numeric values to calculate the sum of.</param>
    /// <returns>The sum of the values in the sequence.</returns>
    public static T Sum<T, TSource, TEnumerator>(this VeloSpanSequence<T, TSource, TEnumerator> source)
        where T : INumber<T>
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        if (source.Info.IsKnownEmpty || source.Info.ExactCount == 0)
            return T.Zero;

        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.Sum<T, TEnumerator>(ref enumerator);
    }

    /// <summary>
    /// Computes the sum of the sequence of numeric values obtained by invoking a value-type selector on each element.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TResult">The numeric result type implementing <see cref="INumber{T}"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <typeparam name="TSelector">The value-type selector implementing <see cref="ISelector{T, TResult}"/>.</typeparam>
    /// <param name="source">A sequence of values to project and sum.</param>
    /// <param name="selector">A value-type selector to apply to each element.</param>
    /// <returns>The sum of the projected values.</returns>
    public static TResult Sum<T, TResult, TSource, TEnumerator, TSelector>(
            this VeloSequence<T, TSource, TEnumerator> source,
            VeloSelector<T, TResult, TSelector> selector)
            where TResult : INumber<TResult>
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
            where TSelector : struct, ISelector<T, TResult>
        => source.Select(selector).Sum();

    /// <summary>
    /// Computes the sum of the sequence of numeric values obtained by invoking an <see cref="ISelector{T, TResult}"/> on each element.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TResult">The numeric result type implementing <see cref="INumber{T}"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence of values to project and sum.</param>
    /// <param name="selector">An <see cref="ISelector{T, TResult}"/> to apply to each element.</param>
    /// <returns>The sum of the projected values.</returns>
    public static TResult Sum<T, TResult, TSource, TEnumerator>(
            this VeloSequence<T, TSource, TEnumerator> source,
            ISelector<T, TResult> selector)
            where TResult : INumber<TResult>
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Sum();

    /// <summary>
    /// Computes the sum of the sequence of numeric values obtained by invoking a transform function on each element.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TResult">The numeric result type implementing <see cref="INumber{T}"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence of values to project and sum.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The sum of the projected values.</returns>
    public static TResult Sum<T, TResult, TSource, TEnumerator>(
            this VeloSequence<T, TSource, TEnumerator> source,
            Func<T, TResult> selector)
            where TResult : INumber<TResult>
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Sum();

    /// <summary>
    /// Computes the sum of the span-backed sequence of numeric values obtained by invoking a value-type selector on each element.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TResult">The numeric result type implementing <see cref="INumber{T}"/>.</typeparam>
    /// <typeparam name="TSource">The ref-struct-compatible sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The ref-struct-compatible enumerator.</typeparam>
    /// <typeparam name="TSelector">The value-type selector implementing <see cref="ISelector{T, TResult}"/>.</typeparam>
    /// <param name="source">A span-backed sequence of values to project and sum.</param>
    /// <param name="selector">A value-type selector to apply to each element.</param>
    /// <returns>The sum of the projected values.</returns>
    public static TResult Sum<T, TResult, TSource, TEnumerator, TSelector>(
            this VeloSpanSequence<T, TSource, TEnumerator> source,
            VeloSelector<T, TResult, TSelector> selector)
            where TResult : INumber<TResult>
            where TSource : IVeloSource<T, TEnumerator>, allows ref struct
            where TEnumerator : IVeloEnumerator<T>, allows ref struct
            where TSelector : struct, ISelector<T, TResult>
        => source.Select(selector).Sum();

    /// <summary>
    /// Computes the sum of the span-backed sequence of numeric values obtained by invoking an <see cref="ISelector{T, TResult}"/> on each element.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TResult">The numeric result type implementing <see cref="INumber{T}"/>.</typeparam>
    /// <typeparam name="TSource">The ref-struct-compatible sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The ref-struct-compatible enumerator.</typeparam>
    /// <param name="source">A span-backed sequence of values to project and sum.</param>
    /// <param name="selector">An <see cref="ISelector{T, TResult}"/> to apply to each element.</param>
    /// <returns>The sum of the projected values.</returns>
    public static TResult Sum<T, TResult, TSource, TEnumerator>(
            this VeloSpanSequence<T, TSource, TEnumerator> source,
            ISelector<T, TResult> selector)
            where TResult : INumber<TResult>
            where TSource : IVeloSource<T, TEnumerator>, allows ref struct
            where TEnumerator : IVeloEnumerator<T>, allows ref struct
        => source.Select(selector).Sum();

    /// <summary>
    /// Computes the sum of the span-backed sequence of numeric values obtained by invoking a transform function on each element.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TResult">The numeric result type implementing <see cref="INumber{T}"/>.</typeparam>
    /// <typeparam name="TSource">The ref-struct-compatible sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The ref-struct-compatible enumerator.</typeparam>
    /// <param name="source">A span-backed sequence of values to project and sum.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The sum of the projected values.</returns>
    public static TResult Sum<T, TResult, TSource, TEnumerator>(
            this VeloSpanSequence<T, TSource, TEnumerator> source,
            Func<T, TResult> selector)
            where TResult : INumber<TResult>
            where TSource : IVeloSource<T, TEnumerator>, allows ref struct
            where TEnumerator : IVeloEnumerator<T>, allows ref struct
        => source.Select(selector).Sum();

    /// <summary>
    /// Returns the minimum value in a sequence of values.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence of values to determine the minimum value of.</param>
    /// <returns>The minimum value in the sequence.</returns>
    /// <exception cref="InvalidOperationException">Thrown when <paramref name="source"/> contains no elements and <typeparamref name="T"/> is a non-nullable value type.</exception>
    public static T Min<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        SequenceInfo info = source.Info;
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.Min<T, TEnumerator>(ref enumerator, info.IsSortedAscending);
    }

    /// <summary>
    /// Returns the minimum value in a span-backed sequence of values.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The ref-struct-compatible sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The ref-struct-compatible enumerator.</typeparam>
    /// <param name="source">A span-backed sequence of values to determine the minimum value of.</param>
    /// <returns>The minimum value in the sequence.</returns>
    /// <exception cref="InvalidOperationException">Thrown when <paramref name="source"/> contains no elements and <typeparamref name="T"/> is a non-nullable value type.</exception>
    public static T Min<T, TSource, TEnumerator>(this VeloSpanSequence<T, TSource, TEnumerator> source)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        SequenceInfo info = source.Info;
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.Min<T, TEnumerator>(ref enumerator, info.IsSortedAscending);
    }

    /// <summary>
    /// Creates an array from a sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">The sequence to create an array from.</param>
    /// <returns>An array that contains the elements from the input sequence.</returns>
    public static T[] ToArray<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        SequenceInfo info = source.Info;

        if (info.IsKnownEmpty)
            return [];

        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.ToArray<T, TEnumerator>(ref enumerator, info);
    }

    /// <summary>
    /// Creates an array from a span-backed sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The ref-struct-compatible sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The ref-struct-compatible enumerator.</typeparam>
    /// <param name="source">The span-backed sequence to create an array from.</param>
    /// <returns>An array that contains the elements from the input sequence.</returns>
    public static T[] ToArray<T, TSource, TEnumerator>(this VeloSpanSequence<T, TSource, TEnumerator> source)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        SequenceInfo info = source.Info;

        if (info.IsKnownEmpty)
            return [];

        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.ToArray<T, TEnumerator>(ref enumerator, info);
    }

    /// <summary>
    /// Determines whether a sequence contains any elements.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">The sequence to check for emptiness.</param>
    /// <returns><see langword="true"/> if the source sequence contains any elements; otherwise, <see langword="false"/>.</returns>
    public static bool Any<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        if (source.Info.IsKnownEmpty || source.Info.ExactCount == 0)
            return false;

        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.Any<T, TEnumerator>(ref enumerator);
    }

    /// <summary>
    /// Determines whether any element of a sequence satisfies a value-type predicate.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <typeparam name="TPredicate">The predicate type implementing <see cref="IPredicate{T}"/>.</typeparam>
    /// <param name="source">A sequence whose elements to apply the predicate to.</param>
    /// <param name="predicate">A value-type predicate to test each element for a condition.</param>
    /// <returns><see langword="true"/> if any elements in the source sequence pass the test in the specified predicate; otherwise, <see langword="false"/>.</returns>
    public static bool Any<T, TSource, TEnumerator, TPredicate>(this VeloSequence<T, TSource, TEnumerator> source, TPredicate predicate)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : IPredicate<T>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.Any<T, TEnumerator, TPredicate>(ref enumerator, predicate);
    }

    /// <summary>
    /// Determines whether any element of a sequence satisfies a condition.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence whose elements to apply the predicate to.</param>
    /// <param name="predicate">A function to test each element for a condition.</param>
    /// <returns><see langword="true"/> if any elements in the source sequence pass the test in the specified predicate; otherwise, <see langword="false"/>.</returns>
    public static bool Any<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, Func<T, bool> predicate)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.Any(new DelegatePredicate<T>(predicate));

    /// <summary>
    /// Determines whether all elements of a sequence satisfy a value-type predicate.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <typeparam name="TPredicate">The predicate type implementing <see cref="IPredicate{T}"/>.</typeparam>
    /// <param name="source">A sequence that contains the elements to apply the predicate to.</param>
    /// <param name="predicate">A value-type predicate to test each element for a condition.</param>
    /// <returns><see langword="true"/> if every element of the source sequence passes the test in the specified predicate, or if the sequence is empty; otherwise, <see langword="false"/>.</returns>
    public static bool All<T, TSource, TEnumerator, TPredicate>(this VeloSequence<T, TSource, TEnumerator> source, TPredicate predicate)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : IPredicate<T>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.All<T, TEnumerator, TPredicate>(ref enumerator, predicate);
    }

    /// <summary>
    /// Determines whether all elements of a sequence satisfy a condition.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence that contains the elements to apply the predicate to.</param>
    /// <param name="predicate">A function to test each element for a condition.</param>
    /// <returns><see langword="true"/> if every element of the source sequence passes the test in the specified predicate, or if the sequence is empty; otherwise, <see langword="false"/>.</returns>
    public static bool All<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, Func<T, bool> predicate)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.All(new DelegatePredicate<T>(predicate));

    /// <summary>
    /// Determines whether a sequence contains a specified element by using the default equality comparer.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence in which to locate a value.</param>
    /// <param name="value">The value to locate in the sequence.</param>
    /// <returns><see langword="true"/> if the source sequence contains an element that has the specified value; otherwise, <see langword="false"/>.</returns>
    public static bool Contains<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, T value)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.Contains(ref enumerator, value);
    }

    /// <summary>
    /// Returns the first element of a sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">The sequence to return the first element of.</param>
    /// <returns>The first element in the specified sequence.</returns>
    /// <exception cref="InvalidOperationException">Thrown when <paramref name="source"/> is empty.</exception>
    public static T First<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.First<T, TEnumerator>(ref enumerator);
    }

    /// <summary>
    /// Returns the first element in a sequence that satisfies a value-type predicate.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <typeparam name="TPredicate">The predicate type implementing <see cref="IPredicate{T}"/>.</typeparam>
    /// <param name="source">A sequence to return an element from.</param>
    /// <param name="predicate">A value-type predicate to test each element for a condition.</param>
    /// <returns>The first element in the sequence that passes the test in the specified predicate.</returns>
    /// <exception cref="InvalidOperationException">Thrown when no element satisfies the condition.</exception>
    public static T First<T, TSource, TEnumerator, TPredicate>(this VeloSequence<T, TSource, TEnumerator> source, TPredicate predicate)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : IPredicate<T>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.First<T, TEnumerator, TPredicate>(ref enumerator, predicate);
    }

    /// <summary>
    /// Returns the first element in a sequence that satisfies a specified condition.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence to return an element from.</param>
    /// <param name="predicate">A function to test each element for a condition.</param>
    /// <returns>The first element in the sequence that passes the test in the specified predicate function.</returns>
    /// <exception cref="InvalidOperationException">Thrown when no element satisfies the condition.</exception>
    public static T First<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, Func<T, bool> predicate)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.First(new DelegatePredicate<T>(predicate));

    /// <summary>
    /// Returns the first element of a sequence, or a specified default value if the sequence contains no elements.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">The sequence to return the first element of.</param>
    /// <param name="defaultValue">The default value to return if the sequence is empty.</param>
    /// <returns><paramref name="defaultValue"/> if <paramref name="source"/> is empty; otherwise, the first element in <paramref name="source"/>.</returns>
    public static T FirstOrDefault<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, T defaultValue = default!)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.FirstOrDefault(ref enumerator, defaultValue);
    }

    /// <summary>
    /// Returns the first element of a sequence that satisfies a value-type predicate, or a default value if no such element is found.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <typeparam name="TPredicate">The predicate type implementing <see cref="IPredicate{T}"/>.</typeparam>
    /// <param name="source">A sequence to return an element from.</param>
    /// <param name="predicate">A value-type predicate to test each element for a condition.</param>
    /// <param name="defaultValue">The default value to return if no element satisfies the condition.</param>
    /// <returns><paramref name="defaultValue"/> if no element passes the test; otherwise, the first matching element.</returns>
    public static T FirstOrDefault<T, TSource, TEnumerator, TPredicate>(this VeloSequence<T, TSource, TEnumerator> source, TPredicate predicate, T defaultValue = default!)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : IPredicate<T>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.FirstOrDefault(ref enumerator, predicate, defaultValue);
    }

    /// <summary>
    /// Returns the first element of a sequence that satisfies a condition, or a default value if no such element is found.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence to return an element from.</param>
    /// <param name="predicate">A function to test each element for a condition.</param>
    /// <param name="defaultValue">The default value to return if no element satisfies the condition.</param>
    /// <returns><paramref name="defaultValue"/> if no element passes the test; otherwise, the first matching element.</returns>
    public static T FirstOrDefault<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, Func<T, bool> predicate, T defaultValue = default!)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.FirstOrDefault(new DelegatePredicate<T>(predicate), defaultValue);

    /// <summary>
    /// Returns the last element of a sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence to return the last element of.</param>
    /// <returns>The value at the last position in the source sequence.</returns>
    /// <exception cref="InvalidOperationException">Thrown when <paramref name="source"/> is empty.</exception>
    public static T Last<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.Last<T, TEnumerator>(ref enumerator);
    }

    /// <summary>
    /// Returns the last element of a sequence that satisfies a value-type predicate.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <typeparam name="TPredicate">The predicate type implementing <see cref="IPredicate{T}"/>.</typeparam>
    /// <param name="source">A sequence to return an element from.</param>
    /// <param name="predicate">A value-type predicate to test each element for a condition.</param>
    /// <returns>The last element in the sequence that passes the test in the specified predicate.</returns>
    /// <exception cref="InvalidOperationException">Thrown when no element satisfies the condition.</exception>
    public static T Last<T, TSource, TEnumerator, TPredicate>(this VeloSequence<T, TSource, TEnumerator> source, TPredicate predicate)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : IPredicate<T>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.Last<T, TEnumerator, TPredicate>(ref enumerator, predicate);
    }

    /// <summary>
    /// Returns the last element of a sequence that satisfies a specified condition.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence to return an element from.</param>
    /// <param name="predicate">A function to test each element for a condition.</param>
    /// <returns>The last element in the sequence that passes the test in the specified predicate function.</returns>
    /// <exception cref="InvalidOperationException">Thrown when no element satisfies the condition.</exception>
    public static T Last<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, Func<T, bool> predicate)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.Last(new DelegatePredicate<T>(predicate));

    /// <summary>
    /// Returns the last element of a sequence, or a specified default value if the sequence contains no elements.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence to return the last element of.</param>
    /// <param name="defaultValue">The default value to return if the sequence is empty.</param>
    /// <returns><paramref name="defaultValue"/> if the source sequence is empty; otherwise, the last element in the sequence.</returns>
    public static T LastOrDefault<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, T defaultValue = default!)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.LastOrDefault(ref enumerator, defaultValue);
    }

    /// <summary>
    /// Returns the last element of a sequence that satisfies a value-type predicate, or a default value if no such element is found.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <typeparam name="TPredicate">The predicate type implementing <see cref="IPredicate{T}"/>.</typeparam>
    /// <param name="source">A sequence to return an element from.</param>
    /// <param name="predicate">A value-type predicate to test each element for a condition.</param>
    /// <param name="defaultValue">The default value to return if no element satisfies the condition.</param>
    /// <returns><paramref name="defaultValue"/> if no element passes the test; otherwise, the last matching element.</returns>
    public static T LastOrDefault<T, TSource, TEnumerator, TPredicate>(this VeloSequence<T, TSource, TEnumerator> source, TPredicate predicate, T defaultValue = default!)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : IPredicate<T>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.LastOrDefault(ref enumerator, predicate, defaultValue);
    }

    /// <summary>
    /// Returns the last element of a sequence that satisfies a condition, or a default value if no such element is found.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence to return an element from.</param>
    /// <param name="predicate">A function to test each element for a condition.</param>
    /// <param name="defaultValue">The default value to return if no element satisfies the condition.</param>
    /// <returns><paramref name="defaultValue"/> if no element passes the test; otherwise, the last matching element.</returns>
    public static T LastOrDefault<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, Func<T, bool> predicate, T defaultValue = default!)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.LastOrDefault(new DelegatePredicate<T>(predicate), defaultValue);

    /// <summary>
    /// Returns the element at a specified index in a sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence to return an element from.</param>
    /// <param name="index">The zero-based index of the element to retrieve.</param>
    /// <returns>The element at the specified position in the source sequence.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="index"/> is less than 0 or greater than or equal to the number of elements in <paramref name="source"/>.</exception>
    public static T ElementAt<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, int index)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.ElementAt<T, TEnumerator>(ref enumerator, index);
    }

    /// <summary>
    /// Returns the element at a specified index in a sequence or a default value if the index is out of range.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence to return an element from.</param>
    /// <param name="index">The zero-based index of the element to retrieve.</param>
    /// <param name="defaultValue">The default value to return if <paramref name="index"/> is out of range.</param>
    /// <returns>The element at the specified position in the source sequence, or <paramref name="defaultValue"/> if the index is outside the bounds.</returns>
    public static T ElementAtOrDefault<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, int index, T defaultValue = default!)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.ElementAtOrDefault(ref enumerator, index, defaultValue);
    }

    /// <summary>
    /// Returns the maximum value in a sequence of values.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence of values to determine the maximum value of.</param>
    /// <returns>The maximum value in the sequence.</returns>
    /// <exception cref="InvalidOperationException">Thrown when <paramref name="source"/> contains no elements and <typeparamref name="T"/> is a non-nullable value type.</exception>
    public static T Max<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.Max<T, TEnumerator>(ref enumerator);
    }

    /// <summary>
    /// Computes the average of a sequence of <see cref="int"/> values.
    /// </summary>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence of <see cref="int"/> values to calculate the average of.</param>
    /// <returns>The average of the sequence of values.</returns>
    /// <exception cref="InvalidOperationException">Thrown when <paramref name="source"/> contains no elements.</exception>
    public static double Average<TSource, TEnumerator>(this VeloSequence<int, TSource, TEnumerator> source)
        where TSource : struct, IVeloSource<int, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<int>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.AverageInt(ref enumerator);
    }

    /// <summary>
    /// Computes the average of a sequence of <see cref="long"/> values.
    /// </summary>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence of <see cref="long"/> values to calculate the average of.</param>
    /// <returns>The average of the sequence of values.</returns>
    /// <exception cref="InvalidOperationException">Thrown when <paramref name="source"/> contains no elements.</exception>
    public static double Average<TSource, TEnumerator>(this VeloSequence<long, TSource, TEnumerator> source)
        where TSource : struct, IVeloSource<long, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<long>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.AverageLong(ref enumerator);
    }

    /// <summary>
    /// Computes the average of a sequence of <see cref="float"/> values.
    /// </summary>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence of <see cref="float"/> values to calculate the average of.</param>
    /// <returns>The average of the sequence of values.</returns>
    /// <exception cref="InvalidOperationException">Thrown when <paramref name="source"/> contains no elements.</exception>
    public static float Average<TSource, TEnumerator>(this VeloSequence<float, TSource, TEnumerator> source)
        where TSource : struct, IVeloSource<float, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<float>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.AverageFloat(ref enumerator);
    }

    /// <summary>
    /// Computes the average of a sequence of <see cref="double"/> values.
    /// </summary>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence of <see cref="double"/> values to calculate the average of.</param>
    /// <returns>The average of the sequence of values.</returns>
    /// <exception cref="InvalidOperationException">Thrown when <paramref name="source"/> contains no elements.</exception>
    public static double Average<TSource, TEnumerator>(this VeloSequence<double, TSource, TEnumerator> source)
        where TSource : struct, IVeloSource<double, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<double>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.AverageDouble(ref enumerator);
    }

    /// <summary>
    /// Computes the average of a sequence of <see cref="decimal"/> values.
    /// </summary>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence of <see cref="decimal"/> values to calculate the average of.</param>
    /// <returns>The average of the sequence of values.</returns>
    /// <exception cref="InvalidOperationException">Thrown when <paramref name="source"/> contains no elements.</exception>
    public static decimal Average<TSource, TEnumerator>(this VeloSequence<decimal, TSource, TEnumerator> source)
        where TSource : struct, IVeloSource<decimal, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<decimal>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.AverageDecimal(ref enumerator);
    }

    /// <summary>
    /// Determines whether a span-backed sequence contains any elements.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The ref-struct-compatible sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The ref-struct-compatible enumerator.</typeparam>
    /// <param name="source">The span-backed sequence to check for emptiness.</param>
    /// <returns><see langword="true"/> if the source sequence contains any elements; otherwise, <see langword="false"/>.</returns>
    public static bool Any<T, TSource, TEnumerator>(this VeloSpanSequence<T, TSource, TEnumerator> source)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        if (source.Info.IsKnownEmpty || source.Info.ExactCount == 0)
            return false;

        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.Any<T, TEnumerator>(ref enumerator);
    }

    /// <summary>
    /// Determines whether any element of a span-backed sequence satisfies a value-type predicate.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The ref-struct-compatible sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The ref-struct-compatible enumerator.</typeparam>
    /// <typeparam name="TPredicate">The predicate type implementing <see cref="IPredicate{T}"/>.</typeparam>
    /// <param name="source">A span-backed sequence whose elements to apply the predicate to.</param>
    /// <param name="predicate">A value-type predicate to test each element for a condition.</param>
    /// <returns><see langword="true"/> if any elements in the source sequence pass the test in the specified predicate; otherwise, <see langword="false"/>.</returns>
    public static bool Any<T, TSource, TEnumerator, TPredicate>(this VeloSpanSequence<T, TSource, TEnumerator> source, TPredicate predicate)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
        where TPredicate : IPredicate<T>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.Any<T, TEnumerator, TPredicate>(ref enumerator, predicate);
    }

    /// <summary>
    /// Determines whether any element of a span-backed sequence satisfies a condition.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The ref-struct-compatible sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The ref-struct-compatible enumerator.</typeparam>
    /// <param name="source">A span-backed sequence whose elements to apply the predicate to.</param>
    /// <param name="predicate">A function to test each element for a condition.</param>
    /// <returns><see langword="true"/> if any elements in the source sequence pass the test in the specified predicate; otherwise, <see langword="false"/>.</returns>
    public static bool Any<T, TSource, TEnumerator>(this VeloSpanSequence<T, TSource, TEnumerator> source, Func<T, bool> predicate)
            where TSource : IVeloSource<T, TEnumerator>, allows ref struct
            where TEnumerator : IVeloEnumerator<T>, allows ref struct
        => source.Any(new DelegatePredicate<T>(predicate));

    /// <summary>
    /// Determines whether all elements of a span-backed sequence satisfy a value-type predicate.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The ref-struct-compatible sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The ref-struct-compatible enumerator.</typeparam>
    /// <typeparam name="TPredicate">The predicate type implementing <see cref="IPredicate{T}"/>.</typeparam>
    /// <param name="source">A span-backed sequence that contains the elements to apply the predicate to.</param>
    /// <param name="predicate">A value-type predicate to test each element for a condition.</param>
    /// <returns><see langword="true"/> if every element of the source sequence passes the test in the specified predicate, or if the sequence is empty; otherwise, <see langword="false"/>.</returns>
    public static bool All<T, TSource, TEnumerator, TPredicate>(this VeloSpanSequence<T, TSource, TEnumerator> source, TPredicate predicate)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
        where TPredicate : IPredicate<T>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.All<T, TEnumerator, TPredicate>(ref enumerator, predicate);
    }

    /// <summary>
    /// Determines whether all elements of a span-backed sequence satisfy a condition.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The ref-struct-compatible sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The ref-struct-compatible enumerator.</typeparam>
    /// <param name="source">A span-backed sequence that contains the elements to apply the predicate to.</param>
    /// <param name="predicate">A function to test each element for a condition.</param>
    /// <returns><see langword="true"/> if every element of the source sequence passes the test in the specified predicate, or if the sequence is empty; otherwise, <see langword="false"/>.</returns>
    public static bool All<T, TSource, TEnumerator>(this VeloSpanSequence<T, TSource, TEnumerator> source, Func<T, bool> predicate)
            where TSource : IVeloSource<T, TEnumerator>, allows ref struct
            where TEnumerator : IVeloEnumerator<T>, allows ref struct
        => source.All(new DelegatePredicate<T>(predicate));

    /// <summary>
    /// Determines whether a span-backed sequence contains a specified element by using the default equality comparer.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The ref-struct-compatible sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The ref-struct-compatible enumerator.</typeparam>
    /// <param name="source">A span-backed sequence in which to locate a value.</param>
    /// <param name="value">The value to locate in the sequence.</param>
    /// <returns><see langword="true"/> if the source sequence contains an element that has the specified value; otherwise, <see langword="false"/>.</returns>
    public static bool Contains<T, TSource, TEnumerator>(this VeloSpanSequence<T, TSource, TEnumerator> source, T value)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.Contains(ref enumerator, value);
    }

    /// <summary>
    /// Returns the first element of a span-backed sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The ref-struct-compatible sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The ref-struct-compatible enumerator.</typeparam>
    /// <param name="source">The span-backed sequence to return the first element of.</param>
    /// <returns>The first element in the specified sequence.</returns>
    /// <exception cref="InvalidOperationException">Thrown when <paramref name="source"/> is empty.</exception>
    public static T First<T, TSource, TEnumerator>(this VeloSpanSequence<T, TSource, TEnumerator> source)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.First<T, TEnumerator>(ref enumerator);
    }

    /// <summary>
    /// Returns the first element in a span-backed sequence that satisfies a value-type predicate.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The ref-struct-compatible sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The ref-struct-compatible enumerator.</typeparam>
    /// <typeparam name="TPredicate">The predicate type implementing <see cref="IPredicate{T}"/>.</typeparam>
    /// <param name="source">A span-backed sequence to return an element from.</param>
    /// <param name="predicate">A value-type predicate to test each element for a condition.</param>
    /// <returns>The first element in the sequence that passes the test in the specified predicate.</returns>
    /// <exception cref="InvalidOperationException">Thrown when no element satisfies the condition.</exception>
    public static T First<T, TSource, TEnumerator, TPredicate>(this VeloSpanSequence<T, TSource, TEnumerator> source, TPredicate predicate)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
        where TPredicate : IPredicate<T>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.First<T, TEnumerator, TPredicate>(ref enumerator, predicate);
    }

    /// <summary>
    /// Returns the first element in a span-backed sequence that satisfies a specified condition.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The ref-struct-compatible sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The ref-struct-compatible enumerator.</typeparam>
    /// <param name="source">A span-backed sequence to return an element from.</param>
    /// <param name="predicate">A function to test each element for a condition.</param>
    /// <returns>The first element in the sequence that passes the test in the specified predicate function.</returns>
    /// <exception cref="InvalidOperationException">Thrown when no element satisfies the condition.</exception>
    public static T First<T, TSource, TEnumerator>(this VeloSpanSequence<T, TSource, TEnumerator> source, Func<T, bool> predicate)
            where TSource : IVeloSource<T, TEnumerator>, allows ref struct
            where TEnumerator : IVeloEnumerator<T>, allows ref struct
        => source.First(new DelegatePredicate<T>(predicate));

    /// <summary>
    /// Returns the first element of a span-backed sequence, or a specified default value if the sequence contains no elements.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The ref-struct-compatible sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The ref-struct-compatible enumerator.</typeparam>
    /// <param name="source">The span-backed sequence to return the first element of.</param>
    /// <param name="defaultValue">The default value to return if the sequence is empty.</param>
    /// <returns><paramref name="defaultValue"/> if <paramref name="source"/> is empty; otherwise, the first element in <paramref name="source"/>.</returns>
    public static T FirstOrDefault<T, TSource, TEnumerator>(this VeloSpanSequence<T, TSource, TEnumerator> source, T defaultValue = default!)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.FirstOrDefault(ref enumerator, defaultValue);
    }

    /// <summary>
    /// Returns the first element of a span-backed sequence that satisfies a value-type predicate, or a default value if no such element is found.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The ref-struct-compatible sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The ref-struct-compatible enumerator.</typeparam>
    /// <typeparam name="TPredicate">The predicate type implementing <see cref="IPredicate{T}"/>.</typeparam>
    /// <param name="source">A span-backed sequence to return an element from.</param>
    /// <param name="predicate">A value-type predicate to test each element for a condition.</param>
    /// <param name="defaultValue">The default value to return if no element satisfies the condition.</param>
    /// <returns><paramref name="defaultValue"/> if no element passes the test; otherwise, the first matching element.</returns>
    public static T FirstOrDefault<T, TSource, TEnumerator, TPredicate>(this VeloSpanSequence<T, TSource, TEnumerator> source, TPredicate predicate, T defaultValue = default!)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
        where TPredicate : IPredicate<T>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.FirstOrDefault(ref enumerator, predicate, defaultValue);
    }

    /// <summary>
    /// Returns the first element of a span-backed sequence that satisfies a condition, or a default value if no such element is found.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The ref-struct-compatible sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The ref-struct-compatible enumerator.</typeparam>
    /// <param name="source">A span-backed sequence to return an element from.</param>
    /// <param name="predicate">A function to test each element for a condition.</param>
    /// <param name="defaultValue">The default value to return if no element satisfies the condition.</param>
    /// <returns><paramref name="defaultValue"/> if no element passes the test; otherwise, the first matching element.</returns>
    public static T FirstOrDefault<T, TSource, TEnumerator>(this VeloSpanSequence<T, TSource, TEnumerator> source, Func<T, bool> predicate, T defaultValue = default!)
            where TSource : IVeloSource<T, TEnumerator>, allows ref struct
            where TEnumerator : IVeloEnumerator<T>, allows ref struct
        => source.FirstOrDefault(new DelegatePredicate<T>(predicate), defaultValue);

    /// <summary>
    /// Returns the last element of a span-backed sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The ref-struct-compatible sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The ref-struct-compatible enumerator.</typeparam>
    /// <param name="source">A span-backed sequence to return the last element of.</param>
    /// <returns>The value at the last position in the source sequence.</returns>
    /// <exception cref="InvalidOperationException">Thrown when <paramref name="source"/> is empty.</exception>
    public static T Last<T, TSource, TEnumerator>(this VeloSpanSequence<T, TSource, TEnumerator> source)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.Last<T, TEnumerator>(ref enumerator);
    }

    /// <summary>
    /// Returns the last element of a span-backed sequence that satisfies a value-type predicate.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The ref-struct-compatible sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The ref-struct-compatible enumerator.</typeparam>
    /// <typeparam name="TPredicate">The predicate type implementing <see cref="IPredicate{T}"/>.</typeparam>
    /// <param name="source">A span-backed sequence to return an element from.</param>
    /// <param name="predicate">A value-type predicate to test each element for a condition.</param>
    /// <returns>The last element in the sequence that passes the test in the specified predicate.</returns>
    /// <exception cref="InvalidOperationException">Thrown when no element satisfies the condition.</exception>
    public static T Last<T, TSource, TEnumerator, TPredicate>(this VeloSpanSequence<T, TSource, TEnumerator> source, TPredicate predicate)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
        where TPredicate : IPredicate<T>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.Last<T, TEnumerator, TPredicate>(ref enumerator, predicate);
    }

    /// <summary>
    /// Returns the last element of a span-backed sequence that satisfies a specified condition.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The ref-struct-compatible sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The ref-struct-compatible enumerator.</typeparam>
    /// <param name="source">A span-backed sequence to return an element from.</param>
    /// <param name="predicate">A function to test each element for a condition.</param>
    /// <returns>The last element in the sequence that passes the test in the specified predicate function.</returns>
    /// <exception cref="InvalidOperationException">Thrown when no element satisfies the condition.</exception>
    public static T Last<T, TSource, TEnumerator>(this VeloSpanSequence<T, TSource, TEnumerator> source, Func<T, bool> predicate)
            where TSource : IVeloSource<T, TEnumerator>, allows ref struct
            where TEnumerator : IVeloEnumerator<T>, allows ref struct
        => source.Last(new DelegatePredicate<T>(predicate));

    /// <summary>
    /// Returns the last element of a span-backed sequence, or a specified default value if the sequence contains no elements.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The ref-struct-compatible sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The ref-struct-compatible enumerator.</typeparam>
    /// <param name="source">A span-backed sequence to return the last element of.</param>
    /// <param name="defaultValue">The default value to return if the sequence is empty.</param>
    /// <returns><paramref name="defaultValue"/> if the source sequence is empty; otherwise, the last element in the sequence.</returns>
    public static T LastOrDefault<T, TSource, TEnumerator>(this VeloSpanSequence<T, TSource, TEnumerator> source, T defaultValue = default!)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.LastOrDefault(ref enumerator, defaultValue);
    }

    /// <summary>
    /// Returns the last element of a span-backed sequence that satisfies a value-type predicate, or a default value if no such element is found.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The ref-struct-compatible sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The ref-struct-compatible enumerator.</typeparam>
    /// <typeparam name="TPredicate">The predicate type implementing <see cref="IPredicate{T}"/>.</typeparam>
    /// <param name="source">A span-backed sequence to return an element from.</param>
    /// <param name="predicate">A value-type predicate to test each element for a condition.</param>
    /// <param name="defaultValue">The default value to return if no element satisfies the condition.</param>
    /// <returns><paramref name="defaultValue"/> if no element passes the test; otherwise, the last matching element.</returns>
    public static T LastOrDefault<T, TSource, TEnumerator, TPredicate>(this VeloSpanSequence<T, TSource, TEnumerator> source, TPredicate predicate, T defaultValue = default!)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
        where TPredicate : IPredicate<T>
    {
        TEnumerator enumerator = source.GetEnumerator();
        return VeloTerminals.LastOrDefault(ref enumerator, predicate, defaultValue);
    }

    /// <summary>
    /// Returns the last element of a span-backed sequence that satisfies a condition, or a default value if no such element is found.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The ref-struct-compatible sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The ref-struct-compatible enumerator.</typeparam>
    /// <param name="source">A span-backed sequence to return an element from.</param>
    /// <param name="predicate">A function to test each element for a condition.</param>
    /// <param name="defaultValue">The default value to return if no element satisfies the condition.</param>
    /// <returns><paramref name="defaultValue"/> if no element passes the test; otherwise, the last matching element.</returns>
    public static T LastOrDefault<T, TSource, TEnumerator>(this VeloSpanSequence<T, TSource, TEnumerator> source, Func<T, bool> predicate, T defaultValue = default!)
            where TSource : IVeloSource<T, TEnumerator>, allows ref struct
            where TEnumerator : IVeloEnumerator<T>, allows ref struct
        => source.LastOrDefault(new DelegatePredicate<T>(predicate), defaultValue);

    /// <summary>
    /// Returns the element at a specified index in a span-backed sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The ref-struct-compatible sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The ref-struct-compatible enumerator.</typeparam>
    /// <param name="source">A span-backed sequence to return an element from.</param>
    /// <param name="index">The zero-based index of the element to retrieve.</param>
    /// <returns>The element at the specified position in the source sequence.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="index"/> is less than 0 or greater than or equal to the number of elements in <paramref name="source"/>.</exception>
    public static T ElementAt<T, TSource, TEnumerator>(this VeloSpanSequence<T, TSource, TEnumerator> source, int index)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.ElementAt<T, TEnumerator>(ref enumerator, index);
    }

    /// <summary>
    /// Returns the element at a specified index in a span-backed sequence or a default value if the index is out of range.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The ref-struct-compatible sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The ref-struct-compatible enumerator.</typeparam>
    /// <param name="source">A span-backed sequence to return an element from.</param>
    /// <param name="index">The zero-based index of the element to retrieve.</param>
    /// <param name="defaultValue">The default value to return if <paramref name="index"/> is out of range.</param>
    /// <returns>The element at the specified position in the source sequence, or <paramref name="defaultValue"/> if the index is outside the bounds.</returns>
    public static T ElementAtOrDefault<T, TSource, TEnumerator>(this VeloSpanSequence<T, TSource, TEnumerator> source, int index, T defaultValue = default!)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.ElementAtOrDefault(ref enumerator, index, defaultValue);
    }

    /// <summary>
    /// Returns the maximum value in a span-backed sequence of values.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The ref-struct-compatible sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The ref-struct-compatible enumerator.</typeparam>
    /// <param name="source">A span-backed sequence of values to determine the maximum value of.</param>
    /// <returns>The maximum value in the sequence.</returns>
    /// <exception cref="InvalidOperationException">Thrown when <paramref name="source"/> contains no elements and <typeparamref name="T"/> is a non-nullable value type.</exception>
    public static T Max<T, TSource, TEnumerator>(this VeloSpanSequence<T, TSource, TEnumerator> source)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.Max<T, TEnumerator>(ref enumerator);
    }

    /// <summary>
    /// Computes the average of a span-backed sequence of <see cref="int"/> values.
    /// </summary>
    /// <typeparam name="TSource">The ref-struct-compatible sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The ref-struct-compatible enumerator.</typeparam>
    /// <param name="source">A span-backed sequence of <see cref="int"/> values to calculate the average of.</param>
    /// <returns>The average of the sequence of values.</returns>
    /// <exception cref="InvalidOperationException">Thrown when <paramref name="source"/> contains no elements.</exception>
    public static double Average<TSource, TEnumerator>(this VeloSpanSequence<int, TSource, TEnumerator> source)
        where TSource : IVeloSource<int, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<int>, allows ref struct
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.AverageInt(ref enumerator);
    }

    /// <summary>
    /// Computes the average of a span-backed sequence of <see cref="long"/> values.
    /// </summary>
    /// <typeparam name="TSource">The ref-struct-compatible sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The ref-struct-compatible enumerator.</typeparam>
    /// <param name="source">A span-backed sequence of <see cref="long"/> values to calculate the average of.</param>
    /// <returns>The average of the sequence of values.</returns>
    /// <exception cref="InvalidOperationException">Thrown when <paramref name="source"/> contains no elements.</exception>
    public static double Average<TSource, TEnumerator>(this VeloSpanSequence<long, TSource, TEnumerator> source)
        where TSource : IVeloSource<long, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<long>, allows ref struct
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.AverageLong(ref enumerator);
    }

    /// <summary>
    /// Computes the average of a span-backed sequence of <see cref="float"/> values.
    /// </summary>
    /// <typeparam name="TSource">The ref-struct-compatible sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The ref-struct-compatible enumerator.</typeparam>
    /// <param name="source">A span-backed sequence of <see cref="float"/> values to calculate the average of.</param>
    /// <returns>The average of the sequence of values.</returns>
    /// <exception cref="InvalidOperationException">Thrown when <paramref name="source"/> contains no elements.</exception>
    public static float Average<TSource, TEnumerator>(this VeloSpanSequence<float, TSource, TEnumerator> source)
        where TSource : IVeloSource<float, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<float>, allows ref struct
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.AverageFloat(ref enumerator);
    }

    /// <summary>
    /// Computes the average of a span-backed sequence of <see cref="double"/> values.
    /// </summary>
    /// <typeparam name="TSource">The ref-struct-compatible sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The ref-struct-compatible enumerator.</typeparam>
    /// <param name="source">A span-backed sequence of <see cref="double"/> values to calculate the average of.</param>
    /// <returns>The average of the sequence of values.</returns>
    /// <exception cref="InvalidOperationException">Thrown when <paramref name="source"/> contains no elements.</exception>
    public static double Average<TSource, TEnumerator>(this VeloSpanSequence<double, TSource, TEnumerator> source)
        where TSource : IVeloSource<double, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<double>, allows ref struct
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.AverageDouble(ref enumerator);
    }

    /// <summary>
    /// Computes the average of a span-backed sequence of <see cref="decimal"/> values.
    /// </summary>
    /// <typeparam name="TSource">The ref-struct-compatible sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The ref-struct-compatible enumerator.</typeparam>
    /// <param name="source">A span-backed sequence of <see cref="decimal"/> values to calculate the average of.</param>
    /// <returns>The average of the sequence of values.</returns>
    /// <exception cref="InvalidOperationException">Thrown when <paramref name="source"/> contains no elements.</exception>
    public static decimal Average<TSource, TEnumerator>(this VeloSpanSequence<decimal, TSource, TEnumerator> source)
        where TSource : IVeloSource<decimal, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<decimal>, allows ref struct
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.AverageDecimal(ref enumerator);
    }


    /// <summary>
    /// Bypasses a specified number of elements in a sequence and then returns the remaining elements.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence to return elements from.</param>
    /// <param name="count">The number of elements to skip before returning the remaining elements.</param>
    /// <returns>A sequence that contains the elements that occur after the specified index in the input sequence.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="count"/> is negative.</exception>
    public static VeloSequence<T, SkipSource<T, TSource, TEnumerator>, SkipEnumerator<T, TEnumerator>>
        Skip<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, int count)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);

        return new(new SkipSource<T, TSource, TEnumerator>(source.Source, count));
    }

    /// <summary>
    /// Returns a specified number of contiguous elements from the start of a sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">The sequence to return elements from.</param>
    /// <param name="count">The number of elements to return.</param>
    /// <returns>A sequence that contains the specified number of elements from the start of the input sequence.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="count"/> is negative.</exception>
    public static VeloSequence<T, TakeSource<T, TSource, TEnumerator>, TakeEnumerator<T, TEnumerator>>
        Take<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, int count)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);

        return new(new TakeSource<T, TSource, TEnumerator>(source.Source, count));
    }

    /// <summary>
    /// Bypasses a specified number of elements in a span-backed sequence and then returns the remaining elements.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The ref-struct-compatible sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The ref-struct-compatible enumerator.</typeparam>
    /// <param name="source">A span-backed sequence to return elements from.</param>
    /// <param name="count">The number of elements to skip before returning the remaining elements.</param>
    /// <returns>A span-backed sequence that contains the elements that occur after the specified index in the input sequence.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="count"/> is negative.</exception>
    public static VeloSpanSequence<T, SpanSkipSource<T, TSource, TEnumerator>, SpanSkipEnumerator<T, TEnumerator>>
        Skip<T, TSource, TEnumerator>(this VeloSpanSequence<T, TSource, TEnumerator> source, int count)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);

        return new(new SpanSkipSource<T, TSource, TEnumerator>(source.Source, count));
    }

    /// <summary>
    /// Returns a specified number of contiguous elements from the start of a span-backed sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The ref-struct-compatible sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The ref-struct-compatible enumerator.</typeparam>
    /// <param name="source">The span-backed sequence to return elements from.</param>
    /// <param name="count">The number of elements to return.</param>
    /// <returns>A span-backed sequence that contains the specified number of elements from the start of the input sequence.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="count"/> is negative.</exception>
    public static VeloSpanSequence<T, SpanTakeSource<T, TSource, TEnumerator>, SpanTakeEnumerator<T, TEnumerator>>
        Take<T, TSource, TEnumerator>(this VeloSpanSequence<T, TSource, TEnumerator> source, int count)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);

        return new(new SpanTakeSource<T, TSource, TEnumerator>(source.Source, count));
    }
}
