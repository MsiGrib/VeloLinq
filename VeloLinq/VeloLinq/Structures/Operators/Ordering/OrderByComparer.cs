using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

/// <summary>
/// Represents the primary ordering comparer for an ordered sequence.
/// </summary>
/// <typeparam name="T">The type of elements being ordered.</typeparam>
/// <typeparam name="TKey">The type of the sort key.</typeparam>
public readonly struct OrderByComparer<T, TKey> : IOrderedComparer<T>
{
    private readonly Func<T, TKey> _keySelector;
    private readonly IComparer<TKey> _comparer;
    private readonly bool _descending;

    internal OrderByComparer(Func<T, TKey> keySelector, IComparer<TKey>? comparer, bool descending)
    {
        ArgumentNullException.ThrowIfNull(keySelector);
        _keySelector = keySelector;
        _comparer = comparer ?? Comparer<TKey>.Default;
        _descending = descending;
    }

    /// <inheritdoc />
    public IComparer<IndexedValue<T>> CreateKeyComparer(IndexedValue<T>[] items)
    {
        var keys = new TKey[items.Length];
        for (int i = 0; i < items.Length; i++)
            keys[i] = _keySelector(items[i].Value);
        return new CachedOrderByComparer<T, TKey>(keys, _comparer, _descending);
    }
}
