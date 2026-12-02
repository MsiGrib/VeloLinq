using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Parallel.Abstractions;

namespace VeloLinq.Structures.Parallel.Operators;

public readonly struct ParallelSelectManySource<T, TCollection, TResult, TSource, TEnumerator>
    : IVeloParallelSource<TResult, ParallelSelectManyEnumerator<T, TCollection, TResult, TEnumerator>>
    where TSource : struct, IVeloParallelSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;
    private readonly Func<T, IEnumerable<TCollection>> _collectionSelector;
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

    internal ParallelSelectManySource(
        TSource source,
        Func<T, IEnumerable<TCollection>> collectionSelector,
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

    public ParallelSelectManyEnumerator<T, TCollection, TResult, TEnumerator> GetEnumerator()
        => new(_source.GetEnumerator(), _collectionSelector, _resultSelector);

    public ParallelSelectManyEnumerator<T, TCollection, TResult, TEnumerator> GetSliceEnumerator(int start, int count)
        => throw new InvalidOperationException("SelectMany does not support direct slicing.");

    public object? CreatePartitionSession(int workerCount, bool ordered)
    {
        if (_source.CanSlice)
            return new MaterializedSliceSession<T>([], _source.SliceCount, workerCount);

        return _source.CreatePartitionSession(workerCount, ordered);
    }

    public ParallelSelectManyEnumerator<T, TCollection, TResult, TEnumerator> GetPartitionEnumerator(int workerId, object? session)
    {
        if (_source.CanSlice)
        {
            MaterializedSliceSession<T> slice = (MaterializedSliceSession<T>)session!;
            slice.GetSliceRange(workerId, out int start, out int count);
            return new(_source.GetSliceEnumerator(start, count), _collectionSelector, _resultSelector);
        }

        return new(_source.GetPartitionEnumerator(workerId, session), _collectionSelector, _resultSelector);
    }

    public int Count()
    {
        ParallelSelectManyEnumerator<T, TCollection, TResult, TEnumerator> enumerator = GetEnumerator();
        return VeloTerminals.Count<TResult, ParallelSelectManyEnumerator<T, TCollection, TResult, TEnumerator>>(ref enumerator);
    }
}
