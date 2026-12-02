using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Parallel.Abstractions;
using VeloLinq.Structures.Parallel.Sources;

namespace VeloLinq.Structures.Parallel.Operators;

public readonly struct ParallelGroupJoinSource<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>
    : IVeloParallelSource<TResult, ParallelArrayEnumerator<TResult>>
    where TOuterSource : struct, IVeloParallelSource<TOuter, TOuterEnumerator>
    where TOuterEnumerator : struct, IVeloEnumerator<TOuter>
    where TInnerSource : struct, IVeloParallelSource<TInner, TInnerEnumerator>
    where TInnerEnumerator : struct, IVeloEnumerator<TInner>
{
    private readonly TOuterSource _outer;
    private readonly TInnerSource _inner;
    private readonly Func<TOuter, TKey> _outerKeySelector;
    private readonly Func<TInner, TKey> _innerKeySelector;
    private readonly Func<TOuter, IEnumerable<TInner>, TResult> _resultSelector;
    private readonly IEqualityComparer<TKey>? _comparer;
    private readonly ParallelQueryOptions _options;

    public SequenceInfo Info
    {
        get
        {
            SequenceInfo outer = _outer.Info;
            return new(outer.ExactCount, outer.UpperBound ?? outer.ExactCount, false, outer.IsKnownEmpty || outer.ExactCount == 0, false);
        }
    }

    public bool CanSlice => false;
    public bool PreservesIndices => false;
    public int SliceCount => 0;

    internal ParallelGroupJoinSource(
        TOuterSource outer,
        TInnerSource inner,
        Func<TOuter, TKey> outerKeySelector,
        Func<TInner, TKey> innerKeySelector,
        Func<TOuter, IEnumerable<TInner>, TResult> resultSelector,
        IEqualityComparer<TKey>? comparer,
        ParallelQueryOptions options)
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
        _options = options;
    }

    public ParallelArrayEnumerator<TResult> GetEnumerator()
    {
        TResult[] results = ParallelGroupingAndJoinEngine.ExecuteGroupJoin<
            TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>(
            _outer, _inner, _outerKeySelector, _innerKeySelector, _resultSelector, _comparer, _options);
        return new(results, 0, results.Length);
    }

    public ParallelArrayEnumerator<TResult> GetSliceEnumerator(int start, int count)
        => throw new InvalidOperationException("GroupJoin does not support direct slicing.");

    public object? CreatePartitionSession(int workerCount, bool ordered)
    {
        TResult[] results = ParallelGroupingAndJoinEngine.ExecuteGroupJoin<
            TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>(
            _outer, _inner, _outerKeySelector, _innerKeySelector, _resultSelector, _comparer, _options);
        return new MaterializedSliceSession<TResult>(results, results.Length, workerCount);
    }

    public ParallelArrayEnumerator<TResult> GetPartitionEnumerator(int workerId, object? session)
    {
        MaterializedSliceSession<TResult> slice = (MaterializedSliceSession<TResult>)session!;
        slice.GetSliceRange(workerId, out int start, out int count);
        return new(slice.Items, start, start + count);
    }

    public int Count() => _outer.Count();
}
