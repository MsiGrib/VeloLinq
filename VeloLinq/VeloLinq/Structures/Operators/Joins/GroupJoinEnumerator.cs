using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

/// <summary>
/// Enumerates the results of correlating each outer element with a group of matching inner elements.
/// </summary>
/// <typeparam name="TOuter">The element type of the outer sequence.</typeparam>
/// <typeparam name="TInner">The element type of the inner sequence.</typeparam>
/// <typeparam name="TKey">The type of the join key.</typeparam>
/// <typeparam name="TResult">The type of the projected result elements.</typeparam>
/// <typeparam name="TOuterEnumerator">The enumerator type for the outer sequence.</typeparam>
/// <typeparam name="TInnerSource">The source type for the inner sequence.</typeparam>
/// <typeparam name="TInnerEnumerator">The enumerator type for the inner sequence.</typeparam>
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

    /// <inheritdoc />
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

    /// <inheritdoc />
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

    /// <inheritdoc />
    public void Dispose() => _outer.Dispose();
}
