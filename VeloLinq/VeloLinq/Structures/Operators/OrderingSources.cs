using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

public interface IOrderedComparer<T>
{
    IComparer<IndexedValue<T>> CreateKeyComparer(IndexedValue<T>[] items);
}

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

    public IComparer<IndexedValue<T>> CreateKeyComparer(IndexedValue<T>[] items)
    {
        TKey[] keys = new TKey[items.Length];
        for (int i = 0; i < items.Length; i++)
            keys[i] = _keySelector(items[i].Value);
        return new CachedOrderByComparer<T, TKey>(keys, _comparer, _descending);
    }
}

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
        TKey[] keys = new TKey[items.Length];
        for (int i = 0; i < items.Length; i++)
            keys[i] = _keySelector(items[i].Value);
        return new CachedThenByComparer<T, TKey>(previous, keys, _comparer, _descending);
    }
}

public struct IndexedValue<T>
{
    internal T Value;
    internal int Index;
    internal IndexedValue(T value, int index) { Value = value; Index = index; }
}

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

internal sealed class StableIndexComparer<T> : IComparer<IndexedValue<T>>
{
    private readonly IComparer<IndexedValue<T>> _inner;
    internal StableIndexComparer(IComparer<IndexedValue<T>> inner) => _inner = inner;

    public int Compare(IndexedValue<T> x, IndexedValue<T> y)
    {
        int result = _inner.Compare(x, y);
        return result != 0 ? result : x.Index.CompareTo(y.Index);
    }
}

public readonly struct OrderedSource<T, TSource, TEnumerator, TComparer>
    : IVeloSource<T, OrderedEnumerator<T, TSource, TEnumerator, TComparer>>
    where TSource : struct, IVeloSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
    where TComparer : struct, IOrderedComparer<T>
{
    private readonly TSource _source;
    private readonly TComparer _comparer;

    internal TSource InnerSource => _source;
    internal TComparer Comparer => _comparer;

    public SequenceInfo Info
    {
        get
        {
            SequenceInfo info = _source.Info;
            return new SequenceInfo(info.ExactCount, info.UpperBound, false, info.IsKnownEmpty || info.ExactCount == 0, false);
        }
    }

    internal OrderedSource(TSource source, TComparer comparer)
    {
        _source = source;
        _comparer = comparer;
    }

    public OrderedEnumerator<T, TSource, TEnumerator, TComparer> GetEnumerator()
        => new(_source, _comparer);

    public int Count() => _source.Count();
}

public struct OrderedEnumerator<T, TSource, TEnumerator, TComparer> : IVeloEnumerator<T>
    where TSource : struct, IVeloSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
    where TComparer : struct, IOrderedComparer<T>
{
    private readonly TSource _source;
    private readonly TComparer _comparer;
    private IndexedValue<T>[]? _items;
    private int _index;

    public T Current => _items![_index].Value;

    internal OrderedEnumerator(TSource source, TComparer comparer)
    {
        _source = source;
        _comparer = comparer;
        _items = null;
        _index = -1;
    }

    public bool MoveNext()
    {
        if (_items is null)
        {
            List<IndexedValue<T>> buffer = new(_source.Info.ExactCount ?? 0);
            TEnumerator enumerator = _source.GetEnumerator();
            int itemIndex = 0;
            try
            {
                while (enumerator.MoveNext())
                {
                    buffer.Add(new IndexedValue<T>(enumerator.Current, itemIndex));
                    itemIndex = checked(itemIndex + 1);
                }
            }
            finally
            {
                enumerator.Dispose();
            }

            IndexedValue<T>[] items = buffer.ToArray();
            IComparer<IndexedValue<T>> comparer = _comparer.CreateKeyComparer(items);
            Array.Sort(items, new StableIndexComparer<T>(comparer));
            _items = items;
        }

        int next = _index + 1;
        if (next >= _items.Length)
        {
            _index = _items.Length;
            return false;
        }

        _index = next;
        return true;
    }

    public void Dispose() { }
}
