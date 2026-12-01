using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

public readonly struct IntersectBySource<T, TKey, TSource, TEnumerator>
    : IVeloSource<T, IntersectByEnumerator<T, TKey, TEnumerator>>
    where TSource : struct, IVeloSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;
    private readonly IEnumerable<TKey> _second;
    private readonly Func<T, TKey> _keySelector;
    private readonly IEqualityComparer<TKey>? _comparer;

    public SequenceInfo Info => _source.Info.AfterWhere();

    internal IntersectBySource(
        TSource source,
        IEnumerable<TKey> second,
        Func<T, TKey> keySelector,
        IEqualityComparer<TKey>? comparer)
    {
        ArgumentNullException.ThrowIfNull(second);
        ArgumentNullException.ThrowIfNull(keySelector);
        _source = source;
        _second = second;
        _keySelector = keySelector;
        _comparer = comparer;
    }

    public IntersectByEnumerator<T, TKey, TEnumerator> GetEnumerator()
        => new(_source.GetEnumerator(), _second, _keySelector, _comparer);

    public int Count()
    {
        IntersectByEnumerator<T, TKey, TEnumerator> enumerator = GetEnumerator();
        return VeloTerminals.Count<T, IntersectByEnumerator<T, TKey, TEnumerator>>(ref enumerator);
    }
}
