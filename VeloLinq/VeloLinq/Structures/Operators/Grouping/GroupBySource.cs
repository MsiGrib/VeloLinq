using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

public readonly struct GroupBySource<T, TKey, TElement, TSource, TEnumerator>
    : IVeloSource<IGrouping<TKey, TElement>, GroupByEnumerator<T, TKey, TElement, TEnumerator>>
    where TSource : struct, IVeloSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;
    private readonly Func<T, TKey> _keySelector;
    private readonly Func<T, TElement> _elementSelector;
    private readonly IEqualityComparer<TKey>? _comparer;

    public SequenceInfo Info
    {
        get
        {
            SequenceInfo info = _source.Info;
            return new SequenceInfo((info.IsKnownEmpty || info.ExactCount == 0) ? 0 : null, info.UpperBound ?? info.ExactCount, false, info.IsKnownEmpty || info.ExactCount == 0, false);
        }
    }

    internal GroupBySource(TSource source, Func<T, TKey> keySelector, Func<T, TElement> elementSelector, IEqualityComparer<TKey>? comparer)
    {
        ArgumentNullException.ThrowIfNull(keySelector);
        ArgumentNullException.ThrowIfNull(elementSelector);
        _source = source;
        _keySelector = keySelector;
        _elementSelector = elementSelector;
        _comparer = comparer;
    }

    public GroupByEnumerator<T, TKey, TElement, TEnumerator> GetEnumerator()
        => new(_source.GetEnumerator(), _keySelector, _elementSelector, _comparer);

    public int Count()
    {
        GroupByEnumerator<T, TKey, TElement, TEnumerator> enumerator = GetEnumerator();
        return VeloTerminals.Count<IGrouping<TKey, TElement>, GroupByEnumerator<T, TKey, TElement, TEnumerator>>(ref enumerator);
    }
}
