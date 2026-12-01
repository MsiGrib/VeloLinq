using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

internal sealed class CachedThenByComparer<T, TKey> : IComparer<IndexedValue<T>>
{
    private readonly IComparer<IndexedValue<T>> _previous;
    private readonly TKey[] _keys;
    private readonly IComparer<TKey> _comparer;
    private readonly bool _descending;

    internal CachedThenByComparer(
        IComparer<IndexedValue<T>> previous,
        TKey[] keys,
        IComparer<TKey> comparer,
        bool descending)
    {
        _previous = previous;
        _keys = keys;
        _comparer = comparer;
        _descending = descending;
    }

    public int Compare(IndexedValue<T> x, IndexedValue<T> y)
    {
        int primary = _previous.Compare(x, y);
        if (primary != 0)
            return primary;

        int result = _comparer.Compare(_keys[x.Index], _keys[y.Index]);
        return _descending ? (result > 0 ? -1 : result < 0 ? 1 : 0) : result;
    }
}
