using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

public readonly struct GroupByResultSource<T, TKey, TElement, TResult, TSource, TEnumerator>
    : IVeloSource<TResult, GroupByResultEnumerator<T, TKey, TElement, TResult, TEnumerator>>
    where TSource : struct, IVeloSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;
    private readonly Func<T, TKey> _keySelector;
    private readonly Func<T, TElement> _elementSelector;
    private readonly Func<TKey, IEnumerable<TElement>, TResult> _resultSelector;
    private readonly IEqualityComparer<TKey>? _comparer;

    public SequenceInfo Info
    {
        get
        {
            SequenceInfo info = _source.Info;
            return new SequenceInfo((info.IsKnownEmpty || info.ExactCount == 0) ? 0 : null, info.UpperBound ?? info.ExactCount, false, info.IsKnownEmpty || info.ExactCount == 0, false);
        }
    }

    internal GroupByResultSource(
        TSource source,
        Func<T, TKey> keySelector,
        Func<T, TElement> elementSelector,
        Func<TKey, IEnumerable<TElement>, TResult> resultSelector,
        IEqualityComparer<TKey>? comparer)
    {
        ArgumentNullException.ThrowIfNull(keySelector);
        ArgumentNullException.ThrowIfNull(elementSelector);
        ArgumentNullException.ThrowIfNull(resultSelector);
        _source = source;
        _keySelector = keySelector;
        _elementSelector = elementSelector;
        _resultSelector = resultSelector;
        _comparer = comparer;
    }

    public GroupByResultEnumerator<T, TKey, TElement, TResult, TEnumerator> GetEnumerator()
        => new(_source.GetEnumerator(), _keySelector, _elementSelector, _resultSelector, _comparer);

    public int Count()
    {
        LookupCache<TKey, TElement> lookup = new(_comparer);
        TEnumerator enumerator = _source.GetEnumerator();
        try
        {
            while (enumerator.MoveNext())
            {
                T item = enumerator.Current;
                lookup.Add(_keySelector(item), _elementSelector(item));
            }
        }
        finally
        {
            enumerator.Dispose();
        }
        return lookup.Groups.Count;
    }
}

public struct GroupByResultEnumerator<T, TKey, TElement, TResult, TEnumerator> : IVeloEnumerator<TResult>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private TEnumerator _inner;
    private readonly Func<T, TKey> _keySelector;
    private readonly Func<T, TElement> _elementSelector;
    private readonly Func<TKey, IEnumerable<TElement>, TResult> _resultSelector;
    private readonly IEqualityComparer<TKey>? _comparer;
    private IReadOnlyList<VeloGrouping<TKey, TElement>>? _groups;
    private int _index;
    private bool _innerDisposed;

    public TResult Current { get; private set; }

    internal GroupByResultEnumerator(
        TEnumerator inner,
        Func<T, TKey> keySelector,
        Func<T, TElement> elementSelector,
        Func<TKey, IEnumerable<TElement>, TResult> resultSelector,
        IEqualityComparer<TKey>? comparer)
    {
        _inner = inner;
        _keySelector = keySelector;
        _elementSelector = elementSelector;
        _resultSelector = resultSelector;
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
        VeloGrouping<TKey, TElement> group = _groups[_index];
        Current = _resultSelector(group.Key, group);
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
