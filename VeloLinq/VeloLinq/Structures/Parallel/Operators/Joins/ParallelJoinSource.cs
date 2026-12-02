using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Parallel.Abstractions;
using VeloLinq.Structures.Parallel.Sources;

namespace VeloLinq.Structures.Parallel.Operators;

/// <summary>
/// Represents a parallelizable source that performs an inner equijoin between two parallel sources.
/// </summary>
/// <typeparam name="TOuter">The type of elements in the outer sequence.</typeparam>
/// <typeparam name="TInner">The type of elements in the inner sequence.</typeparam>
/// <typeparam name="TKey">The type of the join keys.</typeparam>
/// <typeparam name="TResult">The type of elements in the resulting sequence.</typeparam>
/// <typeparam name="TOuterSource">The type of the outer parallel source.</typeparam>
/// <typeparam name="TOuterEnumerator">The enumerator type of the outer parallel source.</typeparam>
/// <typeparam name="TInnerSource">The type of the inner parallel source.</typeparam>
/// <typeparam name="TInnerEnumerator">The enumerator type of the inner parallel source.</typeparam>
public readonly struct ParallelJoinSource<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>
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
    private readonly Func<TOuter, TInner, TResult> _resultSelector;
    private readonly IEqualityComparer<TKey>? _comparer;
    private readonly ParallelQueryOptions _options;

    /// <inheritdoc />
    public SequenceInfo Info
    {
        get
        {
            SequenceInfo outer = _outer.Info;
            SequenceInfo inner = _inner.Info;
            bool empty = outer.IsKnownEmpty || outer.ExactCount == 0 || inner.IsKnownEmpty || inner.ExactCount == 0;
            return new(empty ? 0 : null, null, false, empty, false);
        }
    }

    /// <inheritdoc />
    public bool CanSlice => false;
    /// <inheritdoc />
    public bool PreservesIndices => false;
    /// <inheritdoc />
    public int SliceCount => 0;

    internal ParallelJoinSource(
        TOuterSource outer,
        TInnerSource inner,
        Func<TOuter, TKey> outerKeySelector,
        Func<TInner, TKey> innerKeySelector,
        Func<TOuter, TInner, TResult> resultSelector,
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

    /// <inheritdoc />
    public ParallelArrayEnumerator<TResult> GetEnumerator()
    {
        TResult[] results = ParallelGroupingAndJoinEngine.ExecuteJoin<
            TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>(
            _outer, _inner, _outerKeySelector, _innerKeySelector, _resultSelector, _comparer, _options);
        return new(results, 0, results.Length);
    }

    /// <inheritdoc />
    public ParallelArrayEnumerator<TResult> GetSliceEnumerator(int start, int count)
        => throw new InvalidOperationException("Join does not support direct slicing.");

    /// <inheritdoc />
    public object? CreatePartitionSession(int workerCount, bool ordered)
    {
        TResult[] results = ParallelGroupingAndJoinEngine.ExecuteJoin<
            TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>(
            _outer, _inner, _outerKeySelector, _innerKeySelector, _resultSelector, _comparer, _options);
        return new MaterializedSliceSession<TResult>(results, results.Length, workerCount);
    }

    /// <inheritdoc />
    public ParallelArrayEnumerator<TResult> GetPartitionEnumerator(int workerId, object? session)
    {
        MaterializedSliceSession<TResult> slice = (MaterializedSliceSession<TResult>)session!;
        slice.GetSliceRange(workerId, out int start, out int count);
        return new(slice.Items, start, start + count);
    }

    /// <inheritdoc />
    public int Count()
        => ParallelGroupingAndJoinEngine.ExecuteJoin<
            TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>(
            _outer, _inner, _outerKeySelector, _innerKeySelector, _resultSelector, _comparer, _options).Length;
}
