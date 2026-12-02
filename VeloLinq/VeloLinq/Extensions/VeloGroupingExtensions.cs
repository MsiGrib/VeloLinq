using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Operators;
using VeloLinq.Structures.Sources;

namespace VeloLinq.Extensions;

public static partial class VeloExtensions
{
    /// <summary>
    /// Groups the elements of a sequence according to a specified key selector function.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TKey">The type of the key returned by <paramref name="keySelector"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence whose elements to group.</param>
    /// <param name="keySelector">A function to extract the key for each element.</param>
    /// <param name="comparer">An optional <see cref="IEqualityComparer{T}"/> to compare keys.</param>
    /// <returns>A sequence of <see cref="IGrouping{TKey, TElement}"/> objects, each containing a key and its associated elements.</returns>
    /// <example>
    /// <code>
    /// var groups = new[] { "cat", "car", "dog" }.AsVelo().GroupBy(s =&gt; s[0]).ToArray();
    /// </code>
    /// </example>
    public static VeloSequence<IGrouping<TKey, T>, GroupBySource<T, TKey, T, TSource, TEnumerator>, GroupByEnumerator<T, TKey, T, TEnumerator>>
        GroupBy<T, TKey, TSource, TEnumerator>(
            this VeloSequence<T, TSource, TEnumerator> source,
            Func<T, TKey> keySelector,
            IEqualityComparer<TKey>? comparer = null)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new GroupBySource<T, TKey, T, TSource, TEnumerator>(source.Source, keySelector, static item => item, comparer));

    /// <summary>
    /// Groups the elements of a sequence according to a specified key selector function and projects the elements for each group.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TKey">The type of the key returned by <paramref name="keySelector"/>.</typeparam>
    /// <typeparam name="TElement">The type of the elements in each <see cref="IGrouping{TKey, TElement}"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence whose elements to group.</param>
    /// <param name="keySelector">A function to extract the key for each element.</param>
    /// <param name="elementSelector">A function to map each source element to an element in an <see cref="IGrouping{TKey, TElement}"/>.</param>
    /// <param name="comparer">An optional <see cref="IEqualityComparer{T}"/> to compare keys.</param>
    /// <returns>A sequence of <see cref="IGrouping{TKey, TElement}"/> objects containing projected elements for each key.</returns>
    public static VeloSequence<IGrouping<TKey, TElement>, GroupBySource<T, TKey, TElement, TSource, TEnumerator>, GroupByEnumerator<T, TKey, TElement, TEnumerator>>
        GroupBy<T, TKey, TElement, TSource, TEnumerator>(
            this VeloSequence<T, TSource, TEnumerator> source,
            Func<T, TKey> keySelector,
            Func<T, TElement> elementSelector,
            IEqualityComparer<TKey>? comparer = null)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new GroupBySource<T, TKey, TElement, TSource, TEnumerator>(source.Source, keySelector, elementSelector, comparer));

    /// <summary>
    /// Groups the elements of a sequence according to a specified key selector function and creates a result value from each group and its key.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TKey">The type of the key returned by <paramref name="keySelector"/>.</typeparam>
    /// <typeparam name="TResult">The type of the result value returned by <paramref name="resultSelector"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence whose elements to group.</param>
    /// <param name="keySelector">A function to extract the key for each element.</param>
    /// <param name="resultSelector">A function to create a result value from each group and its key.</param>
    /// <param name="comparer">An optional <see cref="IEqualityComparer{T}"/> to compare keys.</param>
    /// <returns>A sequence of elements of type <typeparamref name="TResult"/> where each element represents a projection over a group and its key.</returns>
    public static VeloSequence<TResult,
        GroupByResultSource<T, TKey, T, TResult, TSource, TEnumerator>,
        GroupByResultEnumerator<T, TKey, T, TResult, TEnumerator>>
        GroupBy<T, TKey, TResult, TSource, TEnumerator>(
            this VeloSequence<T, TSource, TEnumerator> source,
            Func<T, TKey> keySelector,
            Func<TKey, IEnumerable<T>, TResult> resultSelector,
            IEqualityComparer<TKey>? comparer = null)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new GroupByResultSource<T, TKey, T, TResult, TSource, TEnumerator>(source.Source, keySelector, static item => item, resultSelector, comparer));

    /// <summary>
    /// Groups the elements of a sequence according to a specified key selector function, projects each element, and creates a result value from each group and its key.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TKey">The type of the key returned by <paramref name="keySelector"/>.</typeparam>
    /// <typeparam name="TElement">The type of the elements in each group.</typeparam>
    /// <typeparam name="TResult">The type of the result value returned by <paramref name="resultSelector"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence whose elements to group.</param>
    /// <param name="keySelector">A function to extract the key for each element.</param>
    /// <param name="elementSelector">A function to map each source element to a group element.</param>
    /// <param name="resultSelector">A function to create a result value from each group and its key.</param>
    /// <param name="comparer">An optional <see cref="IEqualityComparer{T}"/> to compare keys.</param>
    /// <returns>A sequence of elements of type <typeparamref name="TResult"/> where each element represents a projection over a group and its key.</returns>
    public static VeloSequence<TResult,
        GroupByResultSource<T, TKey, TElement, TResult, TSource, TEnumerator>,
        GroupByResultEnumerator<T, TKey, TElement, TResult, TEnumerator>>
        GroupBy<T, TKey, TElement, TResult, TSource, TEnumerator>(
            this VeloSequence<T, TSource, TEnumerator> source,
            Func<T, TKey> keySelector,
            Func<T, TElement> elementSelector,
            Func<TKey, IEnumerable<TElement>, TResult> resultSelector,
            IEqualityComparer<TKey>? comparer = null)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new GroupByResultSource<T, TKey, TElement, TResult, TSource, TEnumerator>(
            source.Source, keySelector, elementSelector, resultSelector, comparer));

    /// <summary>
    /// Creates an <see cref="ILookup{TKey, TElement}"/> from a sequence according to a specified key selector function.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TKey">The type of the key returned by <paramref name="keySelector"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">The sequence to create an <see cref="ILookup{TKey, TElement}"/> from.</param>
    /// <param name="keySelector">A function to extract a key from each element.</param>
    /// <param name="comparer">An optional <see cref="IEqualityComparer{T}"/> to compare keys.</param>
    /// <returns>An <see cref="ILookup{TKey, TElement}"/> that contains keys and values.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="keySelector"/> is <see langword="null"/>.</exception>
    public static ILookup<TKey, T> ToLookup<T, TKey, TSource, TEnumerator>(
            this VeloSequence<T, TSource, TEnumerator> source,
            Func<T, TKey> keySelector,
            IEqualityComparer<TKey>? comparer = null)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.ToLookup(keySelector, static item => item, comparer);

    /// <summary>
    /// Creates an <see cref="ILookup{TKey, TElement}"/> from a sequence according to specified key and element selector functions.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TKey">The type of the key returned by <paramref name="keySelector"/>.</typeparam>
    /// <typeparam name="TElement">The type of the value returned by <paramref name="elementSelector"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">The sequence to create an <see cref="ILookup{TKey, TElement}"/> from.</param>
    /// <param name="keySelector">A function to extract a key from each element.</param>
    /// <param name="elementSelector">A transform function to produce a result element value from each element.</param>
    /// <param name="comparer">An optional <see cref="IEqualityComparer{T}"/> to compare keys.</param>
    /// <returns>An <see cref="ILookup{TKey, TElement}"/> that contains keys and projected values.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="keySelector"/> or <paramref name="elementSelector"/> is <see langword="null"/>.</exception>
    public static ILookup<TKey, TElement> ToLookup<T, TKey, TElement, TSource, TEnumerator>(
        this VeloSequence<T, TSource, TEnumerator> source,
        Func<T, TKey> keySelector,
        Func<T, TElement> elementSelector,
        IEqualityComparer<TKey>? comparer = null)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        ArgumentNullException.ThrowIfNull(keySelector);
        ArgumentNullException.ThrowIfNull(elementSelector);
        LookupCache<TKey, TElement> lookup = new(comparer);
        TEnumerator enumerator = source.GetEnumerator();

        try
        {
            while (enumerator.MoveNext())
            {
                T item = enumerator.Current;
                lookup.Add(keySelector(item), elementSelector(item));
            }
        }
        finally
        {
            enumerator.Dispose();
        }

        return new VeloLookup<TKey, TElement>(lookup);
    }

    /// <summary>
    /// Correlates the elements of two sequences based on matching keys.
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
    /// <param name="resultSelector">A function to create a result element from two matching elements.</param>
    /// <param name="comparer">An optional <see cref="IEqualityComparer{T}"/> to hash and compare keys.</param>
    /// <returns>A sequence that has elements of type <typeparamref name="TResult"/> obtained by performing an inner join on two sequences.</returns>
    /// <example>
    /// <code>
    /// var joined = outer.AsVelo().Join(inner.AsVelo(), o =&gt; o.Id, i =&gt; i.Id, (o, i) =&gt; (o, i));
    /// </code>
    /// </example>
    public static VeloSequence<TResult,
        JoinSource<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>,
        JoinEnumerator<TOuter, TInner, TKey, TResult, TOuterEnumerator, TInnerSource, TInnerEnumerator>>
        Join<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>(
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
        => new(new JoinSource<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>(
            outer.Source, inner.Source, outerKeySelector, innerKeySelector, resultSelector, comparer));

    /// <summary>
    /// Correlates the elements of a sequence and an <see cref="IEnumerable{T}"/> based on matching keys.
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
    /// <param name="resultSelector">A function to create a result element from two matching elements.</param>
    /// <param name="comparer">An optional <see cref="IEqualityComparer{T}"/> to hash and compare keys.</param>
    /// <returns>A sequence that has elements of type <typeparamref name="TResult"/> obtained by performing an inner join on two sequences.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="inner"/> is <see langword="null"/>.</exception>
    public static VeloSequence<TResult,
        JoinSource<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator, EnumerableSource<TInner>, EnumerableEnumerator<TInner>>,
        JoinEnumerator<TOuter, TInner, TKey, TResult, TOuterEnumerator, EnumerableSource<TInner>, EnumerableEnumerator<TInner>>>
        Join<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator>(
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

        return outer.Join(inner.AsVelo(), outerKeySelector, innerKeySelector, resultSelector, comparer);
    }

    /// <summary>
    /// Correlates the elements of two sequences based on matching keys and returns matching pairs as tuples.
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
    /// <returns>A sequence of <c>(Outer, Inner)</c> tuples obtained by performing an inner join on two sequences.</returns>
    public static VeloSequence<(TOuter Outer, TInner Inner),
        JoinSource<TOuter, TInner, TKey, (TOuter Outer, TInner Inner), TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>,
        JoinEnumerator<TOuter, TInner, TKey, (TOuter Outer, TInner Inner), TOuterEnumerator, TInnerSource, TInnerEnumerator>>
        Join<TOuter, TInner, TKey, TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>(
            this VeloSequence<TOuter, TOuterSource, TOuterEnumerator> outer,
            VeloSequence<TInner, TInnerSource, TInnerEnumerator> inner,
            Func<TOuter, TKey> outerKeySelector,
            Func<TInner, TKey> innerKeySelector,
            IEqualityComparer<TKey>? comparer = null)
            where TOuterSource : struct, IVeloSource<TOuter, TOuterEnumerator>
            where TOuterEnumerator : struct, IVeloEnumerator<TOuter>
            where TInnerSource : struct, IVeloSource<TInner, TInnerEnumerator>
            where TInnerEnumerator : struct, IVeloEnumerator<TInner>
        => outer.Join(inner, outerKeySelector, innerKeySelector,
            static (outerItem, innerItem) => (outerItem, innerItem), comparer);

    /// <summary>
    /// Correlates the elements of a sequence and an <see cref="IEnumerable{T}"/> based on matching keys and returns matching pairs as tuples.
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
    /// <returns>A sequence of <c>(Outer, Inner)</c> tuples obtained by performing an inner join on two sequences.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="inner"/> is <see langword="null"/>.</exception>
    public static VeloSequence<(TOuter Outer, TInner Inner),
        JoinSource<TOuter, TInner, TKey, (TOuter Outer, TInner Inner), TOuterSource, TOuterEnumerator, EnumerableSource<TInner>, EnumerableEnumerator<TInner>>,
        JoinEnumerator<TOuter, TInner, TKey, (TOuter Outer, TInner Inner), TOuterEnumerator, EnumerableSource<TInner>, EnumerableEnumerator<TInner>>>
        Join<TOuter, TInner, TKey, TOuterSource, TOuterEnumerator>(
            this VeloSequence<TOuter, TOuterSource, TOuterEnumerator> outer,
            IEnumerable<TInner> inner,
            Func<TOuter, TKey> outerKeySelector,
            Func<TInner, TKey> innerKeySelector,
            IEqualityComparer<TKey>? comparer = null)
        where TOuterSource : struct, IVeloSource<TOuter, TOuterEnumerator>
        where TOuterEnumerator : struct, IVeloEnumerator<TOuter>
    {
        ArgumentNullException.ThrowIfNull(inner);

        return outer.Join(inner.AsVelo(), outerKeySelector, innerKeySelector, comparer);
    }

    /// <summary>
    /// Correlates the elements of two sequences based on key equality and groups the results.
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
    /// <param name="resultSelector">A function to create a result element from an element from the first sequence and a collection of matching elements from the second sequence.</param>
    /// <param name="comparer">An optional <see cref="IEqualityComparer{T}"/> to hash and compare keys.</param>
    /// <returns>A sequence that contains elements of type <typeparamref name="TResult"/> obtained by performing a grouped join on two sequences.</returns>
    public static VeloSequence<TResult,
        GroupJoinSource<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>,
        GroupJoinEnumerator<TOuter, TInner, TKey, TResult, TOuterEnumerator, TInnerSource, TInnerEnumerator>>
        GroupJoin<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>(
            this VeloSequence<TOuter, TOuterSource, TOuterEnumerator> outer,
            VeloSequence<TInner, TInnerSource, TInnerEnumerator> inner,
            Func<TOuter, TKey> outerKeySelector,
            Func<TInner, TKey> innerKeySelector,
            Func<TOuter, IEnumerable<TInner>, TResult> resultSelector,
            IEqualityComparer<TKey>? comparer = null)
            where TOuterSource : struct, IVeloSource<TOuter, TOuterEnumerator>
            where TOuterEnumerator : struct, IVeloEnumerator<TOuter>
            where TInnerSource : struct, IVeloSource<TInner, TInnerEnumerator>
            where TInnerEnumerator : struct, IVeloEnumerator<TInner>
        => new(new GroupJoinSource<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>(
            outer.Source, inner.Source, outerKeySelector, innerKeySelector, resultSelector, comparer));

    /// <summary>
    /// Correlates the elements of a sequence and an <see cref="IEnumerable{T}"/> based on key equality and groups the results.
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
    /// <param name="resultSelector">A function to create a result element from an element from the first sequence and a collection of matching elements from the second sequence.</param>
    /// <param name="comparer">An optional <see cref="IEqualityComparer{T}"/> to hash and compare keys.</param>
    /// <returns>A sequence that contains elements of type <typeparamref name="TResult"/> obtained by performing a grouped join on two sequences.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="inner"/> is <see langword="null"/>.</exception>
    public static VeloSequence<TResult,
        GroupJoinSource<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator, EnumerableSource<TInner>, EnumerableEnumerator<TInner>>,
        GroupJoinEnumerator<TOuter, TInner, TKey, TResult, TOuterEnumerator, EnumerableSource<TInner>, EnumerableEnumerator<TInner>>>
        GroupJoin<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator>(
            this VeloSequence<TOuter, TOuterSource, TOuterEnumerator> outer,
            IEnumerable<TInner> inner,
            Func<TOuter, TKey> outerKeySelector,
            Func<TInner, TKey> innerKeySelector,
            Func<TOuter, IEnumerable<TInner>, TResult> resultSelector,
            IEqualityComparer<TKey>? comparer = null)
        where TOuterSource : struct, IVeloSource<TOuter, TOuterEnumerator>
        where TOuterEnumerator : struct, IVeloEnumerator<TOuter>
    {
        ArgumentNullException.ThrowIfNull(inner);

        return outer.GroupJoin(inner.AsVelo(), outerKeySelector, innerKeySelector, resultSelector, comparer);
    }

    /// <summary>
    /// Correlates the elements of two sequences based on key equality and groups the results as <see cref="IGrouping{TKey, TElement}"/> instances.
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
    /// <returns>A sequence of <see cref="IGrouping{TKey, TElement}"/> objects pairing each outer element with its matching inner elements.</returns>
    public static VeloSequence<IGrouping<TOuter, TInner>,
        GroupJoinSource<TOuter, TInner, TKey, IGrouping<TOuter, TInner>, TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>,
        GroupJoinEnumerator<TOuter, TInner, TKey, IGrouping<TOuter, TInner>, TOuterEnumerator, TInnerSource, TInnerEnumerator>>
        GroupJoin<TOuter, TInner, TKey, TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>(
            this VeloSequence<TOuter, TOuterSource, TOuterEnumerator> outer,
            VeloSequence<TInner, TInnerSource, TInnerEnumerator> inner,
            Func<TOuter, TKey> outerKeySelector,
            Func<TInner, TKey> innerKeySelector,
            IEqualityComparer<TKey>? comparer = null)
            where TOuterSource : struct, IVeloSource<TOuter, TOuterEnumerator>
            where TOuterEnumerator : struct, IVeloEnumerator<TOuter>
            where TInnerSource : struct, IVeloSource<TInner, TInnerEnumerator>
            where TInnerEnumerator : struct, IVeloEnumerator<TInner>
        => outer.GroupJoin(inner, outerKeySelector, innerKeySelector,
            static (outerItem, group) => (IGrouping<TOuter, TInner>)new VeloGroupJoinGrouping<TOuter, TInner>(outerItem, group), comparer);

    /// <summary>
    /// Correlates the elements of a <see cref="VeloSequence{T, TSource, TEnumerator}"/> and an <see cref="IEnumerable{T}"/>
    /// based on matching keys and groups the matching inner elements into <see cref="IGrouping{TKey, TElement}"/> instances keyed by the outer element.
    /// </summary>
    /// <typeparam name="TOuter">The type of elements in the outer sequence.</typeparam>
    /// <typeparam name="TInner">The type of elements in the inner sequence.</typeparam>
    /// <typeparam name="TKey">The type of keys returned by the key selector functions.</typeparam>
    /// <typeparam name="TOuterSource">The concrete source type of the outer sequence.</typeparam>
    /// <typeparam name="TOuterEnumerator">The concrete enumerator type of the outer sequence.</typeparam>
    /// <param name="outer">The first (outer) sequence to join.</param>
    /// <param name="inner">The second (inner) sequence to join with the outer sequence.</param>
    /// <param name="outerKeySelector">A function to extract the join key from each outer element.</param>
    /// <param name="innerKeySelector">A function to extract the join key from each inner element.</param>
    /// <param name="comparer">An optional <see cref="IEqualityComparer{T}"/> to hash and compare keys.</param>
    /// <returns>A sequence of <see cref="IGrouping{TKey, TElement}"/> results pairing each outer element with its matching inner elements.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/>, <paramref name="outerKeySelector"/>, or <paramref name="innerKeySelector"/> is <see langword="null"/>.</exception>
    public static VeloSequence<IGrouping<TOuter, TInner>,
        GroupJoinSource<TOuter, TInner, TKey, IGrouping<TOuter, TInner>, TOuterSource, TOuterEnumerator, EnumerableSource<TInner>, EnumerableEnumerator<TInner>>,
        GroupJoinEnumerator<TOuter, TInner, TKey, IGrouping<TOuter, TInner>, TOuterEnumerator, EnumerableSource<TInner>, EnumerableEnumerator<TInner>>>
        GroupJoin<TOuter, TInner, TKey, TOuterSource, TOuterEnumerator>(
            this VeloSequence<TOuter, TOuterSource, TOuterEnumerator> outer,
            IEnumerable<TInner> inner,
            Func<TOuter, TKey> outerKeySelector,
            Func<TInner, TKey> innerKeySelector,
            IEqualityComparer<TKey>? comparer = null)
        where TOuterSource : struct, IVeloSource<TOuter, TOuterEnumerator>
        where TOuterEnumerator : struct, IVeloEnumerator<TOuter>
    {
        ArgumentNullException.ThrowIfNull(inner);

        return outer.GroupJoin(inner.AsVelo(), outerKeySelector, innerKeySelector, comparer);
    }
}
