using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

/// <summary>
/// Enumerates the results of a left outer join between an outer sequence and an inner sequence.
/// </summary>
/// <typeparam name="TOuter">The element type of the outer sequence.</typeparam>
/// <typeparam name="TInner">The element type of the inner sequence.</typeparam>
/// <typeparam name="TKey">The type of the join key.</typeparam>
/// <typeparam name="TResult">The type of the projected result elements.</typeparam>
/// <typeparam name="TOuterEnumerator">The enumerator type for the outer sequence.</typeparam>
/// <typeparam name="TInnerSource">The source type for the inner sequence.</typeparam>
/// <typeparam name="TInnerEnumerator">The enumerator type for the inner sequence.</typeparam>
public struct OuterJoinEnumerator<TOuter, TInner, TKey, TResult,
    TOuterEnumerator, TInnerSource, TInnerEnumerator> : IVeloEnumerator<TResult>
    where TOuterEnumerator : struct, IVeloEnumerator<TOuter>
    where TInnerSource : struct, IVeloSource<TInner, TInnerEnumerator>
    where TInnerEnumerator : struct, IVeloEnumerator<TInner>
{
    private TOuterEnumerator _outer;
    private readonly TInnerSource _innerSource;
    private readonly Func<TOuter, TKey> _outerKeySelector;
    private readonly Func<TInner, TKey> _innerKeySelector;
    private readonly Func<TOuter, TInner, TResult> _resultSelector;
    private readonly IEqualityComparer<TKey>? _comparer;
    private LookupCache<TKey, TInner>? _lookup;
    private List<TInner>? _matches;
    private int _matchIndex;
    private TOuter _currentOuter;
    private bool _yieldDefault;

    /// <inheritdoc />
    public TResult Current { get; private set; }

    internal OuterJoinEnumerator(TOuterEnumerator outer, TInnerSource innerSource,
        Func<TOuter, TKey> outerKeySelector, Func<TInner, TKey> innerKeySelector,
        Func<TOuter, TInner, TResult> resultSelector, IEqualityComparer<TKey>? comparer)
    {
        _outer = outer;
        _innerSource = innerSource;
        _outerKeySelector = outerKeySelector;
        _innerKeySelector = innerKeySelector;
        _resultSelector = resultSelector;
        _comparer = comparer;
        _lookup = null;
        _matches = null;
        _matchIndex = 0;
        _currentOuter = default!;
        _yieldDefault = false;
        Current = default!;
    }

    /// <inheritdoc />
    public bool MoveNext()
    {
        while (true)
        {
            if (_matches is not null && _matchIndex < _matches.Count)
            {
                Current = _resultSelector(_currentOuter, _matches[_matchIndex++]);
                return true;
            }

            if (_yieldDefault)
            {
                _yieldDefault = false;
                Current = _resultSelector(_currentOuter, default!);
                return true;
            }

            if (!_outer.MoveNext())
                return false;

            _currentOuter = _outer.Current;
            _lookup ??= BuildLookup();
            TKey key = _outerKeySelector(_currentOuter);
            if (key is not null && _lookup.TryGet(key, out VeloGrouping<TKey, TInner>? group))
            {
                _matches = group!.Items;
                _matchIndex = 0;
            }
            else
            {
                _matches = null;
                _matchIndex = 0;
                _yieldDefault = true;
            }
        }
    }

    private readonly LookupCache<TKey, TInner> BuildLookup()
    {
        LookupCache<TKey, TInner> lookup = new(_comparer);
        TInnerEnumerator inner = _innerSource.GetEnumerator();
        try
        {
            while (inner.MoveNext())
            {
                TInner item = inner.Current;
                TKey key = _innerKeySelector(item);
                // Match Enumerable.Join/GroupJoin: null inner keys are not joinable.
                if (key is not null)
                    lookup.Add(key, item);
            }
        }
        finally
        {
            inner.Dispose();
        }
        return lookup;
    }

    /// <inheritdoc />
    public void Dispose() => _outer.Dispose();
}
