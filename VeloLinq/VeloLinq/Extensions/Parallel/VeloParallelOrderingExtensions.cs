using VeloLinq.Interfaces;
using VeloLinq.Structures.Parallel.Abstractions;
using VeloLinq.Structures.Parallel.Operators;
using VeloLinq.Structures.Parallel.Sources;

namespace VeloLinq.Extensions;

public static partial class VeloParallelExtensions
{
    /// <summary>
    /// Sorts the elements of a parallel sequence in ascending order according to a key.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TKey">The type of the key returned by <paramref name="keySelector"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence to sort.</param>
    /// <param name="keySelector">A function to extract a key from an element.</param>
    /// <returns>An ordered <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> whose elements are sorted according to a key.</returns>
    /// <example>
    /// <code>
    /// int[] sorted = numbers.AsVeloParallel().OrderBy(x =&gt; x).ToArray();
    /// </code>
    /// </example>
    public static VeloParallelSequence<T,
        ParallelOrderedSource<T, TSource, TEnumerator, ParallelOrderByBuilder<T, TKey>>,
        ParallelArrayEnumerator<T>>
        OrderBy<T, TKey, TSource, TEnumerator>(
            this VeloParallelSequence<T, TSource, TEnumerator> source,
            Func<T, TKey> keySelector)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.OrderBy(keySelector, null);

    /// <summary>
    /// Sorts the elements of a parallel sequence in ascending order by using a specified comparer.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TKey">The type of the key returned by <paramref name="keySelector"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence to sort.</param>
    /// <param name="keySelector">A function to extract a key from an element.</param>
    /// <param name="comparer">An <see cref="IComparer{T}"/> to compare keys, or <see langword="null"/> to use the default comparer.</param>
    /// <returns>An ordered <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> whose elements are sorted according to a key.</returns>
    public static VeloParallelSequence<T,
        ParallelOrderedSource<T, TSource, TEnumerator, ParallelOrderByBuilder<T, TKey>>,
        ParallelArrayEnumerator<T>>
        OrderBy<T, TKey, TSource, TEnumerator>(
            this VeloParallelSequence<T, TSource, TEnumerator> source,
            Func<T, TKey> keySelector,
            IComparer<TKey>? comparer)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
    {
        ParallelQueryOptions orderedOptions = source.Options.WithOrdered(true);
        var builder = new ParallelOrderByBuilder<T, TKey>(keySelector, comparer, descending: false);
        return new(new ParallelOrderedSource<T, TSource, TEnumerator, ParallelOrderByBuilder<T, TKey>>(
            source.Source, builder, orderedOptions), orderedOptions);
    }

    /// <summary>
    /// Sorts the elements of a parallel sequence in descending order according to a key.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TKey">The type of the key returned by <paramref name="keySelector"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence to sort.</param>
    /// <param name="keySelector">A function to extract a key from an element.</param>
    /// <returns>An ordered <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> whose elements are sorted in descending order according to a key.</returns>
    public static VeloParallelSequence<T,
        ParallelOrderedSource<T, TSource, TEnumerator, ParallelOrderByBuilder<T, TKey>>,
        ParallelArrayEnumerator<T>>
        OrderByDescending<T, TKey, TSource, TEnumerator>(
            this VeloParallelSequence<T, TSource, TEnumerator> source,
            Func<T, TKey> keySelector)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.OrderByDescending(keySelector, null);

    /// <summary>
    /// Sorts the elements of a parallel sequence in descending order by using a specified comparer.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TKey">The type of the key returned by <paramref name="keySelector"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence to sort.</param>
    /// <param name="keySelector">A function to extract a key from an element.</param>
    /// <param name="comparer">An <see cref="IComparer{T}"/> to compare keys, or <see langword="null"/> to use the default comparer.</param>
    /// <returns>An ordered <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> whose elements are sorted in descending order according to a key.</returns>
    public static VeloParallelSequence<T,
        ParallelOrderedSource<T, TSource, TEnumerator, ParallelOrderByBuilder<T, TKey>>,
        ParallelArrayEnumerator<T>>
        OrderByDescending<T, TKey, TSource, TEnumerator>(
            this VeloParallelSequence<T, TSource, TEnumerator> source,
            Func<T, TKey> keySelector,
            IComparer<TKey>? comparer)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
    {
        ParallelQueryOptions orderedOptions = source.Options.WithOrdered(true);
        var builder = new ParallelOrderByBuilder<T, TKey>(keySelector, comparer, descending: true);
        return new(new ParallelOrderedSource<T, TSource, TEnumerator, ParallelOrderByBuilder<T, TKey>>(
            source.Source, builder, orderedOptions), orderedOptions);
    }

    /// <summary>
    /// Performs a subsequent ordering of the elements in an ordered parallel sequence in ascending order according to a key.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TKey">The type of the key returned by <paramref name="keySelector"/>.</typeparam>
    /// <typeparam name="TSource">The type of the underlying parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the underlying source enumerator.</typeparam>
    /// <typeparam name="TPreviousBuilder">The type of the preceding sort builder.</typeparam>
    /// <param name="source">The ordered parallel sequence to refine.</param>
    /// <param name="keySelector">A function to extract a secondary key from each element.</param>
    /// <returns>An ordered <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> whose elements are sorted according to the previous keys and <paramref name="keySelector"/>.</returns>
    public static VeloParallelSequence<T,
        ParallelOrderedSource<T, TSource, TEnumerator, ParallelThenByBuilder<T, TKey, TPreviousBuilder>>,
        ParallelArrayEnumerator<T>>
        ThenBy<T, TKey, TSource, TEnumerator, TPreviousBuilder>(
            this VeloParallelSequence<T,
                ParallelOrderedSource<T, TSource, TEnumerator, TPreviousBuilder>,
                ParallelArrayEnumerator<T>> source,
            Func<T, TKey> keySelector)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
            where TPreviousBuilder : struct, IParallelSortBuilder<T>
        => source.ThenBy(keySelector, null);

    /// <summary>
    /// Performs a subsequent ordering of the elements in an ordered parallel sequence in ascending order by using a specified comparer.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TKey">The type of the key returned by <paramref name="keySelector"/>.</typeparam>
    /// <typeparam name="TSource">The type of the underlying parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the underlying source enumerator.</typeparam>
    /// <typeparam name="TPreviousBuilder">The type of the preceding sort builder.</typeparam>
    /// <param name="source">The ordered parallel sequence to refine.</param>
    /// <param name="keySelector">A function to extract a secondary key from each element.</param>
    /// <param name="comparer">An <see cref="IComparer{T}"/> to compare keys, or <see langword="null"/> to use the default comparer.</param>
    /// <returns>An ordered <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> whose elements are sorted according to the previous keys and <paramref name="keySelector"/>.</returns>
    public static VeloParallelSequence<T,
        ParallelOrderedSource<T, TSource, TEnumerator, ParallelThenByBuilder<T, TKey, TPreviousBuilder>>,
        ParallelArrayEnumerator<T>>
        ThenBy<T, TKey, TSource, TEnumerator, TPreviousBuilder>(
            this VeloParallelSequence<T,
                ParallelOrderedSource<T, TSource, TEnumerator, TPreviousBuilder>,
                ParallelArrayEnumerator<T>> source,
            Func<T, TKey> keySelector,
            IComparer<TKey>? comparer)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
            where TPreviousBuilder : struct, IParallelSortBuilder<T>
    {
        var builder = new ParallelThenByBuilder<T, TKey, TPreviousBuilder>(
            source.Source.Builder, keySelector, comparer, descending: false);
        return new(new ParallelOrderedSource<T, TSource, TEnumerator, ParallelThenByBuilder<T, TKey, TPreviousBuilder>>(
            source.Source.InnerSource, builder, source.Options), source.Options);
    }

    /// <summary>
    /// Performs a subsequent ordering of the elements in an ordered parallel sequence in descending order according to a key.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TKey">The type of the key returned by <paramref name="keySelector"/>.</typeparam>
    /// <typeparam name="TSource">The type of the underlying parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the underlying source enumerator.</typeparam>
    /// <typeparam name="TPreviousBuilder">The type of the preceding sort builder.</typeparam>
    /// <param name="source">The ordered parallel sequence to refine.</param>
    /// <param name="keySelector">A function to extract a secondary key from each element.</param>
    /// <returns>An ordered <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> whose elements are sorted in descending order by <paramref name="keySelector"/>.</returns>
    public static VeloParallelSequence<T,
        ParallelOrderedSource<T, TSource, TEnumerator, ParallelThenByBuilder<T, TKey, TPreviousBuilder>>,
        ParallelArrayEnumerator<T>>
        ThenByDescending<T, TKey, TSource, TEnumerator, TPreviousBuilder>(
            this VeloParallelSequence<T,
                ParallelOrderedSource<T, TSource, TEnumerator, TPreviousBuilder>,
                ParallelArrayEnumerator<T>> source,
            Func<T, TKey> keySelector)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
            where TPreviousBuilder : struct, IParallelSortBuilder<T>
        => source.ThenByDescending(keySelector, null);

    /// <summary>
    /// Performs a subsequent ordering of the elements in an ordered parallel sequence in descending order by using a specified comparer.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TKey">The type of the key returned by <paramref name="keySelector"/>.</typeparam>
    /// <typeparam name="TSource">The type of the underlying parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the underlying source enumerator.</typeparam>
    /// <typeparam name="TPreviousBuilder">The type of the preceding sort builder.</typeparam>
    /// <param name="source">The ordered parallel sequence to refine.</param>
    /// <param name="keySelector">A function to extract a secondary key from each element.</param>
    /// <param name="comparer">An <see cref="IComparer{T}"/> to compare keys, or <see langword="null"/> to use the default comparer.</param>
    /// <returns>An ordered <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> whose elements are sorted in descending order by <paramref name="keySelector"/>.</returns>
    public static VeloParallelSequence<T,
        ParallelOrderedSource<T, TSource, TEnumerator, ParallelThenByBuilder<T, TKey, TPreviousBuilder>>,
        ParallelArrayEnumerator<T>>
        ThenByDescending<T, TKey, TSource, TEnumerator, TPreviousBuilder>(
            this VeloParallelSequence<T,
                ParallelOrderedSource<T, TSource, TEnumerator, TPreviousBuilder>,
                ParallelArrayEnumerator<T>> source,
            Func<T, TKey> keySelector,
            IComparer<TKey>? comparer)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
            where TPreviousBuilder : struct, IParallelSortBuilder<T>
    {
        var builder = new ParallelThenByBuilder<T, TKey, TPreviousBuilder>(
            source.Source.Builder, keySelector, comparer, descending: true);
        return new(new ParallelOrderedSource<T, TSource, TEnumerator, ParallelThenByBuilder<T, TKey, TPreviousBuilder>>(
            source.Source.InnerSource, builder, source.Options), source.Options);
    }
}
