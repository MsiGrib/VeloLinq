using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

public readonly struct AggregateBySource<TSourceItem, TKey, TAccumulate, TSource, TEnumerator>
    : IVeloSource<KeyValuePair<TKey, TAccumulate>, AggregateByEnumerator<TSourceItem, TKey, TAccumulate, TEnumerator>>
    where TSource : struct, IVeloSource<TSourceItem, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<TSourceItem>
{
    private readonly TSource _source;
    private readonly Func<TSourceItem, TKey> _keySelector;
    private readonly Func<TKey, TAccumulate> _seedSelector;
    private readonly Func<TAccumulate, TSourceItem, TAccumulate> _accumulator;
    private readonly IEqualityComparer<TKey>? _comparer;

    public SequenceInfo Info
    {
        get
        {
            SequenceInfo info = _source.Info;
            bool empty = info.IsKnownEmpty || info.ExactCount == 0;

            return new SequenceInfo(
                empty ? 0 : null,
                info.UpperBound ?? info.ExactCount,
                false,
                empty,
                false
            );
        }
    }

    internal AggregateBySource(
        TSource source,
        Func<TSourceItem, TKey> keySelector,
        Func<TKey, TAccumulate> seedSelector,
        Func<TAccumulate, TSourceItem, TAccumulate> accumulator,
        IEqualityComparer<TKey>? comparer)
    {
        ArgumentNullException.ThrowIfNull(keySelector);
        ArgumentNullException.ThrowIfNull(seedSelector);
        ArgumentNullException.ThrowIfNull(accumulator);
        _source = source;
        _keySelector = keySelector;
        _seedSelector = seedSelector;
        _accumulator = accumulator;
        _comparer = comparer;
    }

    public AggregateByEnumerator<TSourceItem, TKey, TAccumulate, TEnumerator> GetEnumerator()
        => new(_source.GetEnumerator(), _keySelector, _seedSelector, _accumulator, _comparer);

    public int Count()
    {
        AggregateByEnumerator<TSourceItem, TKey, TAccumulate, TEnumerator> enumerator = GetEnumerator();
        return VeloTerminals.Count<KeyValuePair<TKey, TAccumulate>,
            AggregateByEnumerator<TSourceItem, TKey, TAccumulate, TEnumerator>>(ref enumerator);
    }
}
