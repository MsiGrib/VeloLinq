using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Parallel.Abstractions;
using VeloLinq.Structures.Parallel.Sources;

namespace VeloLinq.Structures.Parallel.Operators;

public readonly struct ParallelGroupBySource<T, TKey, TElement, TSource, TEnumerator>
    : IVeloParallelSource<IGrouping<TKey, TElement>, ParallelArrayEnumerator<IGrouping<TKey, TElement>>>
    where TSource : struct, IVeloParallelSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;
    private readonly Func<T, TKey> _keySelector;
    private readonly Func<T, TElement> _elementSelector;
    private readonly IEqualityComparer<TKey>? _comparer;
    private readonly ParallelQueryOptions _options;

    public SequenceInfo Info
    {
        get
        {
            SequenceInfo info = _source.Info;
            bool empty = info.IsKnownEmpty || info.ExactCount == 0;
            return new(empty ? 0 : null, info.UpperBound ?? info.ExactCount, false, empty, false);
        }
    }

    public bool CanSlice => false;
    public bool PreservesIndices => false;
    public int SliceCount => 0;

    internal ParallelGroupBySource(
        TSource source,
        Func<T, TKey> keySelector,
        Func<T, TElement> elementSelector,
        IEqualityComparer<TKey>? comparer,
        ParallelQueryOptions options)
    {
        ArgumentNullException.ThrowIfNull(keySelector);
        ArgumentNullException.ThrowIfNull(elementSelector);
        _source = source;
        _keySelector = keySelector;
        _elementSelector = elementSelector;
        _comparer = comparer;
        _options = options;
    }

    public ParallelArrayEnumerator<IGrouping<TKey, TElement>> GetEnumerator()
    {
        IGrouping<TKey, TElement>[] groups = ParallelGroupingAndJoinEngine.ExecuteGroupBy<
            T, TKey, TElement, TSource, TEnumerator>(
            _source, _keySelector, _elementSelector, _comparer, _options);
        return new(groups, 0, groups.Length);
    }

    public ParallelArrayEnumerator<IGrouping<TKey, TElement>> GetSliceEnumerator(int start, int count)
        => throw new InvalidOperationException("GroupBy does not support direct slicing.");

    public object? CreatePartitionSession(int workerCount, bool ordered)
    {
        IGrouping<TKey, TElement>[] groups = ParallelGroupingAndJoinEngine.ExecuteGroupBy<
            T, TKey, TElement, TSource, TEnumerator>(
            _source, _keySelector, _elementSelector, _comparer, _options);
        return new MaterializedSliceSession<IGrouping<TKey, TElement>>(groups, groups.Length, workerCount);
    }

    public ParallelArrayEnumerator<IGrouping<TKey, TElement>> GetPartitionEnumerator(int workerId, object? session)
    {
        MaterializedSliceSession<IGrouping<TKey, TElement>> slice =
            (MaterializedSliceSession<IGrouping<TKey, TElement>>)session!;
        slice.GetSliceRange(workerId, out int start, out int count);
        return new(slice.Items, start, start + count);
    }

    public int Count()
        => ParallelGroupingAndJoinEngine.ExecuteGroupBy<T, TKey, TElement, TSource, TEnumerator>(
            _source, _keySelector, _elementSelector, _comparer, _options).Length;
}
