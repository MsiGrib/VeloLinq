using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

/// <summary>
/// Enumerates distinct elements from an inner sequence whose keys are present in a second key sequence.
/// </summary>
/// <typeparam name="T">The type of elements in the sequence.</typeparam>
/// <typeparam name="TKey">The type of the key used to compare elements.</typeparam>
/// <typeparam name="TEnumerator">The underlying enumerator type.</typeparam>
public struct IntersectByEnumerator<T, TKey, TEnumerator> : IVeloEnumerator<T>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private TEnumerator _inner;
    private readonly IEnumerable<TKey> _second;
    private readonly Func<T, TKey> _keySelector;
    private readonly IEqualityComparer<TKey>? _comparer;
    private HashSet<TKey>? _remaining;

    /// <inheritdoc />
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

    /// <inheritdoc />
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

    /// <inheritdoc />
    public void Dispose() => _inner.Dispose();
}
