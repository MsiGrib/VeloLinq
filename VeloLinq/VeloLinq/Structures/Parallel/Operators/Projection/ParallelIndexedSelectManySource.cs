using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Parallel.Abstractions;

namespace VeloLinq.Structures.Parallel.Operators;

public readonly struct ParallelIndexedSelectManySource<T, TCollection, TResult, TSource, TEnumerator>
    : IVeloParallelSource<TResult, ParallelIndexedSelectManyEnumerator<T, TCollection, TResult, TEnumerator>>
    where TSource : struct, IVeloParallelSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;
    private readonly Func<T, int, IEnumerable<TCollection>> _collectionSelector;
    private readonly Func<T, TCollection, TResult> _resultSelector;
    private readonly ParallelQueryOptions _options;

    public SequenceInfo Info => new(
        _source.Info.IsKnownEmpty || _source.Info.ExactCount == 0 ? 0 : null,
        null,
        false,
        _source.Info.IsKnownEmpty || _source.Info.ExactCount == 0,
        false);

    public bool CanSlice => false;
    public bool PreservesIndices => false;
    public int SliceCount => 0;

    internal ParallelIndexedSelectManySource(
        TSource source,
        Func<T, int, IEnumerable<TCollection>> collectionSelector,
        Func<T, TCollection, TResult> resultSelector,
        ParallelQueryOptions options)
    {
        ArgumentNullException.ThrowIfNull(collectionSelector);
        ArgumentNullException.ThrowIfNull(resultSelector);
        _source = source;
        _collectionSelector = collectionSelector;
        _resultSelector = resultSelector;
        _options = options;
    }

    public ParallelIndexedSelectManyEnumerator<T, TCollection, TResult, TEnumerator> GetEnumerator()
        => new(_source.GetEnumerator(), _collectionSelector, _resultSelector, 0);

    public ParallelIndexedSelectManyEnumerator<T, TCollection, TResult, TEnumerator> GetSliceEnumerator(int start, int count)
        => throw new InvalidOperationException("Indexed SelectMany does not support direct slicing.");

    public object? CreatePartitionSession(int workerCount, bool ordered)
    {
        if (_source.CanSlice && _source.PreservesIndices)
            return new MaterializedSliceSession<T>([], _source.SliceCount, workerCount);

        T[] items = ParallelSourceHelpers.ToArray<T, TSource, TEnumerator>(_source, _options, forceOrdered: true);
        return new MaterializedSliceSession<T>(items, items.Length, workerCount);
    }

    public ParallelIndexedSelectManyEnumerator<T, TCollection, TResult, TEnumerator> GetPartitionEnumerator(int workerId, object? session)
    {
        MaterializedSliceSession<T> slice = (MaterializedSliceSession<T>)session!;
        slice.GetSliceRange(workerId, out int start, out int count);
        if (_source.CanSlice && _source.PreservesIndices)
            return new(_source.GetSliceEnumerator(start, count), _collectionSelector, _resultSelector, start);

        return new(slice.Items, start, start + count, _collectionSelector, _resultSelector);
    }

    public int Count()
    {
        ParallelIndexedSelectManyEnumerator<T, TCollection, TResult, TEnumerator> enumerator = GetEnumerator();
        return VeloTerminals.Count<TResult, ParallelIndexedSelectManyEnumerator<T, TCollection, TResult, TEnumerator>>(ref enumerator);
    }
}
