using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

public readonly struct DistinctBySource<T, TKey, TSource, TEnumerator>
    : IVeloSource<T, DistinctByEnumerator<T, TKey, TEnumerator>>
    where TSource : struct, IVeloSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;
    private readonly Func<T, TKey> _keySelector;
    private readonly IEqualityComparer<TKey>? _comparer;
    public SequenceInfo Info => _source.Info.AfterDistinct();
    internal DistinctBySource(TSource source, Func<T, TKey> keySelector, IEqualityComparer<TKey>? comparer)
    {
        ArgumentNullException.ThrowIfNull(keySelector);
        _source = source;
        _keySelector = keySelector;
        _comparer = comparer;
    }
    public DistinctByEnumerator<T, TKey, TEnumerator> GetEnumerator()
        => new(_source.GetEnumerator(), _keySelector, _comparer);
    public int Count()
    {
        var enumerator = GetEnumerator();
        return VeloTerminals.Count<T, DistinctByEnumerator<T, TKey, TEnumerator>>(ref enumerator);
    }
}

public struct DistinctByEnumerator<T, TKey, TEnumerator> : IVeloEnumerator<T>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private TEnumerator _inner;
    private readonly Func<T, TKey> _keySelector;
    private readonly IEqualityComparer<TKey>? _comparer;
    private HashSet<TKey>? _keys;
    public T Current { get; private set; }
    internal DistinctByEnumerator(TEnumerator inner, Func<T, TKey> keySelector, IEqualityComparer<TKey>? comparer)
    {
        _inner = inner;
        _keySelector = keySelector;
        _comparer = comparer;
        _keys = null;
        Current = default!;
    }
    public bool MoveNext()
    {
        _keys ??= new HashSet<TKey>(_comparer);
        while (_inner.MoveNext())
        {
            T candidate = _inner.Current;
            if (!_keys.Add(_keySelector(candidate)))
                continue;
            Current = candidate;
            return true;
        }
        return false;
    }
    public void Dispose() => _inner.Dispose();
}
