using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

public struct ExceptEnumerator<T, TEnumerator> : IVeloEnumerator<T>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private TEnumerator _inner;
    private readonly IEnumerable<T> _second;
    private readonly IEqualityComparer<T> _comparer;
    private HashSet<T>? _seen;
    public T Current { get; private set; }
    internal ExceptEnumerator(TEnumerator inner, IEnumerable<T> second, IEqualityComparer<T> comparer)
    {
        _inner = inner;
        _second = second;
        _comparer = comparer;
        _seen = null;
        Current = default!;
    }
    public bool MoveNext()
    {
        _seen ??= new HashSet<T>(_second, _comparer);
        while (_inner.MoveNext())
        {
            T candidate = _inner.Current;
            if (_seen.Add(candidate))
            {
                Current = candidate;
                return true;
            }
        }
        return false;
    }
    public void Dispose() => _inner.Dispose();
}
