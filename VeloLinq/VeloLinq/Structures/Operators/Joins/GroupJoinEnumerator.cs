using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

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

    public void Dispose() => _outer.Dispose();
}
