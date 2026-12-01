using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Operators;

namespace VeloLinq.Extensions;

public static partial class VeloExtensions
{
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
