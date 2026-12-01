using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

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
