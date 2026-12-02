using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

/// <summary>
/// Enumerates distinct elements from an inner sequence that are also present in a second sequence.
/// </summary>
/// <typeparam name="T">The type of elements in the sequence.</typeparam>
/// <typeparam name="TEnumerator">The underlying enumerator type.</typeparam>
public struct IntersectEnumerator<T, TEnumerator> : IVeloEnumerator<T>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private TEnumerator _inner;
    private readonly IEnumerable<T> _second;
    private readonly IEqualityComparer<T> _comparer;
    private HashSet<T>? _remaining;
    /// <inheritdoc />
    public T Current { get; private set; }
    internal IntersectEnumerator(TEnumerator inner, IEnumerable<T> second, IEqualityComparer<T> comparer)
    {
        _inner = inner;
        _second = second;
        _comparer = comparer;
        _remaining = null;
        Current = default!;
    }
    /// <inheritdoc />
    public bool MoveNext()
    {
        _remaining ??= new HashSet<T>(_second, _comparer);
        while (_inner.MoveNext())
        {
            T candidate = _inner.Current;
            if (_remaining.Remove(candidate))
            {
                Current = candidate;
                return true;
            }
        }
        return false;
    }
    /// <inheritdoc />
    public void Dispose() => _inner.Dispose();
}
