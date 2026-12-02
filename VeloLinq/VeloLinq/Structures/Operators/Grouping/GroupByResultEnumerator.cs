using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

/// <summary>
/// Enumerates projected results produced from each key group of an inner sequence.
/// </summary>
/// <typeparam name="T">The element type of the source sequence.</typeparam>
/// <typeparam name="TKey">The type of the grouping key.</typeparam>
/// <typeparam name="TElement">The type of elements in each grouping.</typeparam>
/// <typeparam name="TResult">The type of the projected result for each group.</typeparam>
/// <typeparam name="TEnumerator">The underlying enumerator type.</typeparam>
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

    /// <inheritdoc />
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

    /// <inheritdoc />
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

    /// <inheritdoc />
    public void Dispose()
    {
        if (!_innerDisposed)
        {
            _inner.Dispose();
            _innerDisposed = true;
        }
    }
}
