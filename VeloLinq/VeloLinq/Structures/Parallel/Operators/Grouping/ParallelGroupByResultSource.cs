using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Parallel.Abstractions;
using VeloLinq.Structures.Parallel.Sources;

namespace VeloLinq.Structures.Parallel.Operators;

/// <summary>
/// Represents a parallelizable source that groups elements by key and projects each group into a result.
/// </summary>
/// <typeparam name="T">The type of elements in the underlying source.</typeparam>
/// <typeparam name="TKey">The type of the grouping key.</typeparam>
/// <typeparam name="TElement">The type of elements in each group.</typeparam>
/// <typeparam name="TResult">The type of the projected result for each group.</typeparam>
/// <typeparam name="TSource">The type of the underlying parallel source.</typeparam>
/// <typeparam name="TEnumerator">The enumerator type of the underlying parallel source.</typeparam>
public readonly struct ParallelGroupByResultSource<T, TKey, TElement, TResult, TSource, TEnumerator>
    : IVeloParallelSource<TResult, ParallelArrayEnumerator<TResult>>
    where TSource : struct, IVeloParallelSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;
    private readonly Func<T, TKey> _keySelector;
    private readonly Func<T, TElement> _elementSelector;
    private readonly Func<TKey, IEnumerable<TElement>, TResult> _resultSelector;
    private readonly IEqualityComparer<TKey>? _comparer;
    private readonly ParallelQueryOptions _options;

    /// <inheritdoc />
    public SequenceInfo Info
    {
        get
        {
            SequenceInfo info = _source.Info;
            bool empty = info.IsKnownEmpty || info.ExactCount == 0;
            return new(empty ? 0 : null, info.UpperBound ?? info.ExactCount, false, empty, false);
        }
    }

    /// <inheritdoc />
    public bool CanSlice => false;
    /// <inheritdoc />
    public bool PreservesIndices => false;
    /// <inheritdoc />
    public int SliceCount => 0;

    internal ParallelGroupByResultSource(
        TSource source,
        Func<T, TKey> keySelector,
        Func<T, TElement> elementSelector,
        Func<TKey, IEnumerable<TElement>, TResult> resultSelector,
        IEqualityComparer<TKey>? comparer,
        ParallelQueryOptions options)
    {
        ArgumentNullException.ThrowIfNull(keySelector);
        ArgumentNullException.ThrowIfNull(elementSelector);
        ArgumentNullException.ThrowIfNull(resultSelector);
        _source = source;
        _keySelector = keySelector;
        _elementSelector = elementSelector;
        _resultSelector = resultSelector;
        _comparer = comparer;
        _options = options;
    }

    /// <inheritdoc />
    public ParallelArrayEnumerator<TResult> GetEnumerator()
    {
        TResult[] results = ParallelGroupingAndJoinEngine.ExecuteGroupByResult<
            T, TKey, TElement, TResult, TSource, TEnumerator>(
            _source, _keySelector, _elementSelector, _resultSelector, _comparer, _options);
        return new(results, 0, results.Length);
    }

    /// <inheritdoc />
    public ParallelArrayEnumerator<TResult> GetSliceEnumerator(int start, int count)
        => throw new InvalidOperationException("GroupBy does not support direct slicing.");

    /// <inheritdoc />
    public object? CreatePartitionSession(int workerCount, bool ordered)
    {
        TResult[] results = ParallelGroupingAndJoinEngine.ExecuteGroupByResult<
            T, TKey, TElement, TResult, TSource, TEnumerator>(
            _source, _keySelector, _elementSelector, _resultSelector, _comparer, _options);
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
        => ParallelGroupingAndJoinEngine.ExecuteGroupByResult<
            T, TKey, TElement, TResult, TSource, TEnumerator>(
            _source, _keySelector, _elementSelector, _resultSelector, _comparer, _options).Length;
}
