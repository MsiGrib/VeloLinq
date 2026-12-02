using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Parallel.Abstractions;

namespace VeloLinq.Structures.Parallel.Operators;

/// <summary>
/// Represents a parallelizable source that projects each element into a sequence and flattens the resulting sequences.
/// </summary>
/// <typeparam name="T">The type of elements in the underlying source.</typeparam>
/// <typeparam name="TCollection">The type of elements in the intermediate projected sequences.</typeparam>
/// <typeparam name="TResult">The type of elements in the flattened resulting sequence.</typeparam>
/// <typeparam name="TSource">The type of the underlying parallel source.</typeparam>
/// <typeparam name="TEnumerator">The enumerator type of the underlying parallel source.</typeparam>
public readonly struct ParallelSelectManySource<T, TCollection, TResult, TSource, TEnumerator>
    : IVeloParallelSource<TResult, ParallelSelectManyEnumerator<T, TCollection, TResult, TEnumerator>>
    where TSource : struct, IVeloParallelSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;
    private readonly Func<T, IEnumerable<TCollection>> _collectionSelector;
    private readonly Func<T, TCollection, TResult> _resultSelector;
    private readonly ParallelQueryOptions _options;

    /// <inheritdoc />
    public SequenceInfo Info => new(
        _source.Info.IsKnownEmpty || _source.Info.ExactCount == 0 ? 0 : null,
        null,
        false,
        _source.Info.IsKnownEmpty || _source.Info.ExactCount == 0,
        false);

    /// <inheritdoc />
    public bool CanSlice => false;
    /// <inheritdoc />
    public bool PreservesIndices => false;
    /// <inheritdoc />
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

    /// <inheritdoc />
    public ParallelSelectManyEnumerator<T, TCollection, TResult, TEnumerator> GetEnumerator()
        => new(_source.GetEnumerator(), _collectionSelector, _resultSelector);

    /// <inheritdoc />
    public ParallelSelectManyEnumerator<T, TCollection, TResult, TEnumerator> GetSliceEnumerator(int start, int count)
        => throw new InvalidOperationException("SelectMany does not support direct slicing.");

    /// <inheritdoc />
    public object? CreatePartitionSession(int workerCount, bool ordered)
    {
        if (_source.CanSlice)
            return new MaterializedSliceSession<T>([], _source.SliceCount, workerCount);

        return _source.CreatePartitionSession(workerCount, ordered);
    }

    /// <inheritdoc />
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

    /// <inheritdoc />
    public int Count()
    {
        ParallelSelectManyEnumerator<T, TCollection, TResult, TEnumerator> enumerator = GetEnumerator();
        return VeloTerminals.Count<TResult, ParallelSelectManyEnumerator<T, TCollection, TResult, TEnumerator>>(ref enumerator);
    }
}
