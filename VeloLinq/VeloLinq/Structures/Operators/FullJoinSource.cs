using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

public readonly struct FullJoinSource<TOuter, TInner, TKey, TResult,
    TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>
    : IVeloSource<TResult, FullJoinEnumerator<TOuter, TInner, TKey, TResult,
        TOuterEnumerator, TInnerSource, TInnerEnumerator>>
    where TOuterSource : struct, IVeloSource<TOuter, TOuterEnumerator>
    where TOuterEnumerator : struct, IVeloEnumerator<TOuter>
    where TInnerSource : struct, IVeloSource<TInner, TInnerEnumerator>
    where TInnerEnumerator : struct, IVeloEnumerator<TInner>
{
    private readonly TOuterSource _outer;
    private readonly TInnerSource _inner;
    private readonly Func<TOuter, TKey> _outerKeySelector;
    private readonly Func<TInner, TKey> _innerKeySelector;
    private readonly Func<TOuter?, TInner?, TResult> _resultSelector;
    private readonly IEqualityComparer<TKey>? _comparer;

    public SequenceInfo Info
    {
        get
        {
            SequenceInfo outer = _outer.Info;
            SequenceInfo inner = _inner.Info;
            bool outerEmpty = outer.IsKnownEmpty || outer.ExactCount == 0;
            bool innerEmpty = inner.IsKnownEmpty || inner.ExactCount == 0;
            if (outerEmpty)
            {
                int? exact = inner.ExactCount ?? (inner.IsKnownEmpty ? 0 : null);
                bool empty = inner.IsKnownEmpty || inner.ExactCount == 0;
                return new SequenceInfo(exact, inner.UpperBound ?? exact, false, empty, false);
            }
            if (innerEmpty)
            {
                int? exact = outer.ExactCount ?? (outer.IsKnownEmpty ? 0 : null);
                bool empty = outer.IsKnownEmpty || outer.ExactCount == 0;
                return new SequenceInfo(exact, outer.UpperBound ?? exact, false, empty, false);
            }
            return new SequenceInfo(null, null, false, false, false);
        }
    }

    internal FullJoinSource(TOuterSource outer, TInnerSource inner,
        Func<TOuter, TKey> outerKeySelector, Func<TInner, TKey> innerKeySelector,
        Func<TOuter?, TInner?, TResult> resultSelector, IEqualityComparer<TKey>? comparer)
    {
        ArgumentNullException.ThrowIfNull(outerKeySelector);
        ArgumentNullException.ThrowIfNull(innerKeySelector);
        ArgumentNullException.ThrowIfNull(resultSelector);
        _outer = outer;
        _inner = inner;
        _outerKeySelector = outerKeySelector;
        _innerKeySelector = innerKeySelector;
        _resultSelector = resultSelector;
        _comparer = comparer;
    }

    public FullJoinEnumerator<TOuter, TInner, TKey, TResult,
        TOuterEnumerator, TInnerSource, TInnerEnumerator> GetEnumerator()
        => new(_outer.GetEnumerator(), _inner, _outerKeySelector, _innerKeySelector, _resultSelector, _comparer);

    public int Count()
    {
        if (Info.ExactCount is int exact)
            return exact;

        SequenceInfo outerInfo = _outer.Info;
        SequenceInfo innerInfo = _inner.Info;
        if (outerInfo.IsKnownEmpty || outerInfo.ExactCount == 0)
            return _inner.Count();
        if (innerInfo.IsKnownEmpty || innerInfo.ExactCount == 0)
            return _outer.Count();

        var enumerator = GetEnumerator();
        return VeloTerminals.Count<TResult,
            FullJoinEnumerator<TOuter, TInner, TKey, TResult,
                TOuterEnumerator, TInnerSource, TInnerEnumerator>>(ref enumerator);
    }
}

public struct FullJoinEnumerator<TOuter, TInner, TKey, TResult,
    TOuterEnumerator, TInnerSource, TInnerEnumerator> : IVeloEnumerator<TResult>
    where TOuterEnumerator : struct, IVeloEnumerator<TOuter>
    where TInnerSource : struct, IVeloSource<TInner, TInnerEnumerator>
    where TInnerEnumerator : struct, IVeloEnumerator<TInner>
{
    private TOuterEnumerator _outer;
    private readonly TInnerSource _innerSource;
    private readonly Func<TOuter, TKey> _outerKeySelector;
    private readonly Func<TInner, TKey> _innerKeySelector;
    private readonly Func<TOuter?, TInner?, TResult> _resultSelector;
    private readonly IEqualityComparer<TKey>? _comparer;
    private LookupCache<TKey, TInner>? _lookup;
    private HashSet<VeloGrouping<TKey, TInner>>? _matchedGroups;
    private List<TInner>? _matches;
    private int _matchIndex;
    private TOuter _currentOuter;
    private int _groupIndex;
    private int _groupItemIndex;
    private bool _unmatchedPhase;
    private bool _finished;

    public TResult Current { get; private set; }

    internal FullJoinEnumerator(TOuterEnumerator outer, TInnerSource innerSource,
        Func<TOuter, TKey> outerKeySelector, Func<TInner, TKey> innerKeySelector,
        Func<TOuter?, TInner?, TResult> resultSelector, IEqualityComparer<TKey>? comparer)
    {
        _outer = outer;
        _innerSource = innerSource;
        _outerKeySelector = outerKeySelector;
        _innerKeySelector = innerKeySelector;
        _resultSelector = resultSelector;
        _comparer = comparer;
        _lookup = null;
        _matchedGroups = null;
        _matches = null;
        _matchIndex = 0;
        _currentOuter = default!;
        _groupIndex = 0;
        _groupItemIndex = 0;
        _unmatchedPhase = false;
        _finished = false;
        Current = default!;
    }

    public bool MoveNext()
    {
        if (_finished)
            return false;

        _lookup ??= BuildLookup();

        while (true)
        {
            if (_matches is not null && _matchIndex < _matches.Count)
            {
                Current = _resultSelector(_currentOuter, _matches[_matchIndex++]);
                return true;
            }

            _matches = null;
            _matchIndex = 0;

            if (!_unmatchedPhase && _outer.MoveNext())
            {
                _currentOuter = _outer.Current;
                TKey key = _outerKeySelector(_currentOuter);
                if (key is not null && _lookup.TryGet(key, out VeloGrouping<TKey, TInner>? group))
                {
                    _matchedGroups ??= new HashSet<VeloGrouping<TKey, TInner>>();
                    _matchedGroups.Add(group!);
                    _matches = group!.Items;
                    continue;
                }

                Current = _resultSelector(_currentOuter, default);
                return true;
            }

            _unmatchedPhase = true;
            IReadOnlyList<VeloGrouping<TKey, TInner>> groups = _lookup.Groups;
            while (_groupIndex < groups.Count)
            {
                VeloGrouping<TKey, TInner> group = groups[_groupIndex];
                if (_matchedGroups is not null && _matchedGroups.Contains(group))
                {
                    _groupIndex++;
                    _groupItemIndex = 0;
                    continue;
                }

                if (_groupItemIndex < group.Items.Count)
                {
                    Current = _resultSelector(default, group.Items[_groupItemIndex++]);
                    return true;
                }

                _groupIndex++;
                _groupItemIndex = 0;
            }

            _finished = true;
            return false;
        }
    }

    private LookupCache<TKey, TInner> BuildLookup()
    {
        LookupCache<TKey, TInner> lookup = new(_comparer);
        TInnerEnumerator inner = _innerSource.GetEnumerator();
        try
        {
            while (inner.MoveNext())
            {
                TInner item = inner.Current;
                // FullJoin retains null-key groups for the unmatched-inner phase, but null
                // keys are never considered equal for join matching.
                lookup.Add(_innerKeySelector(item), item);
            }
        }
        finally
        {
            inner.Dispose();
        }
        return lookup;
    }

    public void Dispose() => _outer.Dispose();
}
