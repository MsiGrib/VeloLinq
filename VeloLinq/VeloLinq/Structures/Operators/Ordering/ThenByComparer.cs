using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

public readonly struct ThenByComparer<T, TKey, TPreviousComparer> : IOrderedComparer<T>
    where TPreviousComparer : struct, IOrderedComparer<T>
{
    private readonly TPreviousComparer _previous;
    private readonly Func<T, TKey> _keySelector;
    private readonly IComparer<TKey> _comparer;
    private readonly bool _descending;

    internal ThenByComparer(TPreviousComparer previous, Func<T, TKey> keySelector, IComparer<TKey>? comparer, bool descending)
    {
        ArgumentNullException.ThrowIfNull(keySelector);
        _previous = previous;
        _keySelector = keySelector;
        _comparer = comparer ?? Comparer<TKey>.Default;
        _descending = descending;
    }

    public IComparer<IndexedValue<T>> CreateKeyComparer(IndexedValue<T>[] items)
    {
        IComparer<IndexedValue<T>> previous = _previous.CreateKeyComparer(items);
        var keys = new TKey[items.Length];
        for (int i = 0; i < items.Length; i++)
            keys[i] = _keySelector(items[i].Value);
        return new CachedThenByComparer<T, TKey>(previous, keys, _comparer, _descending);
    }
}
