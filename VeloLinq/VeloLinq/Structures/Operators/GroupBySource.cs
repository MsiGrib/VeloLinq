using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

public readonly struct GroupBySource<T, TKey, TElement, TSource, TEnumerator>
    : IVeloSource<IGrouping<TKey, TElement>, GroupByEnumerator<T, TKey, TElement, TEnumerator>>
    where TSource : struct, IVeloSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;
    private readonly Func<T, TKey> _keySelector;
    private readonly Func<T, TElement> _elementSelector;
    private readonly IEqualityComparer<TKey>? _comparer;

    public SequenceInfo Info
    {
        get
        {
            SequenceInfo info = _source.Info;
            return new SequenceInfo((info.IsKnownEmpty || info.ExactCount == 0) ? 0 : null, info.UpperBound ?? info.ExactCount, false, info.IsKnownEmpty || info.ExactCount == 0, false);
        }
    }

    internal GroupBySource(TSource source, Func<T, TKey> keySelector, Func<T, TElement> elementSelector, IEqualityComparer<TKey>? comparer)
    {
        ArgumentNullException.ThrowIfNull(keySelector);
        ArgumentNullException.ThrowIfNull(elementSelector);
        _source = source;
        _keySelector = keySelector;
        _elementSelector = elementSelector;
        _comparer = comparer;
    }

    public GroupByEnumerator<T, TKey, TElement, TEnumerator> GetEnumerator()
        => new(_source.GetEnumerator(), _keySelector, _elementSelector, _comparer);

    public int Count()
    {
        var enumerator = GetEnumerator();
        return VeloTerminals.Count<IGrouping<TKey, TElement>, GroupByEnumerator<T, TKey, TElement, TEnumerator>>(ref enumerator);
    }
}

public struct GroupByEnumerator<T, TKey, TElement, TEnumerator>
    : IVeloEnumerator<IGrouping<TKey, TElement>>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private TEnumerator _inner;
    private readonly Func<T, TKey> _keySelector;
    private readonly Func<T, TElement> _elementSelector;
    private readonly IEqualityComparer<TKey>? _comparer;
    private IReadOnlyList<VeloGrouping<TKey, TElement>>? _groups;
    private int _index;
    private bool _innerDisposed;

    public IGrouping<TKey, TElement> Current { get; private set; }

    internal GroupByEnumerator(TEnumerator inner, Func<T, TKey> keySelector, Func<T, TElement> elementSelector, IEqualityComparer<TKey>? comparer)
    {
        _inner = inner;
        _keySelector = keySelector;
        _elementSelector = elementSelector;
        _comparer = comparer;
        _groups = null;
        _index = -1;
        _innerDisposed = false;
        Current = default!;
    }

    public bool MoveNext()
    {
        if (_groups is null)
        {
            LookupCache<TKey, TElement> lookup = new(_comparer);
            try
            {
                while (_inner.MoveNext())
                {
                    T item = _inner.Current;
                    lookup.Add(_keySelector(item), _elementSelector(item));
                }
            }
            finally
            {
                _inner.Dispose();
                _innerDisposed = true;
            }
            _groups = lookup.Groups;
        }

        int next = _index + 1;
        if (next >= _groups.Count)
        {
            _index = _groups.Count;
            return false;
        }

        _index = next;
        Current = _groups[_index];
        return true;
    }

    public void Dispose()
    {
        if (!_innerDisposed)
        {
            _inner.Dispose();
            _innerDisposed = true;
        }
    }
}
