using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

public struct IntersectByEnumerator<T, TKey, TEnumerator> : IVeloEnumerator<T>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private TEnumerator _inner;
    private readonly IEnumerable<TKey> _second;
    private readonly Func<T, TKey> _keySelector;
    private readonly IEqualityComparer<TKey>? _comparer;
    private HashSet<TKey>? _remaining;

    public T Current { get; private set; }

    internal IntersectByEnumerator(
        TEnumerator inner,
        IEnumerable<TKey> second,
        Func<T, TKey> keySelector,
        IEqualityComparer<TKey>? comparer)
    {
        _inner = inner;
        _second = second;
        _keySelector = keySelector;
        _comparer = comparer;
        _remaining = null;
        Current = default!;
    }

    public bool MoveNext()
    {
        _remaining ??= new HashSet<TKey>(_second, _comparer);
        while (_inner.MoveNext())
        {
            T item = _inner.Current;
            if (_remaining.Remove(_keySelector(item)))
            {
                Current = item;
                return true;
            }
        }
        return false;
    }

    public void Dispose() => _inner.Dispose();
}
