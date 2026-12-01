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

        OuterJoinEnumerator<TOuter, TInner, TKey, TResult, TOuterEnumerator, TInnerSource, TInnerEnumerator> enumerator = GetEnumerator();
        return VeloTerminals.Count<TResult,
            OuterJoinEnumerator<TOuter, TInner, TKey, TResult,
                TOuterEnumerator, TInnerSource, TInnerEnumerator>>(ref enumerator);
    }
}
