using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Parallel.Operators;

/// <summary>
/// Represents a parallelizable source that casts elements of the underlying source to a specified type.
/// </summary>
/// <typeparam name="T">The type of elements in the underlying source.</typeparam>
/// <typeparam name="TResult">The target type to cast elements to.</typeparam>
/// <typeparam name="TSource">The type of the underlying parallel source.</typeparam>
/// <typeparam name="TEnumerator">The enumerator type of the underlying parallel source.</typeparam>
public readonly struct ParallelCastSource<T, TResult, TSource, TEnumerator>
    : IVeloParallelSource<TResult, ParallelCastEnumerator<T, TResult, TEnumerator>>
    where TSource : struct, IVeloParallelSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;

    /// <inheritdoc />
    public SequenceInfo Info => _source.Info.AfterSelect();
    /// <inheritdoc />
    public bool CanSlice => _source.CanSlice;
    /// <inheritdoc />
    public bool PreservesIndices => _source.PreservesIndices;
    /// <inheritdoc />
    public int SliceCount => _source.SliceCount;

    internal ParallelCastSource(TSource source)
        => _source = source;

    /// <inheritdoc />
    public ParallelCastEnumerator<T, TResult, TEnumerator> GetEnumerator()
        => new(_source.GetEnumerator());

    /// <inheritdoc />
    public ParallelCastEnumerator<T, TResult, TEnumerator> GetSliceEnumerator(int start, int count)
        => new(_source.GetSliceEnumerator(start, count));

    /// <inheritdoc />
    public object? CreatePartitionSession(int workerCount, bool ordered)
        => _source.CreatePartitionSession(workerCount, ordered);

    /// <inheritdoc />
    public ParallelCastEnumerator<T, TResult, TEnumerator> GetPartitionEnumerator(int workerId, object? session)
        => new(_source.GetPartitionEnumerator(workerId, session));

    /// <inheritdoc />
    public int Count() => _source.Count();
}
