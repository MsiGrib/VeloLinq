using System.Collections.Generic;
using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Extensions;

public static partial class VeloExtensions
{
    /// <summary>
    /// Creates a dictionary from key/value pairs using the default key comparer.
    /// </summary>
    /// <typeparam name="TKey">The type of the dictionary keys.</typeparam>
    /// <typeparam name="TValue">The type of the dictionary values.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">The sequence of key/value pairs to materialize into a dictionary.</param>
    /// <returns>A <see cref="Dictionary{TKey, TValue}"/> containing the keys and values from <paramref name="source"/>.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="source"/> contains duplicate keys.</exception>
    /// <example>
    /// <code>
    /// var dict = new[] { KeyValuePair.Create("a", 1), KeyValuePair.Create("b", 2) }.AsVelo().ToDictionary();
    /// </code>
    /// </example>
    public static Dictionary<TKey, TValue> ToDictionary<TKey, TValue, TSource, TEnumerator>(
        this VeloSequence<KeyValuePair<TKey, TValue>, TSource, TEnumerator> source)
        where TKey : notnull
        where TSource : struct, IVeloSource<KeyValuePair<TKey, TValue>, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<KeyValuePair<TKey, TValue>>
        => ToDictionaryCore(source, comparer: null);

    /// <summary>
    /// Creates a dictionary from key/value pairs using the supplied key comparer.
    /// </summary>
    /// <typeparam name="TKey">The type of the dictionary keys.</typeparam>
    /// <typeparam name="TValue">The type of the dictionary values.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">The sequence of key/value pairs to materialize into a dictionary.</param>
    /// <param name="comparer">The <see cref="IEqualityComparer{T}"/> implementation to use when comparing keys, or <see langword="null"/> to use the default comparer.</param>
    /// <returns>A <see cref="Dictionary{TKey, TValue}"/> containing the keys and values from <paramref name="source"/>.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="source"/> contains duplicate keys according to <paramref name="comparer"/>.</exception>
    public static Dictionary<TKey, TValue> ToDictionary<TKey, TValue, TSource, TEnumerator>(
        this VeloSequence<KeyValuePair<TKey, TValue>, TSource, TEnumerator> source,
        IEqualityComparer<TKey>? comparer)
        where TKey : notnull
        where TSource : struct, IVeloSource<KeyValuePair<TKey, TValue>, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<KeyValuePair<TKey, TValue>>
        => ToDictionaryCore(source, comparer);

    /// <summary>
    /// Creates a dictionary from key/value tuples using the default key comparer.
    /// </summary>
    /// <typeparam name="TKey">The type of the dictionary keys.</typeparam>
    /// <typeparam name="TValue">The type of the dictionary values.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">The sequence of key/value tuples to materialize into a dictionary.</param>
    /// <returns>A <see cref="Dictionary{TKey, TValue}"/> containing the keys and values from <paramref name="source"/>.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="source"/> contains duplicate keys.</exception>
    public static Dictionary<TKey, TValue> ToDictionary<TKey, TValue, TSource, TEnumerator>(
        this VeloSequence<(TKey Key, TValue Value), TSource, TEnumerator> source)
        where TKey : notnull
        where TSource : struct, IVeloSource<(TKey Key, TValue Value), TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<(TKey Key, TValue Value)>
        => ToDictionaryTupleCore(source, comparer: null);

    /// <summary>
    /// Creates a dictionary from key/value tuples using the supplied key comparer.
    /// </summary>
    /// <typeparam name="TKey">The type of the dictionary keys.</typeparam>
    /// <typeparam name="TValue">The type of the dictionary values.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">The sequence of key/value tuples to materialize into a dictionary.</param>
    /// <param name="comparer">The <see cref="IEqualityComparer{T}"/> implementation to use when comparing keys, or <see langword="null"/> to use the default comparer.</param>
    /// <returns>A <see cref="Dictionary{TKey, TValue}"/> containing the keys and values from <paramref name="source"/>.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="source"/> contains duplicate keys according to <paramref name="comparer"/>.</exception>
    public static Dictionary<TKey, TValue> ToDictionary<TKey, TValue, TSource, TEnumerator>(
        this VeloSequence<(TKey Key, TValue Value), TSource, TEnumerator> source,
        IEqualityComparer<TKey>? comparer)
        where TKey : notnull
        where TSource : struct, IVeloSource<(TKey Key, TValue Value), TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<(TKey Key, TValue Value)>
        => ToDictionaryTupleCore(source, comparer);

    private static Dictionary<TKey, TValue> ToDictionaryCore<TKey, TValue, TSource, TEnumerator>(
        VeloSequence<KeyValuePair<TKey, TValue>, TSource, TEnumerator> source,
        IEqualityComparer<TKey>? comparer)
        where TKey : notnull
        where TSource : struct, IVeloSource<KeyValuePair<TKey, TValue>, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<KeyValuePair<TKey, TValue>>
    {
        Dictionary<TKey, TValue> result = source.Info.ExactCount is int count
            ? new Dictionary<TKey, TValue>(count, comparer)
            : [with(comparer)];

        TEnumerator enumerator = source.GetEnumerator();

        try
        {
            while (enumerator.MoveNext())
            {
                KeyValuePair<TKey, TValue> pair = enumerator.Current;
                result.Add(pair.Key, pair.Value);
            }

            return result;
        }
        finally
        {
            enumerator.Dispose();
        }
    }

    private static Dictionary<TKey, TValue> ToDictionaryTupleCore<TKey, TValue, TSource, TEnumerator>(
        VeloSequence<(TKey Key, TValue Value), TSource, TEnumerator> source,
        IEqualityComparer<TKey>? comparer)
        where TKey : notnull
        where TSource : struct, IVeloSource<(TKey Key, TValue Value), TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<(TKey Key, TValue Value)>
    {
        Dictionary<TKey, TValue> result = source.Info.ExactCount is int count
            ? new Dictionary<TKey, TValue>(count, comparer)
            : [with(comparer)];

        TEnumerator enumerator = source.GetEnumerator();

        try
        {
            while (enumerator.MoveNext())
            {
                (TKey key, TValue value) = enumerator.Current;
                result.Add(key, value);
            }

            return result;
        }
        finally
        {
            enumerator.Dispose();
        }
    }
}
