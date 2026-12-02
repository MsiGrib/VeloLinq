using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

/// <summary>
/// Enumerates distinct elements from an inner sequence according to a key selector.
/// </summary>
/// <typeparam name="T">The type of elements in the sequence.</typeparam>
/// <typeparam name="TKey">The type of the key used to determine uniqueness.</typeparam>
/// <typeparam name="TEnumerator">The underlying enumerator type.</typeparam>
public struct DistinctByEnumerator<T, TKey, TEnumerator> : IVeloEnumerator<T>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private TEnumerator _inner;
    private readonly Func<T, TKey> _keySelector;
    private readonly IEqualityComparer<TKey>? _comparer;
    private HashSet<TKey>? _keys;
    /// <inheritdoc />
    public T Current { get; private set; }
    internal DistinctByEnumerator(TEnumerator inner, Func<T, TKey> keySelector, IEqualityComparer<TKey>? comparer)
    {
        _inner = inner;
        _keySelector = keySelector;
        _comparer = comparer;
        _keys = null;
        Current = default!;
    }
    /// <inheritdoc />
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
    /// <inheritdoc />
    public void Dispose() => _inner.Dispose();
}
