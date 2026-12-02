using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Operators;

namespace VeloLinq.Extensions;

public static partial class VeloExtensions
{
    /// <summary>
    /// Counts the occurrences of each key extracted from the elements of a sequence.
    /// </summary>
    /// <typeparam name="TSourceItem">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TKey">The type of the key returned by <paramref name="keySelector"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">The sequence whose elements to count by key.</param>
    /// <param name="keySelector">A function to extract the key for each element.</param>
    /// <param name="keyComparer">An optional <see cref="IEqualityComparer{T}"/> to compare keys.</param>
    /// <returns>A sequence of key-count pairs.</returns>
    /// <example>
    /// <code>
    /// var counts = new[] { "a", "b", "a" }.AsVelo().CountBy(x =&gt; x).ToArray();
    /// </code>
    /// </example>
    public static
        VeloSequence<KeyValuePair<TKey, int>,
        AggregateBySource<TSourceItem, TKey, int, TSource, TEnumerator>,
        AggregateByEnumerator<TSourceItem, TKey, int, TEnumerator>>
        CountBy<TSourceItem, TKey, TSource, TEnumerator>(
            this VeloSequence<TSourceItem, TSource, TEnumerator> source,
            Func<TSourceItem, TKey> keySelector,
            IEqualityComparer<TKey>? keyComparer = null)
            where TSource : struct, IVeloSource<TSourceItem, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<TSourceItem>
        => new(
            new AggregateBySource<TSourceItem, TKey, int, TSource, TEnumerator>(
                source.Source,
                keySelector,
                static _ => 0,
                static (count, _) => checked(count + 1),
                keyComparer));

    /// <summary>
    /// Applies an accumulator function over a sequence grouped by key, using a factory to create each key's initial accumulator value.
    /// </summary>
    /// <typeparam name="TSourceItem">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TKey">The type of the key returned by <paramref name="keySelector"/>.</typeparam>
    /// <typeparam name="TAccumulate">The type of the accumulator value.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">The sequence to aggregate by key.</param>
    /// <param name="keySelector">A function to extract the key for each element.</param>
    /// <param name="seedSelector">A function to produce the initial accumulator value for a key.</param>
    /// <param name="func">An accumulator function to invoke on each element.</param>
    /// <param name="keyComparer">An optional <see cref="IEqualityComparer{T}"/> to compare keys.</param>
    /// <returns>A sequence of key and accumulated-value pairs.</returns>
    /// <example>
    /// <code>
    /// var totals = new[] { ("a", 2), ("a", 3) }.AsVelo().AggregateBy(x =&gt; x.Item1, _ =&gt; 0, (acc, x) =&gt; acc + x.Item2);
    /// </code>
    /// </example>
    public static
        VeloSequence<KeyValuePair<TKey, TAccumulate>,
        AggregateBySource<TSourceItem, TKey, TAccumulate, TSource, TEnumerator>,
        AggregateByEnumerator<TSourceItem, TKey, TAccumulate, TEnumerator>>
        AggregateBy<TSourceItem, TKey, TAccumulate, TSource, TEnumerator>(
            this VeloSequence<TSourceItem, TSource, TEnumerator> source,
            Func<TSourceItem, TKey> keySelector,
            Func<TKey, TAccumulate> seedSelector,
            Func<TAccumulate, TSourceItem, TAccumulate> func,
            IEqualityComparer<TKey>? keyComparer = null)
            where TSource : struct, IVeloSource<TSourceItem, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<TSourceItem>
        => new(
            new AggregateBySource<TSourceItem, TKey, TAccumulate, TSource, TEnumerator>(
                source.Source,
                keySelector,
                seedSelector,
                func,
                keyComparer));

    /// <summary>
    /// Applies an accumulator function over a sequence grouped by key, using a constant initial accumulator value.
    /// </summary>
    /// <typeparam name="TSourceItem">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TKey">The type of the key returned by <paramref name="keySelector"/>.</typeparam>
    /// <typeparam name="TAccumulate">The type of the accumulator value.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">The sequence to aggregate by key.</param>
    /// <param name="keySelector">A function to extract the key for each element.</param>
    /// <param name="seed">The initial accumulator value for each key.</param>
    /// <param name="func">An accumulator function to invoke on each element.</param>
    /// <param name="keyComparer">An optional <see cref="IEqualityComparer{T}"/> to compare keys.</param>
    /// <returns>A sequence of key and accumulated-value pairs.</returns>
    public static
        VeloSequence<KeyValuePair<TKey, TAccumulate>,
        AggregateBySource<TSourceItem, TKey, TAccumulate, TSource, TEnumerator>,
        AggregateByEnumerator<TSourceItem, TKey, TAccumulate, TEnumerator>>
        AggregateBy<TSourceItem, TKey, TAccumulate, TSource, TEnumerator>(
            this VeloSequence<TSourceItem, TSource, TEnumerator> source,
            Func<TSourceItem, TKey> keySelector,
            TAccumulate seed,
            Func<TAccumulate, TSourceItem, TAccumulate> func,
            IEqualityComparer<TKey>? keyComparer = null)
            where TSource : struct, IVeloSource<TSourceItem, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<TSourceItem>
        => new(
            new AggregateBySource<TSourceItem, TKey, TAccumulate, TSource, TEnumerator>(
                source.Source,
                keySelector,
                _ => seed,
                func,
                keyComparer));
}
