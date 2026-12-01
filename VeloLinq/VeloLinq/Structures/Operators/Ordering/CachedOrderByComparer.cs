using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

internal sealed class CachedOrderByComparer<T, TKey> : IComparer<IndexedValue<T>>
{
    private readonly TKey[] _keys;
    private readonly IComparer<TKey> _comparer;
    private readonly bool _descending;

    internal CachedOrderByComparer(TKey[] keys, IComparer<TKey> comparer, bool descending)
    {
        _keys = keys;
        _comparer = comparer;
        _descending = descending;
    }

    public int Compare(IndexedValue<T> x, IndexedValue<T> y)
    {
        int result = _comparer.Compare(_keys[x.Index], _keys[y.Index]);
        return _descending ? ReverseSign(result) : result;
    }

    private static int ReverseSign(int value) => value > 0 ? -1 : value < 0 ? 1 : 0;
}
