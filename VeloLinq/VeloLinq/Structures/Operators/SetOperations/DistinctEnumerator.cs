using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

/// <summary>
/// Enumerates distinct elements from an inner sequence using an equality comparer.
/// </summary>
/// <typeparam name="T">The type of elements in the sequence.</typeparam>
/// <typeparam name="TEnumerator">The underlying enumerator type.</typeparam>
public struct DistinctEnumerator<T, TEnumerator> : IVeloEnumerator<T>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private TEnumerator _inner;
    private readonly IEqualityComparer<T> _comparer;
    private HashSet<T>? _seen;

    /// <inheritdoc />
    public T Current { get; private set; }

    internal DistinctEnumerator(TEnumerator inner, IEqualityComparer<T> comparer)
    {
        _inner = inner;
        _comparer = comparer;
        _seen = null;
        Current = default!;
    }

    /// <inheritdoc />
    public bool MoveNext()
    {
        _seen ??= [with(_comparer)];
        while (_inner.MoveNext())
        {
            T candidate = _inner.Current;
            if (!_seen.Add(candidate))
                continue;

            Current = candidate;
            return true;
        }

        return false;
    }

    /// <inheritdoc />
    public void Dispose() => _inner.Dispose();
}
