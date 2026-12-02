using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

/// <summary>
/// Enumerates the results of an inner equijoin between an outer sequence and an inner sequence.
/// </summary>
/// <typeparam name="TOuter">The element type of the outer sequence.</typeparam>
/// <typeparam name="TInner">The element type of the inner sequence.</typeparam>
/// <typeparam name="TKey">The type of the join key.</typeparam>
/// <typeparam name="TResult">The type of the projected result elements.</typeparam>
/// <typeparam name="TOuterEnumerator">The enumerator type for the outer sequence.</typeparam>
/// <typeparam name="TInnerSource">The source type for the inner sequence.</typeparam>
/// <typeparam name="TInnerEnumerator">The enumerator type for the inner sequence.</typeparam>
public struct JoinEnumerator<TOuter, TInner, TKey, TResult, TOuterEnumerator, TInnerSource, TInnerEnumerator> : IVeloEnumerator<TResult>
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

    /// <inheritdoc />
    public TResult Current { get; private set; }

    internal JoinEnumerator(TOuterEnumerator outer, TInnerSource innerSource,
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
        Current = default!;
    }

    /// <inheritdoc />
    public bool MoveNext()
    {
        if (_lookup is null)
        {
            if (!_outer.MoveNext())
                return false;
            _currentOuter = _outer.Current;
            _lookup = BuildLookup();
            SetCurrentMatches();
        }

        while (true)
        {
            if (_matches is not null && _matchIndex < _matches.Count)
            {
                Current = _resultSelector(_currentOuter, _matches[_matchIndex++]);
                return true;
            }

            if (!_outer.MoveNext())
                return false;

            _currentOuter = _outer.Current;
            SetCurrentMatches();
        }
    }

    private void SetCurrentMatches()
    {
        if (_lookup!.TryGet(_outerKeySelector(_currentOuter), out VeloGrouping<TKey, TInner>? group))
        {
            _matches = group!.Items;
            _matchIndex = 0;
        }
        else
        {
            _matches = null;
            _matchIndex = 0;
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
                // Enumerable.Join/GroupJoin use Lookup.CreateForJoin, which deliberately
                // excludes null inner keys. Keep this distinct from ToLookup/GroupBy,
                // where null is a valid grouping key.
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
