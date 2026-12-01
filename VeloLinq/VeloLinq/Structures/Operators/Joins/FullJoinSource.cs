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

        FullJoinEnumerator<TOuter, TInner, TKey, TResult, TOuterEnumerator, TInnerSource, TInnerEnumerator> enumerator = GetEnumerator();
        return VeloTerminals.Count<TResult,
            FullJoinEnumerator<TOuter, TInner, TKey, TResult,
                TOuterEnumerator, TInnerSource, TInnerEnumerator>>(ref enumerator);
    }
}
