using System.Numerics;
using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Operators;
using VeloLinq.Structures.Sources;

namespace VeloLinq.Extensions;

public static partial class VeloExtensions
{
    /// <summary>
    /// Projects each element of a sequence into a tuple containing its zero-based index and value.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence of values to index.</param>
    /// <returns>A sequence of <c>(Index, Item)</c> tuples.</returns>
    /// <example>
    /// <code>
    /// var indexed = new[] { "a", "b" }.AsVelo().Index().ToArray();
    /// </code>
    /// </example>
    public static VeloSequence<(int Index, T Item),
        SelectSource<T, (int Index, T Item), TSource, TEnumerator,
            IndexedDelegateSelector<T, (int Index, T Item)>>,
        SelectEnumerator<T, (int Index, T Item), TEnumerator,
            IndexedDelegateSelector<T, (int Index, T Item)>>> Index<T, TSource, TEnumerator>(
            this VeloSequence<T, TSource, TEnumerator> source)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(static (item, index) => (index, item));

    /// <summary>
    /// Yields the elements of a sequence in randomized order.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence of values to shuffle.</param>
    /// <returns>A sequence containing the same elements as <paramref name="source"/> in randomized order.</returns>
    public static VeloSequence<T, ShuffleSource<T, TSource, TEnumerator>, ShuffleEnumerator<T, TEnumerator>>
        Shuffle<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new ShuffleSource<T, TSource, TEnumerator>(source.Source));

    /// <summary>
    /// Generates an infinite arithmetic sequence starting at <paramref name="start"/> and advancing by <paramref name="step"/>.
    /// </summary>
    /// <typeparam name="T">The numeric element type supporting addition.</typeparam>
    /// <param name="start">The initial value of the sequence.</param>
    /// <param name="step">The increment added to each subsequent element.</param>
    /// <returns>An infinite sequence starting at <paramref name="start"/>.</returns>
    /// <example>
    /// <code>
    /// var firstFiveEvens = VeloExtensions.InfiniteSequence(0, 2).Take(5).ToArray();
    /// </code>
    /// </example>
    public static VeloSequence<T, InfiniteSequenceSource<T>, InfiniteSequenceEnumerator<T>>
        InfiniteSequence<T>(T start, T step)
            where T : IAdditionOperators<T, T, T>
        => new(new InfiniteSequenceSource<T>(start, step));

    /// <summary>
    /// Generates a finite arithmetic sequence from <paramref name="start"/> to <paramref name="endInclusive"/> advancing by <paramref name="step"/>.
    /// </summary>
    /// <typeparam name="T">The numeric element type implementing <see cref="INumber{T}"/>.</typeparam>
    /// <param name="start">The initial value of the sequence.</param>
    /// <param name="endInclusive">The inclusive upper or lower bound of the sequence.</param>
    /// <param name="step">The step increment between consecutive elements.</param>
    /// <returns>A finite sequence of numbers from <paramref name="start"/> to <paramref name="endInclusive"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="start"/>, <paramref name="endInclusive"/>, or <paramref name="step"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when any argument is <c>NaN</c>, when <paramref name="step"/> points away from <paramref name="endInclusive"/>, or when <paramref name="step"/> is zero and <paramref name="start"/> != <paramref name="endInclusive"/>.</exception>
    /// <example>
    /// <code>
    /// var seq = VeloExtensions.Sequence(1, 5, 2).ToArray(); // [1, 3, 5]
    /// </code>
    /// </example>
    public static VeloSequence<T, SequenceSource<T>, SequenceEnumerator<T>>
        Sequence<T>(T start, T endInclusive, T step)
        where T : INumber<T>
    {
        ArgumentNullException.ThrowIfNull(start);
        ArgumentNullException.ThrowIfNull(endInclusive);
        ArgumentNullException.ThrowIfNull(step);

        if (T.IsNaN(start))
            throw new ArgumentOutOfRangeException(nameof(start));

        if (T.IsNaN(endInclusive))
            throw new ArgumentOutOfRangeException(nameof(endInclusive));

        if (T.IsNaN(step))
            throw new ArgumentOutOfRangeException(nameof(step));

        int sign = T.Sign(step);

        if (sign > 0 && endInclusive < start)
            throw new ArgumentOutOfRangeException(nameof(endInclusive));

        if (sign < 0 && endInclusive > start)
            throw new ArgumentOutOfRangeException(nameof(endInclusive));

        if (sign == 0 && endInclusive != start)
            throw new ArgumentOutOfRangeException(nameof(step));

        return new(new SequenceSource<T>(start, endInclusive, step, sign >= 0));
    }

    /// <summary>
    /// Correlates the elements of two sequences based on matching keys, preserving unmatched elements from both sequences.
    /// </summary>
    /// <typeparam name="TOuter">The type of the elements of the first sequence.</typeparam>
    /// <typeparam name="TInner">The type of the elements of the second sequence.</typeparam>
    /// <typeparam name="TKey">The type of the keys returned by the key selector functions.</typeparam>
    /// <typeparam name="TResult">The type of the result elements.</typeparam>
    /// <typeparam name="TOuterSource">The value-type source of the outer sequence.</typeparam>
    /// <typeparam name="TOuterEnumerator">The value-type enumerator of the outer sequence.</typeparam>
    /// <typeparam name="TInnerSource">The value-type source of the inner sequence.</typeparam>
    /// <typeparam name="TInnerEnumerator">The value-type enumerator of the inner sequence.</typeparam>
    /// <param name="outer">The first sequence to join.</param>
    /// <param name="inner">The sequence to join to the first sequence.</param>
    /// <param name="outerKeySelector">A function to extract the join key from each element of the first sequence.</param>
    /// <param name="innerKeySelector">A function to extract the join key from each element of the second sequence.</param>
    /// <param name="resultSelector">A function to create a result element from matching or unmatched outer and inner elements.</param>
    /// <param name="comparer">An optional <see cref="IEqualityComparer{T}"/> to hash and compare keys.</param>
    /// <returns>A sequence containing the full outer join results.</returns>
    public static VeloSequence<TResult,
        FullJoinSource<TOuter, TInner, TKey, TResult,
            TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>,
        FullJoinEnumerator<TOuter, TInner, TKey, TResult,
            TOuterEnumerator, TInnerSource, TInnerEnumerator>>
        FullJoin<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>(
            this VeloSequence<TOuter, TOuterSource, TOuterEnumerator> outer,
            VeloSequence<TInner, TInnerSource, TInnerEnumerator> inner,
            Func<TOuter, TKey> outerKeySelector,
            Func<TInner, TKey> innerKeySelector,
            Func<TOuter?, TInner?, TResult> resultSelector,
            IEqualityComparer<TKey>? comparer = null)
            where TOuterSource : struct, IVeloSource<TOuter, TOuterEnumerator>
            where TOuterEnumerator : struct, IVeloEnumerator<TOuter>
            where TInnerSource : struct, IVeloSource<TInner, TInnerEnumerator>
            where TInnerEnumerator : struct, IVeloEnumerator<TInner>
        => new(new FullJoinSource<TOuter, TInner, TKey, TResult,
            TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>(
            outer.Source, inner.Source, outerKeySelector, innerKeySelector, resultSelector, comparer));

    /// <summary>
    /// Correlates the elements of two sequences based on matching keys, preserving unmatched elements from both sequences as tuples.
    /// </summary>
    /// <typeparam name="TOuter">The type of the elements of the first sequence.</typeparam>
    /// <typeparam name="TInner">The type of the elements of the second sequence.</typeparam>
    /// <typeparam name="TKey">The type of the keys returned by the key selector functions.</typeparam>
    /// <typeparam name="TOuterSource">The value-type source of the outer sequence.</typeparam>
    /// <typeparam name="TOuterEnumerator">The value-type enumerator of the outer sequence.</typeparam>
    /// <typeparam name="TInnerSource">The value-type source of the inner sequence.</typeparam>
    /// <typeparam name="TInnerEnumerator">The value-type enumerator of the inner sequence.</typeparam>
    /// <param name="outer">The first sequence to join.</param>
    /// <param name="inner">The sequence to join to the first sequence.</param>
    /// <param name="outerKeySelector">A function to extract the join key from each element of the first sequence.</param>
    /// <param name="innerKeySelector">A function to extract the join key from each element of the second sequence.</param>
    /// <param name="comparer">An optional <see cref="IEqualityComparer{T}"/> to hash and compare keys.</param>
    /// <returns>A sequence of <c>(Outer, Inner)</c> tuples representing the full outer join.</returns>
    public static VeloSequence<(TOuter? Outer, TInner? Inner),
        FullJoinSource<TOuter, TInner, TKey, (TOuter? Outer, TInner? Inner),
            TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>,
        FullJoinEnumerator<TOuter, TInner, TKey, (TOuter? Outer, TInner? Inner),
            TOuterEnumerator, TInnerSource, TInnerEnumerator>>
        FullJoin<TOuter, TInner, TKey, TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>(
            this VeloSequence<TOuter, TOuterSource, TOuterEnumerator> outer,
            VeloSequence<TInner, TInnerSource, TInnerEnumerator> inner,
            Func<TOuter, TKey> outerKeySelector,
            Func<TInner, TKey> innerKeySelector,
            IEqualityComparer<TKey>? comparer = null)
            where TOuterSource : struct, IVeloSource<TOuter, TOuterEnumerator>
            where TOuterEnumerator : struct, IVeloEnumerator<TOuter>
            where TInnerSource : struct, IVeloSource<TInner, TInnerEnumerator>
            where TInnerEnumerator : struct, IVeloEnumerator<TInner>
        => outer.FullJoin(inner, outerKeySelector, innerKeySelector,
            static (outerItem, innerItem) => (outerItem, innerItem), comparer);

    /// <summary>
    /// Correlates the elements of a sequence and an <see cref="IEnumerable{T}"/> based on matching keys, preserving unmatched elements from both sequences.
    /// </summary>
    /// <typeparam name="TOuter">The type of the elements of the first sequence.</typeparam>
    /// <typeparam name="TInner">The type of the elements of the second sequence.</typeparam>
    /// <typeparam name="TKey">The type of the keys returned by the key selector functions.</typeparam>
    /// <typeparam name="TResult">The type of the result elements.</typeparam>
    /// <typeparam name="TOuterSource">The value-type source of the outer sequence.</typeparam>
    /// <typeparam name="TOuterEnumerator">The value-type enumerator of the outer sequence.</typeparam>
    /// <param name="outer">The first sequence to join.</param>
    /// <param name="inner">The enumerable sequence to join to the first sequence.</param>
    /// <param name="outerKeySelector">A function to extract the join key from each element of the first sequence.</param>
    /// <param name="innerKeySelector">A function to extract the join key from each element of the second sequence.</param>
    /// <param name="resultSelector">A function to create a result element from matching or unmatched outer and inner elements.</param>
    /// <param name="comparer">An optional <see cref="IEqualityComparer{T}"/> to hash and compare keys.</param>
    /// <returns>A sequence containing the full outer join results.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="inner"/> is <see langword="null"/>.</exception>
    public static VeloSequence<TResult,
        FullJoinSource<TOuter, TInner, TKey, TResult,
            TOuterSource, TOuterEnumerator, EnumerableSource<TInner>, EnumerableEnumerator<TInner>>,
        FullJoinEnumerator<TOuter, TInner, TKey, TResult,
            TOuterEnumerator, EnumerableSource<TInner>, EnumerableEnumerator<TInner>>>
        FullJoin<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator>(
            this VeloSequence<TOuter, TOuterSource, TOuterEnumerator> outer,
            IEnumerable<TInner> inner,
            Func<TOuter, TKey> outerKeySelector,
            Func<TInner, TKey> innerKeySelector,
            Func<TOuter?, TInner?, TResult> resultSelector,
            IEqualityComparer<TKey>? comparer = null)
        where TOuterSource : struct, IVeloSource<TOuter, TOuterEnumerator>
        where TOuterEnumerator : struct, IVeloEnumerator<TOuter>
    {
        ArgumentNullException.ThrowIfNull(inner);

        return outer.FullJoin(inner.AsVelo(), outerKeySelector, innerKeySelector, resultSelector, comparer);
    }

    /// <summary>
    /// Correlates the elements of a sequence and an <see cref="IEnumerable{T}"/> based on matching keys, preserving unmatched elements from both sequences as tuples.
    /// </summary>
    /// <typeparam name="TOuter">The type of the elements of the first sequence.</typeparam>
    /// <typeparam name="TInner">The type of the elements of the second sequence.</typeparam>
    /// <typeparam name="TKey">The type of the keys returned by the key selector functions.</typeparam>
    /// <typeparam name="TOuterSource">The value-type source of the outer sequence.</typeparam>
    /// <typeparam name="TOuterEnumerator">The value-type enumerator of the outer sequence.</typeparam>
    /// <param name="outer">The first sequence to join.</param>
    /// <param name="inner">The enumerable sequence to join to the first sequence.</param>
    /// <param name="outerKeySelector">A function to extract the join key from each element of the first sequence.</param>
    /// <param name="innerKeySelector">A function to extract the join key from each element of the second sequence.</param>
    /// <param name="comparer">An optional <see cref="IEqualityComparer{T}"/> to hash and compare keys.</param>
    /// <returns>A sequence of <c>(Outer, Inner)</c> tuples representing the full outer join.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="inner"/> is <see langword="null"/>.</exception>
    public static VeloSequence<(TOuter? Outer, TInner? Inner),
        FullJoinSource<TOuter, TInner, TKey, (TOuter? Outer, TInner? Inner),
            TOuterSource, TOuterEnumerator, EnumerableSource<TInner>, EnumerableEnumerator<TInner>>,
        FullJoinEnumerator<TOuter, TInner, TKey, (TOuter? Outer, TInner? Inner),
            TOuterEnumerator, EnumerableSource<TInner>, EnumerableEnumerator<TInner>>>
        FullJoin<TOuter, TInner, TKey, TOuterSource, TOuterEnumerator>(
            this VeloSequence<TOuter, TOuterSource, TOuterEnumerator> outer,
            IEnumerable<TInner> inner,
            Func<TOuter, TKey> outerKeySelector,
            Func<TInner, TKey> innerKeySelector,
            IEqualityComparer<TKey>? comparer = null)
        where TOuterSource : struct, IVeloSource<TOuter, TOuterEnumerator>
        where TOuterEnumerator : struct, IVeloEnumerator<TOuter>
    {
        ArgumentNullException.ThrowIfNull(inner);

        return outer.FullJoin(inner.AsVelo(), outerKeySelector, innerKeySelector, comparer);
    }
}
