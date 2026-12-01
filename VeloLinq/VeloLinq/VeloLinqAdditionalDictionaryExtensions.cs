using System.Collections.Generic;
using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Extensions;

public static partial class VeloExtensions
{
    /// <summary>
    /// Creates a dictionary from key/value pairs using the default key comparer.
    /// </summary>
    public static Dictionary<TKey, TValue> ToDictionary<TKey, TValue, TSource, TEnumerator>(
        this VeloSequence<KeyValuePair<TKey, TValue>, TSource, TEnumerator> source)
        where TKey : notnull
        where TSource : struct, IVeloSource<KeyValuePair<TKey, TValue>, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<KeyValuePair<TKey, TValue>>
        => ToDictionaryCore(source, comparer: null);

    /// <summary>
    /// Creates a dictionary from key/value pairs using the supplied key comparer.
    /// </summary>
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
    public static Dictionary<TKey, TValue> ToDictionary<TKey, TValue, TSource, TEnumerator>(
        this VeloSequence<(TKey Key, TValue Value), TSource, TEnumerator> source)
        where TKey : notnull
        where TSource : struct, IVeloSource<(TKey Key, TValue Value), TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<(TKey Key, TValue Value)>
        => ToDictionaryTupleCore(source, comparer: null);

    /// <summary>
    /// Creates a dictionary from key/value tuples using the supplied key comparer.
    /// </summary>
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
            : new Dictionary<TKey, TValue>(comparer);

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
            : new Dictionary<TKey, TValue>(comparer);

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
