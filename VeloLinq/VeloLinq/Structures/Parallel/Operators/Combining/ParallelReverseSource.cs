using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Parallel.Abstractions;

namespace VeloLinq.Structures.Parallel.Operators;

/// <summary>
/// Represents a parallelizable source that inverts the order of elements in the underlying source.
/// </summary>
/// <typeparam name="T">The type of elements in the sequence.</typeparam>
/// <typeparam name="TSource">The type of the underlying parallel source.</typeparam>
/// <typeparam name="TEnumerator">The enumerator type of the underlying parallel source.</typeparam>
public readonly struct ParallelReverseSource<T, TSource, TEnumerator>
    : IVeloParallelSource<T, ParallelReverseEnumerator<T, TEnumerator>>
    where TSource : struct, IVeloParallelSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;
    private readonly ParallelQueryOptions _options;

    /// <inheritdoc />
    public SequenceInfo Info => _source.Info.AfterReverse();
    /// <inheritdoc />
    public bool CanSlice => _source.CanSlice && _source.Info.ExactCount.HasValue;
    /// <inheritdoc />
    public bool PreservesIndices => _source.PreservesIndices;
    /// <inheritdoc />
    public int SliceCount => CanSlice ? _source.SliceCount : 0;

    internal ParallelReverseSource(TSource source, ParallelQueryOptions options)
    {
        _source = source;
        _options = options;
    }

    /// <inheritdoc />
    public ParallelReverseEnumerator<T, TEnumerator> GetEnumerator()
    {
        if (CanSlice && _source.Info.ExactCount is int total)
            return new(_source.GetSliceEnumerator(0, total), total);

        return new(_source.GetEnumerator(), _source.Info.ExactCount ?? -1);
    }

    /// <inheritdoc />
    public ParallelReverseEnumerator<T, TEnumerator> GetSliceEnumerator(int start, int count)
    {
        int total = _source.SliceCount;
        int sourceStart = total - start - count;
        return new(_source.GetSliceEnumerator(sourceStart, count), count);
    }

    /// <inheritdoc />
    public object? CreatePartitionSession(int workerCount, bool ordered)
    {
        T[] items = ParallelSourceHelpers.ToArray<T, TSource, TEnumerator>(_source, _options, forceOrdered: true);
        Array.Reverse(items);
        return new MaterializedSliceSession<T>(items, items.Length, workerCount);
    }

    /// <inheritdoc />
    public ParallelReverseEnumerator<T, TEnumerator> GetPartitionEnumerator(int workerId, object? session)
    {
        MaterializedSliceSession<T> slice = (MaterializedSliceSession<T>)session!;
        slice.GetSliceRange(workerId, out int start, out int count);
        return new(slice.Items, start, start + count);
    }

    /// <inheritdoc />
    public int Count() => _source.Count();
}
