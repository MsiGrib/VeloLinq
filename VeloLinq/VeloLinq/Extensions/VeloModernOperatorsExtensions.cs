using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Operators;
using VeloLinq.Structures.Sources;

namespace VeloLinq.Extensions;

public static partial class VeloExtensions
{
    /// <summary>
    /// Returns a specified range of contiguous elements from a sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">The sequence to return elements from.</param>
    /// <param name="range">The range of elements to return, which may use indices from the start or end.</param>
    /// <returns>A sequence that contains the specified <paramref name="range"/> of elements from <paramref name="source"/>.</returns>
    public static VeloSequence<T, TakeRangeSource<T, TSource, TEnumerator>, TakeRangeEnumerator<T, TEnumerator>>
        Take<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, Range range)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new TakeRangeSource<T, TSource, TEnumerator>(source.Source, range));

    /// <summary>
    /// Produces a sequence of tuples with elements from three specified sequences.
    /// </summary>
    /// <typeparam name="TFirst">The type of the elements of the first input sequence.</typeparam>
    /// <typeparam name="TSecond">The type of the elements of the second input sequence.</typeparam>
    /// <typeparam name="TThird">The type of the elements of the third input sequence.</typeparam>
    /// <typeparam name="TFirstSource">The value-type source of the first sequence.</typeparam>
    /// <typeparam name="TFirstEnumerator">The value-type enumerator of the first sequence.</typeparam>
    /// <typeparam name="TSecondSource">The value-type source of the second sequence.</typeparam>
    /// <typeparam name="TSecondEnumerator">The value-type enumerator of the second sequence.</typeparam>
    /// <typeparam name="TThirdSource">The value-type source of the third sequence.</typeparam>
    /// <typeparam name="TThirdEnumerator">The value-type enumerator of the third sequence.</typeparam>
    /// <param name="first">The first sequence to merge.</param>
    /// <param name="second">The second sequence to merge.</param>
    /// <param name="third">The third sequence to merge.</param>
    /// <returns>A sequence of <c>(First, Second, Third)</c> tuples.</returns>
    public static VeloSequence<(TFirst First, TSecond Second, TThird Third),
        ZipThreeSource<TFirst, TSecond, TThird, (TFirst First, TSecond Second, TThird Third),
            TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator, TThirdSource, TThirdEnumerator>,
        ZipThreeEnumerator<TFirst, TSecond, TThird, (TFirst First, TSecond Second, TThird Third),
            TFirstEnumerator, TSecondEnumerator, TThirdEnumerator>>
        Zip<TFirst, TSecond, TThird, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator,
            TThirdSource, TThirdEnumerator>(
            this VeloSequence<TFirst, TFirstSource, TFirstEnumerator> first,
            VeloSequence<TSecond, TSecondSource, TSecondEnumerator> second,
            VeloSequence<TThird, TThirdSource, TThirdEnumerator> third)
        where TFirstSource : struct, IVeloSource<TFirst, TFirstEnumerator>
        where TFirstEnumerator : struct, IVeloEnumerator<TFirst>
        where TSecondSource : struct, IVeloSource<TSecond, TSecondEnumerator>
        where TSecondEnumerator : struct, IVeloEnumerator<TSecond>
        where TThirdSource : struct, IVeloSource<TThird, TThirdEnumerator>
        where TThirdEnumerator : struct, IVeloEnumerator<TThird>
    {
        static (TFirst First, TSecond Second, TThird Third) resultSelector(TFirst a, TSecond b, TThird c) => (a, b, c);

        return new(
            new ZipThreeSource
            <
                TFirst,
                TSecond,
                TThird,
                (TFirst First, TSecond Second, TThird Third),
                TFirstSource,
                TFirstEnumerator,
                TSecondSource,
                TSecondEnumerator,
                TThirdSource,
                TThirdEnumerator
            >
            (
                first.Source,
                second.Source,
                third.Source,
                resultSelector
            )
        );
    }

    /// <summary>
    /// Applies a specified function to the corresponding elements of three sequences, producing a sequence of the results.
    /// </summary>
    /// <typeparam name="TFirst">The type of the elements of the first input sequence.</typeparam>
    /// <typeparam name="TSecond">The type of the elements of the second input sequence.</typeparam>
    /// <typeparam name="TThird">The type of the elements of the third input sequence.</typeparam>
    /// <typeparam name="TResult">The type of the elements of the result sequence.</typeparam>
    /// <typeparam name="TFirstSource">The value-type source of the first sequence.</typeparam>
    /// <typeparam name="TFirstEnumerator">The value-type enumerator of the first sequence.</typeparam>
    /// <typeparam name="TSecondSource">The value-type source of the second sequence.</typeparam>
    /// <typeparam name="TSecondEnumerator">The value-type enumerator of the second sequence.</typeparam>
    /// <typeparam name="TThirdSource">The value-type source of the third sequence.</typeparam>
    /// <typeparam name="TThirdEnumerator">The value-type enumerator of the third sequence.</typeparam>
    /// <param name="first">The first sequence to merge.</param>
    /// <param name="second">The second sequence to merge.</param>
    /// <param name="third">The third sequence to merge.</param>
    /// <param name="resultSelector">A function that specifies how to merge the elements from the three sequences.</param>
    /// <returns>A sequence that contains merged elements of the three input sequences.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="resultSelector"/> is <see langword="null"/>.</exception>
    public static VeloSequence<TResult,
        ZipThreeSource<TFirst, TSecond, TThird, TResult,
            TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator, TThirdSource, TThirdEnumerator>,
        ZipThreeEnumerator<TFirst, TSecond, TThird, TResult,
            TFirstEnumerator, TSecondEnumerator, TThirdEnumerator>>
        Zip<TFirst, TSecond, TThird, TResult, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator,
            TThirdSource, TThirdEnumerator>(
            this VeloSequence<TFirst, TFirstSource, TFirstEnumerator> first,
            VeloSequence<TSecond, TSecondSource, TSecondEnumerator> second,
            VeloSequence<TThird, TThirdSource, TThirdEnumerator> third,
            Func<TFirst, TSecond, TThird, TResult> resultSelector)
        where TFirstSource : struct, IVeloSource<TFirst, TFirstEnumerator>
        where TFirstEnumerator : struct, IVeloEnumerator<TFirst>
        where TSecondSource : struct, IVeloSource<TSecond, TSecondEnumerator>
        where TSecondEnumerator : struct, IVeloEnumerator<TSecond>
        where TThirdSource : struct, IVeloSource<TThird, TThirdEnumerator>
        where TThirdEnumerator : struct, IVeloEnumerator<TThird>
    {
        ArgumentNullException.ThrowIfNull(resultSelector);

        return new(
            new ZipThreeSource
            <
                TFirst,
                TSecond,
                TThird,
                TResult,
                TFirstSource,
                TFirstEnumerator,
                TSecondSource,
                TSecondEnumerator,
                TThirdSource,
                TThirdEnumerator
            >
            (
                first.Source,
                second.Source,
                third.Source,
                resultSelector
            )
        );
    }

    /// <summary>
    /// Produces a sequence of tuples with elements from a sequence and two <see cref="IEnumerable{T}"/> sequences.
    /// </summary>
    /// <typeparam name="TFirst">The type of the elements of the first input sequence.</typeparam>
    /// <typeparam name="TSecond">The type of the elements of the second input sequence.</typeparam>
    /// <typeparam name="TThird">The type of the elements of the third input sequence.</typeparam>
    /// <typeparam name="TFirstSource">The value-type source of the first sequence.</typeparam>
    /// <typeparam name="TFirstEnumerator">The value-type enumerator of the first sequence.</typeparam>
    /// <param name="first">The first sequence to merge.</param>
    /// <param name="second">The second enumerable sequence to merge.</param>
    /// <param name="third">The third enumerable sequence to merge.</param>
    /// <returns>A sequence of <c>(First, Second, Third)</c> tuples.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="second"/> or <paramref name="third"/> is <see langword="null"/>.</exception>
    public static VeloSequence<(TFirst First, TSecond Second, TThird Third),
        ZipThreeSource<TFirst, TSecond, TThird, (TFirst First, TSecond Second, TThird Third),
            TFirstSource, TFirstEnumerator,
            EnumerableSource<TSecond>, EnumerableEnumerator<TSecond>,
            EnumerableSource<TThird>, EnumerableEnumerator<TThird>>,
        ZipThreeEnumerator<TFirst, TSecond, TThird, (TFirst First, TSecond Second, TThird Third),
            TFirstEnumerator, EnumerableEnumerator<TSecond>, EnumerableEnumerator<TThird>>>
        Zip<TFirst, TSecond, TThird, TFirstSource, TFirstEnumerator>(
            this VeloSequence<TFirst, TFirstSource, TFirstEnumerator> first,
            IEnumerable<TSecond> second,
            IEnumerable<TThird> third)
        where TFirstSource : struct, IVeloSource<TFirst, TFirstEnumerator>
        where TFirstEnumerator : struct, IVeloEnumerator<TFirst>
    {
        ArgumentNullException.ThrowIfNull(second);
        ArgumentNullException.ThrowIfNull(third);

        static (TFirst First, TSecond Second, TThird Third) resultSelector(TFirst a, TSecond b, TThird c) => (a, b, c);

        return new(
            new ZipThreeSource
            <
                TFirst,
                TSecond,
                TThird,
                (TFirst First, TSecond Second, TThird Third),
                TFirstSource,
                TFirstEnumerator,
                EnumerableSource<TSecond>,
                EnumerableEnumerator<TSecond>,
                EnumerableSource<TThird>,
                EnumerableEnumerator<TThird>
            >
            (
                first.Source,
                new EnumerableSource<TSecond>(second),
                new EnumerableSource<TThird>(third),
resultSelector
            )
        );
    }

    /// <summary>
    /// Applies a specified function to the corresponding elements of a sequence and two <see cref="IEnumerable{T}"/> sequences, producing a sequence of the results.
    /// </summary>
    /// <typeparam name="TFirst">The type of the elements of the first input sequence.</typeparam>
    /// <typeparam name="TSecond">The type of the elements of the second input sequence.</typeparam>
    /// <typeparam name="TThird">The type of the elements of the third input sequence.</typeparam>
    /// <typeparam name="TResult">The type of the elements of the result sequence.</typeparam>
    /// <typeparam name="TFirstSource">The value-type source of the first sequence.</typeparam>
    /// <typeparam name="TFirstEnumerator">The value-type enumerator of the first sequence.</typeparam>
    /// <param name="first">The first sequence to merge.</param>
    /// <param name="second">The second enumerable sequence to merge.</param>
    /// <param name="third">The third enumerable sequence to merge.</param>
    /// <param name="resultSelector">A function that specifies how to merge the elements from the three sequences.</param>
    /// <returns>A sequence that contains merged elements of the three input sequences.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="second"/>, <paramref name="third"/>, or <paramref name="resultSelector"/> is <see langword="null"/>.</exception>
    public static VeloSequence<TResult,
        ZipThreeSource<TFirst, TSecond, TThird, TResult,
            TFirstSource, TFirstEnumerator,
            EnumerableSource<TSecond>, EnumerableEnumerator<TSecond>,
            EnumerableSource<TThird>, EnumerableEnumerator<TThird>>,
        ZipThreeEnumerator<TFirst, TSecond, TThird, TResult,
            TFirstEnumerator, EnumerableEnumerator<TSecond>, EnumerableEnumerator<TThird>>>
        Zip<TFirst, TSecond, TThird, TResult, TFirstSource, TFirstEnumerator>(
            this VeloSequence<TFirst, TFirstSource, TFirstEnumerator> first,
            IEnumerable<TSecond> second,
            IEnumerable<TThird> third,
            Func<TFirst, TSecond, TThird, TResult> resultSelector)
        where TFirstSource : struct, IVeloSource<TFirst, TFirstEnumerator>
        where TFirstEnumerator : struct, IVeloEnumerator<TFirst>
    {
        ArgumentNullException.ThrowIfNull(second);
        ArgumentNullException.ThrowIfNull(third);
        ArgumentNullException.ThrowIfNull(resultSelector);

        return new(
            new ZipThreeSource
            <
            TFirst,
            TSecond,
            TThird,
            TResult,
            TFirstSource, TFirstEnumerator,
            EnumerableSource<TSecond>,
            EnumerableEnumerator<TSecond>,
            EnumerableSource<TThird>,
            EnumerableEnumerator<TThird>
            >
            (
                first.Source,
                new EnumerableSource<TSecond>(second),
                new EnumerableSource<TThird>(third),
                resultSelector
            )
        );
    }

    /// <summary>
    /// Correlates the elements of two sequences based on matching keys, preserving unmatched elements from the outer sequence.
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
    /// <param name="resultSelector">A function to create a result element from an outer element and a matching or default inner element.</param>
    /// <param name="comparer">An optional <see cref="IEqualityComparer{T}"/> to hash and compare keys.</param>
    /// <returns>A sequence containing the left outer join results.</returns>
    public static VeloSequence<TResult,
        OuterJoinSource<TOuter, TInner, TKey, TResult,
            TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>,
        OuterJoinEnumerator<TOuter, TInner, TKey, TResult,
            TOuterEnumerator, TInnerSource, TInnerEnumerator>>
        LeftJoin<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>(
            this VeloSequence<TOuter, TOuterSource, TOuterEnumerator> outer,
            VeloSequence<TInner, TInnerSource, TInnerEnumerator> inner,
            Func<TOuter, TKey> outerKeySelector,
            Func<TInner, TKey> innerKeySelector,
            Func<TOuter, TInner, TResult> resultSelector,
            IEqualityComparer<TKey>? comparer = null)
            where TOuterSource : struct, IVeloSource<TOuter, TOuterEnumerator>
            where TOuterEnumerator : struct, IVeloEnumerator<TOuter>
            where TInnerSource : struct, IVeloSource<TInner, TInnerEnumerator>
            where TInnerEnumerator : struct, IVeloEnumerator<TInner>
        => new(new OuterJoinSource<TOuter, TInner, TKey, TResult,
            TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>(
            outer.Source, inner.Source, outerKeySelector, innerKeySelector, resultSelector, comparer));

    /// <summary>
    /// Correlates the elements of two sequences based on matching keys, preserving unmatched elements from the inner sequence.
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
    /// <param name="resultSelector">A function to create a result element from a matching or default outer element and an inner element.</param>
    /// <param name="comparer">An optional <see cref="IEqualityComparer{T}"/> to hash and compare keys.</param>
    /// <returns>A sequence containing the right outer join results.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="resultSelector"/> is <see langword="null"/>.</exception>
    public static VeloSequence<TResult,
        OuterJoinSource<TInner, TOuter, TKey, TResult,
            TInnerSource, TInnerEnumerator, TOuterSource, TOuterEnumerator>,
        OuterJoinEnumerator<TInner, TOuter, TKey, TResult,
            TInnerEnumerator, TOuterSource, TOuterEnumerator>>
        RightJoin<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>(
            this VeloSequence<TOuter, TOuterSource, TOuterEnumerator> outer,
            VeloSequence<TInner, TInnerSource, TInnerEnumerator> inner,
            Func<TOuter, TKey> outerKeySelector,
            Func<TInner, TKey> innerKeySelector,
            Func<TOuter, TInner, TResult> resultSelector,
            IEqualityComparer<TKey>? comparer = null)
        where TOuterSource : struct, IVeloSource<TOuter, TOuterEnumerator>
        where TOuterEnumerator : struct, IVeloEnumerator<TOuter>
        where TInnerSource : struct, IVeloSource<TInner, TInnerEnumerator>
        where TInnerEnumerator : struct, IVeloEnumerator<TInner>
    {
        ArgumentNullException.ThrowIfNull(resultSelector);

        return new(
            new OuterJoinSource
            <
                TInner,
                TOuter,
                TKey,
                TResult,
                TInnerSource,
                TInnerEnumerator,
                TOuterSource,
                TOuterEnumerator
            >
            (
                inner.Source,
                outer.Source,
                innerKeySelector,
                outerKeySelector,
                (innerItem, outerItem) => resultSelector(outerItem, innerItem),
                comparer
            )
        );
    }

    /// <summary>
    /// Correlates the elements of a sequence and an <see cref="IEnumerable{T}"/> based on matching keys, preserving unmatched elements from the outer sequence.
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
    /// <param name="resultSelector">A function to create a result element from an outer element and a matching or default inner element.</param>
    /// <param name="comparer">An optional <see cref="IEqualityComparer{T}"/> to hash and compare keys.</param>
    /// <returns>A sequence containing the left outer join results.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="inner"/> is <see langword="null"/>.</exception>
    public static VeloSequence<TResult,
        OuterJoinSource<TOuter, TInner, TKey, TResult,
            TOuterSource, TOuterEnumerator, EnumerableSource<TInner>, EnumerableEnumerator<TInner>>,
        OuterJoinEnumerator<TOuter, TInner, TKey, TResult,
            TOuterEnumerator, EnumerableSource<TInner>, EnumerableEnumerator<TInner>>>
        LeftJoin<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator>(
            this VeloSequence<TOuter, TOuterSource, TOuterEnumerator> outer,
            IEnumerable<TInner> inner,
            Func<TOuter, TKey> outerKeySelector,
            Func<TInner, TKey> innerKeySelector,
            Func<TOuter, TInner, TResult> resultSelector,
            IEqualityComparer<TKey>? comparer = null)
        where TOuterSource : struct, IVeloSource<TOuter, TOuterEnumerator>
        where TOuterEnumerator : struct, IVeloEnumerator<TOuter>
    {
        ArgumentNullException.ThrowIfNull(inner);

        return outer.LeftJoin(inner.AsVelo(), outerKeySelector, innerKeySelector, resultSelector, comparer);
    }

    /// <summary>
    /// Correlates the elements of a sequence and an <see cref="IEnumerable{T}"/> based on matching keys, preserving unmatched elements from the inner sequence.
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
    /// <param name="resultSelector">A function to create a result element from a matching or default outer element and an inner element.</param>
    /// <param name="comparer">An optional <see cref="IEqualityComparer{T}"/> to hash and compare keys.</param>
    /// <returns>A sequence containing the right outer join results.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="inner"/> is <see langword="null"/>.</exception>
    public static VeloSequence<TResult,
        OuterJoinSource<TInner, TOuter, TKey, TResult,
            EnumerableSource<TInner>, EnumerableEnumerator<TInner>, TOuterSource, TOuterEnumerator>,
        OuterJoinEnumerator<TInner, TOuter, TKey, TResult,
            EnumerableEnumerator<TInner>, TOuterSource, TOuterEnumerator>>
        RightJoin<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator>(
            this VeloSequence<TOuter, TOuterSource, TOuterEnumerator> outer,
            IEnumerable<TInner> inner,
            Func<TOuter, TKey> outerKeySelector,
            Func<TInner, TKey> innerKeySelector,
            Func<TOuter, TInner, TResult> resultSelector,
            IEqualityComparer<TKey>? comparer = null)
        where TOuterSource : struct, IVeloSource<TOuter, TOuterEnumerator>
        where TOuterEnumerator : struct, IVeloEnumerator<TOuter>
    {
        ArgumentNullException.ThrowIfNull(inner);

        return outer.RightJoin(inner.AsVelo(), outerKeySelector, innerKeySelector, resultSelector, comparer);
    }

    /// <summary>
    /// Correlates the elements of two sequences based on matching keys, preserving unmatched elements from the outer sequence as tuples.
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
    /// <returns>A sequence of <c>(Outer, Inner)</c> tuples representing the left outer join.</returns>
    public static VeloSequence<(TOuter Outer, TInner? Inner),
        OuterJoinSource<TOuter, TInner, TKey, (TOuter Outer, TInner? Inner), TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>,
        OuterJoinEnumerator<TOuter, TInner, TKey, (TOuter Outer, TInner? Inner), TOuterEnumerator, TInnerSource, TInnerEnumerator>>
        LeftJoin<TOuter, TInner, TKey, TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>(
            this VeloSequence<TOuter, TOuterSource, TOuterEnumerator> outer,
            VeloSequence<TInner, TInnerSource, TInnerEnumerator> inner,
            Func<TOuter, TKey> outerKeySelector,
            Func<TInner, TKey> innerKeySelector,
            IEqualityComparer<TKey>? comparer = null)
            where TOuterSource : struct, IVeloSource<TOuter, TOuterEnumerator>
            where TOuterEnumerator : struct, IVeloEnumerator<TOuter>
            where TInnerSource : struct, IVeloSource<TInner, TInnerEnumerator>
            where TInnerEnumerator : struct, IVeloEnumerator<TInner>
        => outer.LeftJoin(inner, outerKeySelector, innerKeySelector,
            static (outerItem, innerItem) => (outerItem, (TInner?)innerItem), comparer);

    /// <summary>
    /// Correlates the elements of a sequence and an <see cref="IEnumerable{T}"/> based on matching keys, preserving unmatched elements from the outer sequence as tuples.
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
    /// <returns>A sequence of <c>(Outer, Inner)</c> tuples representing the left outer join.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="inner"/> is <see langword="null"/>.</exception>
    public static VeloSequence<(TOuter Outer, TInner? Inner),
        OuterJoinSource<TOuter, TInner, TKey, (TOuter Outer, TInner? Inner), TOuterSource, TOuterEnumerator, EnumerableSource<TInner>, EnumerableEnumerator<TInner>>,
        OuterJoinEnumerator<TOuter, TInner, TKey, (TOuter Outer, TInner? Inner), TOuterEnumerator, EnumerableSource<TInner>, EnumerableEnumerator<TInner>>>
        LeftJoin<TOuter, TInner, TKey, TOuterSource, TOuterEnumerator>(
            this VeloSequence<TOuter, TOuterSource, TOuterEnumerator> outer,
            IEnumerable<TInner> inner,
            Func<TOuter, TKey> outerKeySelector,
            Func<TInner, TKey> innerKeySelector,
            IEqualityComparer<TKey>? comparer = null)
        where TOuterSource : struct, IVeloSource<TOuter, TOuterEnumerator>
        where TOuterEnumerator : struct, IVeloEnumerator<TOuter>
    {
        ArgumentNullException.ThrowIfNull(inner);

        return outer.LeftJoin(inner.AsVelo(), outerKeySelector, innerKeySelector, comparer);
    }

    /// <summary>
    /// Correlates the elements of two sequences based on matching keys, preserving unmatched elements from the inner sequence as tuples.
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
    /// <returns>A sequence of <c>(Outer, Inner)</c> tuples representing the right outer join.</returns>
    public static VeloSequence<(TOuter? Outer, TInner Inner),
        OuterJoinSource<TInner, TOuter, TKey, (TOuter? Outer, TInner Inner), TInnerSource, TInnerEnumerator, TOuterSource, TOuterEnumerator>,
        OuterJoinEnumerator<TInner, TOuter, TKey, (TOuter? Outer, TInner Inner), TInnerEnumerator, TOuterSource, TOuterEnumerator>>
        RightJoin<TOuter, TInner, TKey, TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>(
            this VeloSequence<TOuter, TOuterSource, TOuterEnumerator> outer,
            VeloSequence<TInner, TInnerSource, TInnerEnumerator> inner,
            Func<TOuter, TKey> outerKeySelector,
            Func<TInner, TKey> innerKeySelector,
            IEqualityComparer<TKey>? comparer = null)
            where TOuterSource : struct, IVeloSource<TOuter, TOuterEnumerator>
            where TOuterEnumerator : struct, IVeloEnumerator<TOuter>
            where TInnerSource : struct, IVeloSource<TInner, TInnerEnumerator>
            where TInnerEnumerator : struct, IVeloEnumerator<TInner>
        => outer.RightJoin(inner, outerKeySelector, innerKeySelector,
            static (outerItem, innerItem) => ((TOuter?)outerItem, innerItem), comparer);

    /// <summary>
    /// Correlates the elements of a sequence and an <see cref="IEnumerable{T}"/> based on matching keys, preserving unmatched elements from the inner sequence as tuples.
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
    /// <returns>A sequence of <c>(Outer, Inner)</c> tuples representing the right outer join.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="inner"/> is <see langword="null"/>.</exception>
    public static VeloSequence<(TOuter? Outer, TInner Inner),
        OuterJoinSource<TInner, TOuter, TKey, (TOuter? Outer, TInner Inner), EnumerableSource<TInner>, EnumerableEnumerator<TInner>, TOuterSource, TOuterEnumerator>,
        OuterJoinEnumerator<TInner, TOuter, TKey, (TOuter? Outer, TInner Inner), EnumerableEnumerator<TInner>, TOuterSource, TOuterEnumerator>>
        RightJoin<TOuter, TInner, TKey, TOuterSource, TOuterEnumerator>(
            this VeloSequence<TOuter, TOuterSource, TOuterEnumerator> outer,
            IEnumerable<TInner> inner,
            Func<TOuter, TKey> outerKeySelector,
            Func<TInner, TKey> innerKeySelector,
            IEqualityComparer<TKey>? comparer = null)
        where TOuterSource : struct, IVeloSource<TOuter, TOuterEnumerator>
        where TOuterEnumerator : struct, IVeloEnumerator<TOuter>
    {
        ArgumentNullException.ThrowIfNull(inner);

        return outer.RightJoin(inner.AsVelo(), outerKeySelector, innerKeySelector, comparer);
    }
}
