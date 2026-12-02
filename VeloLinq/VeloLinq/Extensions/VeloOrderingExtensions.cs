using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Operators;

namespace VeloLinq.Extensions;

public static partial class VeloExtensions
{
    /// <summary>
    /// Sorts the elements of a sequence in ascending order according to a key.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TKey">The type of the key returned by <paramref name="keySelector"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence of values to order.</param>
    /// <param name="keySelector">A function to extract a key from an element.</param>
    /// <param name="comparer">An optional <see cref="IComparer{T}"/> to compare keys.</param>
    /// <returns>An ordered <see cref="VeloSequence{T, TSource, TEnumerator}"/> whose elements are sorted according to a key.</returns>
    /// <example>
    /// <code>
    /// var sorted = new[] { "pear", "fig", "apple" }.AsVelo().OrderBy(s =&gt; s.Length).ToArray();
    /// </code>
    /// </example>
    public static VeloSequence<T, OrderedSource<T, TSource, TEnumerator, OrderByComparer<T, TKey>>,
        OrderedEnumerator<T, TSource, TEnumerator, OrderByComparer<T, TKey>>>
        OrderBy<T, TKey, TSource, TEnumerator>(
            this VeloSequence<T, TSource, TEnumerator> source,
            Func<T, TKey> keySelector,
            IComparer<TKey>? comparer = null)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        var keyComparer = new OrderByComparer<T, TKey>(keySelector, comparer, descending: false);
        var orderedSource = new OrderedSource<T, TSource, TEnumerator, OrderByComparer<T, TKey>>(source.Source, keyComparer);

        return new VeloSequence<
            T,
            OrderedSource<T, TSource, TEnumerator, OrderByComparer<T, TKey>>,
            OrderedEnumerator<T, TSource, TEnumerator, OrderByComparer<T, TKey>>>
        (
            orderedSource
        );
    }

    /// <summary>
    /// Sorts the elements of a sequence in descending order according to a key.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TKey">The type of the key returned by <paramref name="keySelector"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence of values to order.</param>
    /// <param name="keySelector">A function to extract a key from an element.</param>
    /// <param name="comparer">An optional <see cref="IComparer{T}"/> to compare keys.</param>
    /// <returns>An ordered <see cref="VeloSequence{T, TSource, TEnumerator}"/> whose elements are sorted in descending order according to a key.</returns>
    public static VeloSequence<T, OrderedSource<T, TSource, TEnumerator, OrderByComparer<T, TKey>>,
        OrderedEnumerator<T, TSource, TEnumerator, OrderByComparer<T, TKey>>>
        OrderByDescending<T, TKey, TSource, TEnumerator>(
            this VeloSequence<T, TSource, TEnumerator> source,
            Func<T, TKey> keySelector,
            IComparer<TKey>? comparer = null)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        var keyComparer = new OrderByComparer<T, TKey>(keySelector, comparer, descending: true);
        var orderedSource = new OrderedSource<T, TSource, TEnumerator, OrderByComparer<T, TKey>>(source.Source, keyComparer);

        return new VeloSequence<
            T,
            OrderedSource<T, TSource, TEnumerator, OrderByComparer<T, TKey>>,
            OrderedEnumerator<T, TSource, TEnumerator, OrderByComparer<T, TKey>>>
        (
            orderedSource
        );
    }

    /// <summary>
    /// Performs a subsequent ordering of the elements in a sequence in ascending order according to a key.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TKey">The type of the key returned by <paramref name="keySelector"/>.</typeparam>
    /// <typeparam name="TSource">The underlying value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The underlying value-type enumerator.</typeparam>
    /// <typeparam name="TPreviousComparer">The comparer type from the preceding ordering stage.</typeparam>
    /// <param name="source">An ordered sequence to further sort.</param>
    /// <param name="keySelector">A function to extract a secondary key from each element.</param>
    /// <param name="comparer">An optional <see cref="IComparer{T}"/> to compare keys.</param>
    /// <returns>An ordered <see cref="VeloSequence{T, TSource, TEnumerator}"/> with the additional ascending sort key applied.</returns>
    /// <example>
    /// <code>
    /// var sorted = new[] { "pear", "fig", "kiwi" }.AsVelo().OrderBy(s =&gt; s.Length).ThenBy(s =&gt; s).ToArray();
    /// </code>
    /// </example>
    public static VeloSequence<T,
        OrderedSource<T, TSource, TEnumerator, ThenByComparer<T, TKey, TPreviousComparer>>,
        OrderedEnumerator<T, TSource, TEnumerator, ThenByComparer<T, TKey, TPreviousComparer>>>
        ThenBy<T, TKey, TSource, TEnumerator, TPreviousComparer>(
            this VeloSequence<T,
                OrderedSource<T, TSource, TEnumerator, TPreviousComparer>,
                OrderedEnumerator<T, TSource, TEnumerator, TPreviousComparer>> source,
            Func<T, TKey> keySelector,
            IComparer<TKey>? comparer = null)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPreviousComparer : struct, IOrderedComparer<T>
    {
        var keyComparer = new ThenByComparer<T, TKey, TPreviousComparer>(source.Source.Comparer, keySelector, comparer, descending: false);
        var orderedSource = new OrderedSource<T, TSource, TEnumerator, ThenByComparer<T, TKey, TPreviousComparer>>(source.Source.InnerSource, keyComparer);

        return new VeloSequence<
            T,
            OrderedSource<T, TSource, TEnumerator, ThenByComparer<T, TKey, TPreviousComparer>>,
            OrderedEnumerator<T, TSource, TEnumerator, ThenByComparer<T, TKey, TPreviousComparer>>>
        (
            orderedSource
        );
    }

    /// <summary>
    /// Performs a subsequent ordering of the elements in a sequence in descending order according to a key.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TKey">The type of the key returned by <paramref name="keySelector"/>.</typeparam>
    /// <typeparam name="TSource">The underlying value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The underlying value-type enumerator.</typeparam>
    /// <typeparam name="TPreviousComparer">The comparer type from the preceding ordering stage.</typeparam>
    /// <param name="source">An ordered sequence to further sort.</param>
    /// <param name="keySelector">A function to extract a secondary key from each element.</param>
    /// <param name="comparer">An optional <see cref="IComparer{T}"/> to compare keys.</param>
    /// <returns>An ordered <see cref="VeloSequence{T, TSource, TEnumerator}"/> with the additional descending sort key applied.</returns>
    public static VeloSequence<T,
        OrderedSource<T, TSource, TEnumerator, ThenByComparer<T, TKey, TPreviousComparer>>,
        OrderedEnumerator<T, TSource, TEnumerator, ThenByComparer<T, TKey, TPreviousComparer>>>
        ThenByDescending<T, TKey, TSource, TEnumerator, TPreviousComparer>(
            this VeloSequence<T,
                OrderedSource<T, TSource, TEnumerator, TPreviousComparer>,
                OrderedEnumerator<T, TSource, TEnumerator, TPreviousComparer>> source,
            Func<T, TKey> keySelector,
            IComparer<TKey>? comparer = null)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPreviousComparer : struct, IOrderedComparer<T>
    {
        var keyComparer = new ThenByComparer<T, TKey, TPreviousComparer>(source.Source.Comparer, keySelector, comparer, descending: true);
        var orderedSource = new OrderedSource<T, TSource, TEnumerator, ThenByComparer<T, TKey, TPreviousComparer>>(source.Source.InnerSource, keyComparer);

        return new VeloSequence<
            T,
            OrderedSource<T, TSource, TEnumerator, ThenByComparer<T, TKey, TPreviousComparer>>,
            OrderedEnumerator<T, TSource, TEnumerator, ThenByComparer<T, TKey, TPreviousComparer>>>
        (
            orderedSource
        );
    }

    /// <summary>
    /// Sorts the elements of a sequence in ascending order using the specified or default comparer.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence of values to order.</param>
    /// <param name="comparer">An optional <see cref="IComparer{T}"/> to compare elements.</param>
    /// <returns>An ordered <see cref="VeloSequence{T, TSource, TEnumerator}"/> whose elements are sorted in ascending order.</returns>
    public static VeloSequence<T, OrderedSource<T, TSource, TEnumerator, OrderByComparer<T, T>>,
        OrderedEnumerator<T, TSource, TEnumerator, OrderByComparer<T, T>>>
        Order<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, IComparer<T>? comparer = null)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.OrderBy(static item => item, comparer);

    /// <summary>
    /// Sorts the elements of a sequence in descending order using the specified or default comparer.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence of values to order.</param>
    /// <param name="comparer">An optional <see cref="IComparer{T}"/> to compare elements.</param>
    /// <returns>An ordered <see cref="VeloSequence{T, TSource, TEnumerator}"/> whose elements are sorted in descending order.</returns>
    public static VeloSequence<T, OrderedSource<T, TSource, TEnumerator, OrderByComparer<T, T>>,
        OrderedEnumerator<T, TSource, TEnumerator, OrderByComparer<T, T>>>
        OrderDescending<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, IComparer<T>? comparer = null)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.OrderByDescending(static item => item, comparer);
}
