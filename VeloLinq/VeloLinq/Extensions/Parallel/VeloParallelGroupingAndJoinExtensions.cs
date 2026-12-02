using VeloLinq.Interfaces;
using VeloLinq.Structures.Parallel.Abstractions;
using VeloLinq.Structures.Parallel.Operators;
using VeloLinq.Structures.Parallel.Sources;

namespace VeloLinq.Extensions;

public static partial class VeloParallelExtensions
{
    /// <summary>
    /// Groups the elements of a parallel sequence according to a specified key selector function.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TKey">The type of the key returned by <paramref name="keySelector"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence whose elements to group.</param>
    /// <param name="keySelector">A function to extract the key for each element.</param>
    /// <returns>A parallel sequence of <see cref="IGrouping{TKey, TElement}"/> objects, each containing a key and its grouped elements.</returns>
    /// <example>
    /// <code>
    /// var groups = items.AsVeloParallel().GroupBy(x =&gt; x.Category).ToArray();
    /// </code>
    /// </example>
    public static VeloParallelSequence<IGrouping<TKey, T>,
        ParallelGroupBySource<T, TKey, T, TSource, TEnumerator>,
        ParallelArrayEnumerator<IGrouping<TKey, T>>>
        GroupBy<T, TKey, TSource, TEnumerator>(
            this VeloParallelSequence<T, TSource, TEnumerator> source,
            Func<T, TKey> keySelector)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.GroupBy(keySelector, (IEqualityComparer<TKey>?)null);

    /// <summary>
    /// Groups the elements of a parallel sequence according to a specified key selector function and compares keys using a specified comparer.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TKey">The type of the key returned by <paramref name="keySelector"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence whose elements to group.</param>
    /// <param name="keySelector">A function to extract the key for each element.</param>
    /// <param name="comparer">An <see cref="IEqualityComparer{T}"/> to compare keys, or <see langword="null"/> to use the default comparer.</param>
    /// <returns>A parallel sequence of <see cref="IGrouping{TKey, TElement}"/> objects, each containing a key and its grouped elements.</returns>
    public static VeloParallelSequence<IGrouping<TKey, T>,
        ParallelGroupBySource<T, TKey, T, TSource, TEnumerator>,
        ParallelArrayEnumerator<IGrouping<TKey, T>>>
        GroupBy<T, TKey, TSource, TEnumerator>(
            this VeloParallelSequence<T, TSource, TEnumerator> source,
            Func<T, TKey> keySelector,
            IEqualityComparer<TKey>? comparer)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new ParallelGroupBySource<T, TKey, T, TSource, TEnumerator>(
            source.Source, keySelector, static item => item, comparer, source.Options), source.Options);

    /// <summary>
    /// Groups the elements of a parallel sequence according to a specified key selector function and projects the elements for each group.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TKey">The type of the key returned by <paramref name="keySelector"/>.</typeparam>
    /// <typeparam name="TElement">The type of the elements in each <see cref="IGrouping{TKey, TElement}"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence whose elements to group.</param>
    /// <param name="keySelector">A function to extract the key for each element.</param>
    /// <param name="elementSelector">A function to map each source element to an element in an <see cref="IGrouping{TKey, TElement}"/>.</param>
    /// <returns>A parallel sequence of <see cref="IGrouping{TKey, TElement}"/> objects containing projected elements.</returns>
    public static VeloParallelSequence<IGrouping<TKey, TElement>,
        ParallelGroupBySource<T, TKey, TElement, TSource, TEnumerator>,
        ParallelArrayEnumerator<IGrouping<TKey, TElement>>>
        GroupBy<T, TKey, TElement, TSource, TEnumerator>(
            this VeloParallelSequence<T, TSource, TEnumerator> source,
            Func<T, TKey> keySelector,
            Func<T, TElement> elementSelector)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.GroupBy(keySelector, elementSelector, (IEqualityComparer<TKey>?)null);

    /// <summary>
    /// Groups the elements of a parallel sequence according to a key selector function, projects the elements, and compares keys using a specified comparer.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TKey">The type of the key returned by <paramref name="keySelector"/>.</typeparam>
    /// <typeparam name="TElement">The type of the elements in each <see cref="IGrouping{TKey, TElement}"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence whose elements to group.</param>
    /// <param name="keySelector">A function to extract the key for each element.</param>
    /// <param name="elementSelector">A function to map each source element to an element in an <see cref="IGrouping{TKey, TElement}"/>.</param>
    /// <param name="comparer">An <see cref="IEqualityComparer{T}"/> to compare keys, or <see langword="null"/> to use the default comparer.</param>
    /// <returns>A parallel sequence of <see cref="IGrouping{TKey, TElement}"/> objects containing projected elements.</returns>
    public static VeloParallelSequence<IGrouping<TKey, TElement>,
        ParallelGroupBySource<T, TKey, TElement, TSource, TEnumerator>,
        ParallelArrayEnumerator<IGrouping<TKey, TElement>>>
        GroupBy<T, TKey, TElement, TSource, TEnumerator>(
            this VeloParallelSequence<T, TSource, TEnumerator> source,
            Func<T, TKey> keySelector,
            Func<T, TElement> elementSelector,
            IEqualityComparer<TKey>? comparer)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new ParallelGroupBySource<T, TKey, TElement, TSource, TEnumerator>(
            source.Source, keySelector, elementSelector, comparer, source.Options), source.Options);

    /// <summary>
    /// Groups the elements of a parallel sequence according to a specified key selector function and creates a result value from each group and its key.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TKey">The type of the key returned by <paramref name="keySelector"/>.</typeparam>
    /// <typeparam name="TResult">The type of the result value returned by <paramref name="resultSelector"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence whose elements to group.</param>
    /// <param name="keySelector">A function to extract the key for each element.</param>
    /// <param name="resultSelector">A function to create a result value from each group key and its elements.</param>
    /// <returns>A parallel sequence of elements of type <typeparamref name="TResult"/> projected from each group.</returns>
    public static VeloParallelSequence<TResult,
        ParallelGroupByResultSource<T, TKey, T, TResult, TSource, TEnumerator>,
        ParallelArrayEnumerator<TResult>>
        GroupBy<T, TKey, TResult, TSource, TEnumerator>(
            this VeloParallelSequence<T, TSource, TEnumerator> source,
            Func<T, TKey> keySelector,
            Func<TKey, IEnumerable<T>, TResult> resultSelector)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.GroupBy(keySelector, resultSelector, null);

    /// <summary>
    /// Groups the elements of a parallel sequence according to a key selector function, compares keys with a comparer, and creates a result value from each group.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TKey">The type of the key returned by <paramref name="keySelector"/>.</typeparam>
    /// <typeparam name="TResult">The type of the result value returned by <paramref name="resultSelector"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence whose elements to group.</param>
    /// <param name="keySelector">A function to extract the key for each element.</param>
    /// <param name="resultSelector">A function to create a result value from each group key and its elements.</param>
    /// <param name="comparer">An <see cref="IEqualityComparer{T}"/> to compare keys, or <see langword="null"/> to use the default comparer.</param>
    /// <returns>A parallel sequence of elements of type <typeparamref name="TResult"/> projected from each group.</returns>
    public static VeloParallelSequence<TResult,
        ParallelGroupByResultSource<T, TKey, T, TResult, TSource, TEnumerator>,
        ParallelArrayEnumerator<TResult>>
        GroupBy<T, TKey, TResult, TSource, TEnumerator>(
            this VeloParallelSequence<T, TSource, TEnumerator> source,
            Func<T, TKey> keySelector,
            Func<TKey, IEnumerable<T>, TResult> resultSelector,
            IEqualityComparer<TKey>? comparer)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new ParallelGroupByResultSource<T, TKey, T, TResult, TSource, TEnumerator>(
            source.Source, keySelector, static item => item, resultSelector, comparer, source.Options), source.Options);

    /// <summary>
    /// Groups the elements of a parallel sequence according to a key selector function, projects each element, and creates a result value from each group.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TKey">The type of the key returned by <paramref name="keySelector"/>.</typeparam>
    /// <typeparam name="TElement">The type of the projected elements in each group.</typeparam>
    /// <typeparam name="TResult">The type of the result value returned by <paramref name="resultSelector"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence whose elements to group.</param>
    /// <param name="keySelector">A function to extract the key for each element.</param>
    /// <param name="elementSelector">A function to map each source element to an element in the group.</param>
    /// <param name="resultSelector">A function to create a result value from each group key and its projected elements.</param>
    /// <returns>A parallel sequence of elements of type <typeparamref name="TResult"/> projected from each group.</returns>
    public static VeloParallelSequence<TResult,
        ParallelGroupByResultSource<T, TKey, TElement, TResult, TSource, TEnumerator>,
        ParallelArrayEnumerator<TResult>>
        GroupBy<T, TKey, TElement, TResult, TSource, TEnumerator>(
            this VeloParallelSequence<T, TSource, TEnumerator> source,
            Func<T, TKey> keySelector,
            Func<T, TElement> elementSelector,
            Func<TKey, IEnumerable<TElement>, TResult> resultSelector)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.GroupBy(keySelector, elementSelector, resultSelector, null);

    /// <summary>
    /// Groups the elements of a parallel sequence according to a key selector function, projects each element, compares keys with a comparer, and creates a result value from each group.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TKey">The type of the key returned by <paramref name="keySelector"/>.</typeparam>
    /// <typeparam name="TElement">The type of the projected elements in each group.</typeparam>
    /// <typeparam name="TResult">The type of the result value returned by <paramref name="resultSelector"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence whose elements to group.</param>
    /// <param name="keySelector">A function to extract the key for each element.</param>
    /// <param name="elementSelector">A function to map each source element to an element in the group.</param>
    /// <param name="resultSelector">A function to create a result value from each group key and its projected elements.</param>
    /// <param name="comparer">An <see cref="IEqualityComparer{T}"/> to compare keys, or <see langword="null"/> to use the default comparer.</param>
    /// <returns>A parallel sequence of elements of type <typeparamref name="TResult"/> projected from each group.</returns>
    public static VeloParallelSequence<TResult,
        ParallelGroupByResultSource<T, TKey, TElement, TResult, TSource, TEnumerator>,
        ParallelArrayEnumerator<TResult>>
        GroupBy<T, TKey, TElement, TResult, TSource, TEnumerator>(
            this VeloParallelSequence<T, TSource, TEnumerator> source,
            Func<T, TKey> keySelector,
            Func<T, TElement> elementSelector,
            Func<TKey, IEnumerable<TElement>, TResult> resultSelector,
            IEqualityComparer<TKey>? comparer)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new ParallelGroupByResultSource<T, TKey, TElement, TResult, TSource, TEnumerator>(
            source.Source, keySelector, elementSelector, resultSelector, comparer, source.Options), source.Options);

    /// <summary>
    /// Correlates the elements of two parallel sequences based on matching keys.
    /// </summary>
    /// <typeparam name="TOuter">The type of the elements of the first parallel sequence.</typeparam>
    /// <typeparam name="TInner">The type of the elements of the second parallel sequence.</typeparam>
    /// <typeparam name="TKey">The type of the keys returned by the key selector functions.</typeparam>
    /// <typeparam name="TResult">The type of the result elements.</typeparam>
    /// <typeparam name="TOuterSource">The type of the outer parallel source.</typeparam>
    /// <typeparam name="TOuterEnumerator">The type of the outer source enumerator.</typeparam>
    /// <typeparam name="TInnerSource">The type of the inner parallel source.</typeparam>
    /// <typeparam name="TInnerEnumerator">The type of the inner source enumerator.</typeparam>
    /// <param name="outer">The first parallel sequence to join.</param>
    /// <param name="inner">The parallel sequence to join to the first sequence.</param>
    /// <param name="outerKeySelector">A function to extract the join key from each element of the first sequence.</param>
    /// <param name="innerKeySelector">A function to extract the join key from each element of the second sequence.</param>
    /// <param name="resultSelector">A function to create a result element from two matching elements.</param>
    /// <returns>A parallel sequence of elements of type <typeparamref name="TResult"/> obtained by performing an inner join on two sequences.</returns>
    /// <example>
    /// <code>
    /// var joined = outer.AsVeloParallel().Join(inner.AsVeloParallel(), o =&gt; o.Id, i =&gt; i.OuterId, (o, i) =&gt; (o, i)).ToArray();
    /// </code>
    /// </example>
    public static VeloParallelSequence<TResult,
        ParallelJoinSource<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>,
        ParallelArrayEnumerator<TResult>>
        Join<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>(
            this VeloParallelSequence<TOuter, TOuterSource, TOuterEnumerator> outer,
            VeloParallelSequence<TInner, TInnerSource, TInnerEnumerator> inner,
            Func<TOuter, TKey> outerKeySelector,
            Func<TInner, TKey> innerKeySelector,
            Func<TOuter, TInner, TResult> resultSelector)
            where TOuterSource : struct, IVeloParallelSource<TOuter, TOuterEnumerator>
            where TOuterEnumerator : struct, IVeloEnumerator<TOuter>
            where TInnerSource : struct, IVeloParallelSource<TInner, TInnerEnumerator>
            where TInnerEnumerator : struct, IVeloEnumerator<TInner>
        => outer.Join(inner, outerKeySelector, innerKeySelector, resultSelector, null);

    /// <summary>
    /// Correlates the elements of two parallel sequences based on matching keys using a specified equality comparer.
    /// </summary>
    /// <typeparam name="TOuter">The type of the elements of the first parallel sequence.</typeparam>
    /// <typeparam name="TInner">The type of the elements of the second parallel sequence.</typeparam>
    /// <typeparam name="TKey">The type of the keys returned by the key selector functions.</typeparam>
    /// <typeparam name="TResult">The type of the result elements.</typeparam>
    /// <typeparam name="TOuterSource">The type of the outer parallel source.</typeparam>
    /// <typeparam name="TOuterEnumerator">The type of the outer source enumerator.</typeparam>
    /// <typeparam name="TInnerSource">The type of the inner parallel source.</typeparam>
    /// <typeparam name="TInnerEnumerator">The type of the inner source enumerator.</typeparam>
    /// <param name="outer">The first parallel sequence to join.</param>
    /// <param name="inner">The parallel sequence to join to the first sequence.</param>
    /// <param name="outerKeySelector">A function to extract the join key from each element of the first sequence.</param>
    /// <param name="innerKeySelector">A function to extract the join key from each element of the second sequence.</param>
    /// <param name="resultSelector">A function to create a result element from two matching elements.</param>
    /// <param name="comparer">An <see cref="IEqualityComparer{T}"/> to hash and compare keys, or <see langword="null"/> to use the default comparer.</param>
    /// <returns>A parallel sequence of elements of type <typeparamref name="TResult"/> obtained by performing an inner join on two sequences.</returns>
    public static VeloParallelSequence<TResult,
        ParallelJoinSource<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>,
        ParallelArrayEnumerator<TResult>>
        Join<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>(
            this VeloParallelSequence<TOuter, TOuterSource, TOuterEnumerator> outer,
            VeloParallelSequence<TInner, TInnerSource, TInnerEnumerator> inner,
            Func<TOuter, TKey> outerKeySelector,
            Func<TInner, TKey> innerKeySelector,
            Func<TOuter, TInner, TResult> resultSelector,
            IEqualityComparer<TKey>? comparer)
            where TOuterSource : struct, IVeloParallelSource<TOuter, TOuterEnumerator>
            where TOuterEnumerator : struct, IVeloEnumerator<TOuter>
            where TInnerSource : struct, IVeloParallelSource<TInner, TInnerEnumerator>
            where TInnerEnumerator : struct, IVeloEnumerator<TInner>
        => new(new ParallelJoinSource<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>(
            outer.Source, inner.Source, outerKeySelector, innerKeySelector, resultSelector, comparer, outer.Options), outer.Options);

    /// <summary>
    /// Correlates the elements of a parallel sequence and an <see cref="IEnumerable{T}"/> based on matching keys.
    /// </summary>
    /// <typeparam name="TOuter">The type of the elements of the first parallel sequence.</typeparam>
    /// <typeparam name="TInner">The type of the elements of the second sequence.</typeparam>
    /// <typeparam name="TKey">The type of the keys returned by the key selector functions.</typeparam>
    /// <typeparam name="TResult">The type of the result elements.</typeparam>
    /// <typeparam name="TOuterSource">The type of the outer parallel source.</typeparam>
    /// <typeparam name="TOuterEnumerator">The type of the outer source enumerator.</typeparam>
    /// <param name="outer">The first parallel sequence to join.</param>
    /// <param name="inner">The sequence to join to the first sequence.</param>
    /// <param name="outerKeySelector">A function to extract the join key from each element of the first sequence.</param>
    /// <param name="innerKeySelector">A function to extract the join key from each element of the second sequence.</param>
    /// <param name="resultSelector">A function to create a result element from two matching elements.</param>
    /// <returns>A parallel sequence of elements of type <typeparamref name="TResult"/> obtained by performing an inner join on two sequences.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    public static VeloParallelSequence<TResult,
        ParallelJoinSource<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator,
            ParallelEnumerableSource<TInner>, ParallelEnumerableEnumerator<TInner>>,
        ParallelArrayEnumerator<TResult>>
        Join<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator>(
            this VeloParallelSequence<TOuter, TOuterSource, TOuterEnumerator> outer,
            IEnumerable<TInner> inner,
            Func<TOuter, TKey> outerKeySelector,
            Func<TInner, TKey> innerKeySelector,
            Func<TOuter, TInner, TResult> resultSelector)
            where TOuterSource : struct, IVeloParallelSource<TOuter, TOuterEnumerator>
            where TOuterEnumerator : struct, IVeloEnumerator<TOuter>
    {
        ArgumentNullException.ThrowIfNull(inner);
        return outer.Join(inner.AsVeloParallel(), outerKeySelector, innerKeySelector, resultSelector, null);
    }

    /// <summary>
    /// Correlates the elements of a parallel sequence and an <see cref="IEnumerable{T}"/> based on matching keys using a specified equality comparer.
    /// </summary>
    /// <typeparam name="TOuter">The type of the elements of the first parallel sequence.</typeparam>
    /// <typeparam name="TInner">The type of the elements of the second sequence.</typeparam>
    /// <typeparam name="TKey">The type of the keys returned by the key selector functions.</typeparam>
    /// <typeparam name="TResult">The type of the result elements.</typeparam>
    /// <typeparam name="TOuterSource">The type of the outer parallel source.</typeparam>
    /// <typeparam name="TOuterEnumerator">The type of the outer source enumerator.</typeparam>
    /// <param name="outer">The first parallel sequence to join.</param>
    /// <param name="inner">The sequence to join to the first sequence.</param>
    /// <param name="outerKeySelector">A function to extract the join key from each element of the first sequence.</param>
    /// <param name="innerKeySelector">A function to extract the join key from each element of the second sequence.</param>
    /// <param name="resultSelector">A function to create a result element from two matching elements.</param>
    /// <param name="comparer">An <see cref="IEqualityComparer{T}"/> to hash and compare keys, or <see langword="null"/> to use the default comparer.</param>
    /// <returns>A parallel sequence of elements of type <typeparamref name="TResult"/> obtained by performing an inner join on two sequences.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    public static VeloParallelSequence<TResult,
        ParallelJoinSource<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator,
            ParallelEnumerableSource<TInner>, ParallelEnumerableEnumerator<TInner>>,
        ParallelArrayEnumerator<TResult>>
        Join<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator>(
            this VeloParallelSequence<TOuter, TOuterSource, TOuterEnumerator> outer,
            IEnumerable<TInner> inner,
            Func<TOuter, TKey> outerKeySelector,
            Func<TInner, TKey> innerKeySelector,
            Func<TOuter, TInner, TResult> resultSelector,
            IEqualityComparer<TKey>? comparer)
            where TOuterSource : struct, IVeloParallelSource<TOuter, TOuterEnumerator>
            where TOuterEnumerator : struct, IVeloEnumerator<TOuter>
    {
        ArgumentNullException.ThrowIfNull(inner);
        return outer.Join(inner.AsVeloParallel(), outerKeySelector, innerKeySelector, resultSelector, comparer);
    }

    /// <summary>
    /// Correlates the elements of two parallel sequences based on key equality and groups the results.
    /// </summary>
    /// <typeparam name="TOuter">The type of the elements of the first parallel sequence.</typeparam>
    /// <typeparam name="TInner">The type of the elements of the second parallel sequence.</typeparam>
    /// <typeparam name="TKey">The type of the keys returned by the key selector functions.</typeparam>
    /// <typeparam name="TResult">The type of the result elements.</typeparam>
    /// <typeparam name="TOuterSource">The type of the outer parallel source.</typeparam>
    /// <typeparam name="TOuterEnumerator">The type of the outer source enumerator.</typeparam>
    /// <typeparam name="TInnerSource">The type of the inner parallel source.</typeparam>
    /// <typeparam name="TInnerEnumerator">The type of the inner source enumerator.</typeparam>
    /// <param name="outer">The first parallel sequence to join.</param>
    /// <param name="inner">The parallel sequence to join to the first sequence.</param>
    /// <param name="outerKeySelector">A function to extract the join key from each element of the first sequence.</param>
    /// <param name="innerKeySelector">A function to extract the join key from each element of the second sequence.</param>
    /// <param name="resultSelector">A function to create a result element from an element of the first sequence and a collection of matching elements from the second sequence.</param>
    /// <returns>A parallel sequence of elements of type <typeparamref name="TResult"/> obtained by performing a grouped join on two sequences.</returns>
    public static VeloParallelSequence<TResult,
        ParallelGroupJoinSource<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>,
        ParallelArrayEnumerator<TResult>>
        GroupJoin<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>(
            this VeloParallelSequence<TOuter, TOuterSource, TOuterEnumerator> outer,
            VeloParallelSequence<TInner, TInnerSource, TInnerEnumerator> inner,
            Func<TOuter, TKey> outerKeySelector,
            Func<TInner, TKey> innerKeySelector,
            Func<TOuter, IEnumerable<TInner>, TResult> resultSelector)
            where TOuterSource : struct, IVeloParallelSource<TOuter, TOuterEnumerator>
            where TOuterEnumerator : struct, IVeloEnumerator<TOuter>
            where TInnerSource : struct, IVeloParallelSource<TInner, TInnerEnumerator>
            where TInnerEnumerator : struct, IVeloEnumerator<TInner>
        => outer.GroupJoin(inner, outerKeySelector, innerKeySelector, resultSelector, null);

    /// <summary>
    /// Correlates the elements of two parallel sequences based on key equality using a specified equality comparer and groups the results.
    /// </summary>
    /// <typeparam name="TOuter">The type of the elements of the first parallel sequence.</typeparam>
    /// <typeparam name="TInner">The type of the elements of the second parallel sequence.</typeparam>
    /// <typeparam name="TKey">The type of the keys returned by the key selector functions.</typeparam>
    /// <typeparam name="TResult">The type of the result elements.</typeparam>
    /// <typeparam name="TOuterSource">The type of the outer parallel source.</typeparam>
    /// <typeparam name="TOuterEnumerator">The type of the outer source enumerator.</typeparam>
    /// <typeparam name="TInnerSource">The type of the inner parallel source.</typeparam>
    /// <typeparam name="TInnerEnumerator">The type of the inner source enumerator.</typeparam>
    /// <param name="outer">The first parallel sequence to join.</param>
    /// <param name="inner">The parallel sequence to join to the first sequence.</param>
    /// <param name="outerKeySelector">A function to extract the join key from each element of the first sequence.</param>
    /// <param name="innerKeySelector">A function to extract the join key from each element of the second sequence.</param>
    /// <param name="resultSelector">A function to create a result element from an element of the first sequence and a collection of matching elements from the second sequence.</param>
    /// <param name="comparer">An <see cref="IEqualityComparer{T}"/> to hash and compare keys, or <see langword="null"/> to use the default comparer.</param>
    /// <returns>A parallel sequence of elements of type <typeparamref name="TResult"/> obtained by performing a grouped join on two sequences.</returns>
    public static VeloParallelSequence<TResult,
        ParallelGroupJoinSource<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>,
        ParallelArrayEnumerator<TResult>>
        GroupJoin<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>(
            this VeloParallelSequence<TOuter, TOuterSource, TOuterEnumerator> outer,
            VeloParallelSequence<TInner, TInnerSource, TInnerEnumerator> inner,
            Func<TOuter, TKey> outerKeySelector,
            Func<TInner, TKey> innerKeySelector,
            Func<TOuter, IEnumerable<TInner>, TResult> resultSelector,
            IEqualityComparer<TKey>? comparer)
            where TOuterSource : struct, IVeloParallelSource<TOuter, TOuterEnumerator>
            where TOuterEnumerator : struct, IVeloEnumerator<TOuter>
            where TInnerSource : struct, IVeloParallelSource<TInner, TInnerEnumerator>
            where TInnerEnumerator : struct, IVeloEnumerator<TInner>
        => new(new ParallelGroupJoinSource<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>(
            outer.Source, inner.Source, outerKeySelector, innerKeySelector, resultSelector, comparer, outer.Options), outer.Options);

    /// <summary>
    /// Correlates the elements of a parallel sequence and an <see cref="IEnumerable{T}"/> based on key equality and groups the results.
    /// </summary>
    /// <typeparam name="TOuter">The type of the elements of the first parallel sequence.</typeparam>
    /// <typeparam name="TInner">The type of the elements of the second sequence.</typeparam>
    /// <typeparam name="TKey">The type of the keys returned by the key selector functions.</typeparam>
    /// <typeparam name="TResult">The type of the result elements.</typeparam>
    /// <typeparam name="TOuterSource">The type of the outer parallel source.</typeparam>
    /// <typeparam name="TOuterEnumerator">The type of the outer source enumerator.</typeparam>
    /// <param name="outer">The first parallel sequence to join.</param>
    /// <param name="inner">The sequence to join to the first sequence.</param>
    /// <param name="outerKeySelector">A function to extract the join key from each element of the first sequence.</param>
    /// <param name="innerKeySelector">A function to extract the join key from each element of the second sequence.</param>
    /// <param name="resultSelector">A function to create a result element from an element of the first sequence and a collection of matching elements from the second sequence.</param>
    /// <returns>A parallel sequence of elements of type <typeparamref name="TResult"/> obtained by performing a grouped join on two sequences.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    public static VeloParallelSequence<TResult,
        ParallelGroupJoinSource<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator,
            ParallelEnumerableSource<TInner>, ParallelEnumerableEnumerator<TInner>>,
        ParallelArrayEnumerator<TResult>>
        GroupJoin<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator>(
            this VeloParallelSequence<TOuter, TOuterSource, TOuterEnumerator> outer,
            IEnumerable<TInner> inner,
            Func<TOuter, TKey> outerKeySelector,
            Func<TInner, TKey> innerKeySelector,
            Func<TOuter, IEnumerable<TInner>, TResult> resultSelector)
            where TOuterSource : struct, IVeloParallelSource<TOuter, TOuterEnumerator>
            where TOuterEnumerator : struct, IVeloEnumerator<TOuter>
    {
        ArgumentNullException.ThrowIfNull(inner);
        return outer.GroupJoin(inner.AsVeloParallel(), outerKeySelector, innerKeySelector, resultSelector, null);
    }

    /// <summary>
    /// Correlates the elements of a parallel sequence and an <see cref="IEnumerable{T}"/> based on key equality using a specified equality comparer and groups the results.
    /// </summary>
    /// <typeparam name="TOuter">The type of the elements of the first parallel sequence.</typeparam>
    /// <typeparam name="TInner">The type of the elements of the second sequence.</typeparam>
    /// <typeparam name="TKey">The type of the keys returned by the key selector functions.</typeparam>
    /// <typeparam name="TResult">The type of the result elements.</typeparam>
    /// <typeparam name="TOuterSource">The type of the outer parallel source.</typeparam>
    /// <typeparam name="TOuterEnumerator">The type of the outer source enumerator.</typeparam>
    /// <param name="outer">The first parallel sequence to join.</param>
    /// <param name="inner">The sequence to join to the first sequence.</param>
    /// <param name="outerKeySelector">A function to extract the join key from each element of the first sequence.</param>
    /// <param name="innerKeySelector">A function to extract the join key from each element of the second sequence.</param>
    /// <param name="resultSelector">A function to create a result element from an element of the first sequence and a collection of matching elements from the second sequence.</param>
    /// <param name="comparer">An <see cref="IEqualityComparer{T}"/> to hash and compare keys, or <see langword="null"/> to use the default comparer.</param>
    /// <returns>A parallel sequence of elements of type <typeparamref name="TResult"/> obtained by performing a grouped join on two sequences.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    public static VeloParallelSequence<TResult,
        ParallelGroupJoinSource<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator,
            ParallelEnumerableSource<TInner>, ParallelEnumerableEnumerator<TInner>>,
        ParallelArrayEnumerator<TResult>>
        GroupJoin<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator>(
            this VeloParallelSequence<TOuter, TOuterSource, TOuterEnumerator> outer,
            IEnumerable<TInner> inner,
            Func<TOuter, TKey> outerKeySelector,
            Func<TInner, TKey> innerKeySelector,
            Func<TOuter, IEnumerable<TInner>, TResult> resultSelector,
            IEqualityComparer<TKey>? comparer)
            where TOuterSource : struct, IVeloParallelSource<TOuter, TOuterEnumerator>
            where TOuterEnumerator : struct, IVeloEnumerator<TOuter>
    {
        ArgumentNullException.ThrowIfNull(inner);
        return outer.GroupJoin(inner.AsVeloParallel(), outerKeySelector, innerKeySelector, resultSelector, comparer);
    }
}
