using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

public readonly struct JoinSource<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>
    : IVeloSource<TResult, JoinEnumerator<TOuter, TInner, TKey, TResult, TOuterEnumerator, TInnerSource, TInnerEnumerator>>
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
            bool empty = outer.IsKnownEmpty || outer.ExactCount == 0 || inner.IsKnownEmpty || inner.ExactCount == 0;
            return new SequenceInfo(empty ? 0 : null, outer.UpperBound ?? outer.ExactCount, false, empty, false);
        }
    }

    internal JoinSource(TOuterSource outer, TInnerSource inner, Func<TOuter, TKey> outerKeySelector,
        Func<TInner, TKey> innerKeySelector, Func<TOuter, TInner, TResult> resultSelector, IEqualityComparer<TKey>? comparer)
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

    public JoinEnumerator<TOuter, TInner, TKey, TResult, TOuterEnumerator, TInnerSource, TInnerEnumerator> GetEnumerator()
        => new(_outer.GetEnumerator(), _inner, _outerKeySelector, _innerKeySelector, _resultSelector, _comparer);

    public int Count()
    {
        var enumerator = GetEnumerator();
        return VeloTerminals.Count<TResult, JoinEnumerator<TOuter, TInner, TKey, TResult, TOuterEnumerator, TInnerSource, TInnerEnumerator>>(ref enumerator);
    }
}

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

    public void Dispose() => _outer.Dispose();
}

public readonly struct GroupJoinSource<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>
    : IVeloSource<TResult, GroupJoinEnumerator<TOuter, TInner, TKey, TResult, TOuterEnumerator, TInnerSource, TInnerEnumerator>>
    where TOuterSource : struct, IVeloSource<TOuter, TOuterEnumerator>
    where TOuterEnumerator : struct, IVeloEnumerator<TOuter>
    where TInnerSource : struct, IVeloSource<TInner, TInnerEnumerator>
    where TInnerEnumerator : struct, IVeloEnumerator<TInner>
{
    private readonly TOuterSource _outer;
    private readonly TInnerSource _inner;
    private readonly Func<TOuter, TKey> _outerKeySelector;
    private readonly Func<TInner, TKey> _innerKeySelector;
    private readonly Func<TOuter, IEnumerable<TInner>, TResult> _resultSelector;
    private readonly IEqualityComparer<TKey>? _comparer;

    public SequenceInfo Info
    {
        get
        {
            SequenceInfo info = _outer.Info;
            return new SequenceInfo(info.ExactCount, info.UpperBound ?? info.ExactCount, false, info.IsKnownEmpty || info.ExactCount == 0, false);
        }
    }

    internal GroupJoinSource(TOuterSource outer, TInnerSource inner, Func<TOuter, TKey> outerKeySelector,
        Func<TInner, TKey> innerKeySelector, Func<TOuter, IEnumerable<TInner>, TResult> resultSelector, IEqualityComparer<TKey>? comparer)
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

    public GroupJoinEnumerator<TOuter, TInner, TKey, TResult, TOuterEnumerator, TInnerSource, TInnerEnumerator> GetEnumerator()
        => new(_outer.GetEnumerator(), _inner, _outerKeySelector, _innerKeySelector, _resultSelector, _comparer);

    public int Count() => _outer.Count();
}

public struct GroupJoinEnumerator<TOuter, TInner, TKey, TResult, TOuterEnumerator, TInnerSource, TInnerEnumerator> : IVeloEnumerator<TResult>
    where TOuterEnumerator : struct, IVeloEnumerator<TOuter>
    where TInnerSource : struct, IVeloSource<TInner, TInnerEnumerator>
    where TInnerEnumerator : struct, IVeloEnumerator<TInner>
{
    private TOuterEnumerator _outer;
    private readonly TInnerSource _innerSource;
    private readonly Func<TOuter, TKey> _outerKeySelector;
    private readonly Func<TInner, TKey> _innerKeySelector;
    private readonly Func<TOuter, IEnumerable<TInner>, TResult> _resultSelector;
    private readonly IEqualityComparer<TKey>? _comparer;
    private LookupCache<TKey, TInner>? _lookup;

    public TResult Current { get; private set; }

    internal GroupJoinEnumerator(TOuterEnumerator outer, TInnerSource innerSource,
        Func<TOuter, TKey> outerKeySelector, Func<TInner, TKey> innerKeySelector,
        Func<TOuter, IEnumerable<TInner>, TResult> resultSelector, IEqualityComparer<TKey>? comparer)
    {
        _outer = outer;
        _innerSource = innerSource;
        _outerKeySelector = outerKeySelector;
        _innerKeySelector = innerKeySelector;
        _resultSelector = resultSelector;
        _comparer = comparer;
        _lookup = null;
        Current = default!;
    }

    public bool MoveNext()
    {
        if (!_outer.MoveNext())
            return false;

        _lookup ??= BuildLookup();
        TOuter outer = _outer.Current;
        IEnumerable<TInner> group = _lookup.TryGet(_outerKeySelector(outer), out VeloGrouping<TKey, TInner>? found)
            ? found!
            : Array.Empty<TInner>();
        Current = _resultSelector(outer, group);
        return true;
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

    public void Dispose() => _outer.Dispose();
}
