using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Parallel.Operators;

/// <summary>
/// Represents a parallelizable source that filters elements of the underlying source by a specified type.
/// </summary>
/// <typeparam name="T">The type of elements in the underlying source.</typeparam>
/// <typeparam name="TResult">The type to filter elements by.</typeparam>
/// <typeparam name="TSource">The type of the underlying parallel source.</typeparam>
/// <typeparam name="TEnumerator">The enumerator type of the underlying parallel source.</typeparam>
public readonly struct ParallelOfTypeSource<T, TResult, TSource, TEnumerator>
    : IVeloParallelSource<TResult, ParallelOfTypeEnumerator<T, TResult, TEnumerator>>
    where TSource : struct, IVeloParallelSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;

    /// <inheritdoc />
    public SequenceInfo Info => _source.Info.AfterWhere();
    /// <inheritdoc />
    public bool CanSlice => _source.CanSlice;
    /// <inheritdoc />
    public bool PreservesIndices => false;
    /// <inheritdoc />
    public int SliceCount => _source.SliceCount;

    internal ParallelOfTypeSource(TSource source)
        => _source = source;

    /// <inheritdoc />
    public ParallelOfTypeEnumerator<T, TResult, TEnumerator> GetEnumerator()
        => new(_source.GetEnumerator());

    /// <inheritdoc />
    public ParallelOfTypeEnumerator<T, TResult, TEnumerator> GetSliceEnumerator(int start, int count)
        => new(_source.GetSliceEnumerator(start, count));

    /// <inheritdoc />
    public object? CreatePartitionSession(int workerCount, bool ordered)
        => _source.CreatePartitionSession(workerCount, ordered);

    /// <inheritdoc />
    public ParallelOfTypeEnumerator<T, TResult, TEnumerator> GetPartitionEnumerator(int workerId, object? session)
        => new(_source.GetPartitionEnumerator(workerId, session));

    /// <inheritdoc />
    public int Count()
    {
        ParallelOfTypeEnumerator<T, TResult, TEnumerator> enumerator = GetEnumerator();
        return VeloTerminals.Count<TResult, ParallelOfTypeEnumerator<T, TResult, TEnumerator>>(ref enumerator);
    }
}
