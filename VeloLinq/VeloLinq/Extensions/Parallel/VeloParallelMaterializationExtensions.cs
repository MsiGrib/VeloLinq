using VeloLinq.Interfaces;
using VeloLinq.Structures.Parallel.Abstractions;

namespace VeloLinq.Extensions;

public static partial class VeloParallelExtensions
{
    /// <summary>
    /// Creates an array from a <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/>.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence to materialize into an array.</param>
    /// <returns>An array containing the elements from <paramref name="source"/>.</returns>
    /// <example>
    /// <code>
    /// int[] result = numbers.AsVeloParallel().Where(x =&gt; x &gt; 0).ToArray();
    /// </code>
    /// </example>
    public static T[] ToArray<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => VeloParallelTerminals.ToArray<T, TSource, TEnumerator>(source.Source, source.Options);

    /// <summary>
    /// Creates a <see cref="List{T}"/> from a <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/>.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence to materialize into a list.</param>
    /// <returns>A <see cref="List{T}"/> containing the elements from <paramref name="source"/>.</returns>
    public static List<T> ToList<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => VeloParallelTerminals.ToList<T, TSource, TEnumerator>(source.Source, source.Options);

    /// <summary>
    /// Creates a <see cref="Dictionary{TKey, TValue}"/> from a <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> according to a specified key selector function.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TKey">The type of the key returned by <paramref name="keySelector"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence to create a dictionary from.</param>
    /// <param name="keySelector">A function to extract a key from each element.</param>
    /// <returns>A <see cref="Dictionary{TKey, TValue}"/> that contains keys and values.</returns>
    public static Dictionary<TKey, T> ToDictionary<T, TKey, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, TKey> keySelector)
        where TKey : notnull
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.ToDictionary(keySelector, static item => item, null);

    /// <summary>
    /// Creates a <see cref="Dictionary{TKey, TValue}"/> from a <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> according to a specified key selector function and key comparer.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TKey">The type of the key returned by <paramref name="keySelector"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence to create a dictionary from.</param>
    /// <param name="keySelector">A function to extract a key from each element.</param>
    /// <param name="comparer">An <see cref="IEqualityComparer{T}"/> to compare keys, or <see langword="null"/> to use the default comparer.</param>
    /// <returns>A <see cref="Dictionary{TKey, TValue}"/> that contains keys and values.</returns>
    public static Dictionary<TKey, T> ToDictionary<T, TKey, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, TKey> keySelector,
        IEqualityComparer<TKey>? comparer)
        where TKey : notnull
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.ToDictionary(keySelector, static item => item, comparer);

    /// <summary>
    /// Creates a <see cref="Dictionary{TKey, TValue}"/> from a <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> according to specified key selector and element selector functions.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TKey">The type of the key returned by <paramref name="keySelector"/>.</typeparam>
    /// <typeparam name="TElement">The type of the value returned by <paramref name="elementSelector"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence to create a dictionary from.</param>
    /// <param name="keySelector">A function to extract a key from each element.</param>
    /// <param name="elementSelector">A transform function to produce a result element value from each element.</param>
    /// <returns>A <see cref="Dictionary{TKey, TValue}"/> that contains values of type <typeparamref name="TElement"/> selected from the input sequence.</returns>
    public static Dictionary<TKey, TElement> ToDictionary<T, TKey, TElement, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, TKey> keySelector,
        Func<T, TElement> elementSelector)
        where TKey : notnull
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.ToDictionary(keySelector, elementSelector, null);

    /// <summary>
    /// Creates a <see cref="Dictionary{TKey, TValue}"/> from a <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> according to a specified key selector function, a comparer, and an element selector function.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TKey">The type of the key returned by <paramref name="keySelector"/>.</typeparam>
    /// <typeparam name="TElement">The type of the value returned by <paramref name="elementSelector"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence to create a dictionary from.</param>
    /// <param name="keySelector">A function to extract a key from each element.</param>
    /// <param name="elementSelector">A transform function to produce a result element value from each element.</param>
    /// <param name="comparer">An <see cref="IEqualityComparer{T}"/> to compare keys, or <see langword="null"/> to use the default comparer.</param>
    /// <returns>A <see cref="Dictionary{TKey, TValue}"/> that contains values of type <typeparamref name="TElement"/> selected from the input sequence.</returns>
    public static Dictionary<TKey, TElement> ToDictionary<T, TKey, TElement, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, TKey> keySelector,
        Func<T, TElement> elementSelector,
        IEqualityComparer<TKey>? comparer)
        where TKey : notnull
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => VeloParallelTerminals.ToDictionary<T, TKey, TElement, TSource, TEnumerator>(
            source.Source, source.Options, keySelector, elementSelector, comparer);

    /// <summary>
    /// Creates an <see cref="ILookup{TKey, TElement}"/> from a <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> according to a specified key selector function.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TKey">The type of the key returned by <paramref name="keySelector"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence to create a lookup from.</param>
    /// <param name="keySelector">A function to extract a key from each element.</param>
    /// <returns>An <see cref="ILookup{TKey, TElement}"/> that contains keys and associated elements.</returns>
    public static ILookup<TKey, T> ToLookup<T, TKey, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, TKey> keySelector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.ToLookup(keySelector, static item => item, null);

    /// <summary>
    /// Creates an <see cref="ILookup{TKey, TElement}"/> from a <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> according to a specified key selector function and key comparer.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TKey">The type of the key returned by <paramref name="keySelector"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence to create a lookup from.</param>
    /// <param name="keySelector">A function to extract a key from each element.</param>
    /// <param name="comparer">An <see cref="IEqualityComparer{T}"/> to compare keys, or <see langword="null"/> to use the default comparer.</param>
    /// <returns>An <see cref="ILookup{TKey, TElement}"/> that contains keys and associated elements.</returns>
    public static ILookup<TKey, T> ToLookup<T, TKey, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, TKey> keySelector,
        IEqualityComparer<TKey>? comparer)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.ToLookup(keySelector, static item => item, comparer);

    /// <summary>
    /// Creates an <see cref="ILookup{TKey, TElement}"/> from a <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> according to specified key selector and element selector functions.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TKey">The type of the key returned by <paramref name="keySelector"/>.</typeparam>
    /// <typeparam name="TElement">The type of the value returned by <paramref name="elementSelector"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence to create a lookup from.</param>
    /// <param name="keySelector">A function to extract a key from each element.</param>
    /// <param name="elementSelector">A transform function to produce a result element value from each element.</param>
    /// <returns>An <see cref="ILookup{TKey, TElement}"/> that contains values of type <typeparamref name="TElement"/> selected from the input sequence.</returns>
    public static ILookup<TKey, TElement> ToLookup<T, TKey, TElement, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, TKey> keySelector,
        Func<T, TElement> elementSelector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.ToLookup(keySelector, elementSelector, null);

    /// <summary>
    /// Creates an <see cref="ILookup{TKey, TElement}"/> from a <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> according to a specified key selector function, a comparer, and an element selector function.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TKey">The type of the key returned by <paramref name="keySelector"/>.</typeparam>
    /// <typeparam name="TElement">The type of the value returned by <paramref name="elementSelector"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence to create a lookup from.</param>
    /// <param name="keySelector">A function to extract a key from each element.</param>
    /// <param name="elementSelector">A transform function to produce a result element value from each element.</param>
    /// <param name="comparer">An <see cref="IEqualityComparer{T}"/> to compare keys, or <see langword="null"/> to use the default comparer.</param>
    /// <returns>An <see cref="ILookup{TKey, TElement}"/> that contains values of type <typeparamref name="TElement"/> selected from the input sequence.</returns>
    public static ILookup<TKey, TElement> ToLookup<T, TKey, TElement, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, TKey> keySelector,
        Func<T, TElement> elementSelector,
        IEqualityComparer<TKey>? comparer)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => VeloParallelTerminals.ToLookup<T, TKey, TElement, TSource, TEnumerator>(
            source.Source, source.Options, keySelector, elementSelector, comparer);
}
