using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

/// <summary>Left outer join over typed sources. For a right join the inputs are swapped.</summary>
public readonly struct OuterJoinSource<TOuter, TInner, TKey, TResult,
    TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>
    : IVeloSource<TResult, OuterJoinEnumerator<TOuter, TInner, TKey, TResult,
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
    private readonly Func<TOuter, TInner, TResult> _resultSelector;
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
                return new SequenceInfo(0, 0, false, true, false);
            if (innerEmpty)
            {
                int? exact = outer.ExactCount;
                return new SequenceInfo(exact, outer.UpperBound ?? exact, false, false, false);
            }
            return new SequenceInfo(null, null, false, false, false);
        }
    }

    internal OuterJoinSource(TOuterSource outer, TInnerSource inner,
        Func<TOuter, TKey> outerKeySelector, Func<TInner, TKey> innerKeySelector,
        Func<TOuter, TInner, TResult> resultSelector, IEqualityComparer<TKey>? comparer)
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

    public OuterJoinEnumerator<TOuter, TInner, TKey, TResult,
        TOuterEnumerator, TInnerSource, TInnerEnumerator> GetEnumerator()
        => new(_outer.GetEnumerator(), _inner, _outerKeySelector, _innerKeySelector, _resultSelector, _comparer);

    public int Count()
    {
        if (Info.ExactCount is int exact)
            return exact;

        // If the preserved sequence is empty, the result is empty; if the lookup side
        // is known empty, exactly one output is produced for every preserved element.
        SequenceInfo outerInfo = _outer.Info;
        SequenceInfo innerInfo = _inner.Info;
        if (outerInfo.IsKnownEmpty || outerInfo.ExactCount == 0)
            return 0;
        if (innerInfo.IsKnownEmpty || innerInfo.ExactCount == 0)
            return _outer.Count();

        var enumerator = GetEnumerator();
        return VeloTerminals.Count<TResult,
            OuterJoinEnumerator<TOuter, TInner, TKey, TResult,
                TOuterEnumerator, TInnerSource, TInnerEnumerator>>(ref enumerator);
    }
}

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

    private LookupCache<TKey, TInner> BuildLookup()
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

    public void Dispose() => _outer.Dispose();
}
