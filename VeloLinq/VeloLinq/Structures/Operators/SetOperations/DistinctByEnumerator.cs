using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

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
        _keys ??= [with(_comparer)];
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
