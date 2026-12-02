using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Parallel.Abstractions;

namespace VeloLinq.Structures.Parallel.Operators;

/// <summary>
/// Represents a parallelizable source that bypasses a specified number of elements in the underlying source.
/// </summary>
/// <typeparam name="T">The type of elements in the sequence.</typeparam>
/// <typeparam name="TSource">The type of the underlying parallel source.</typeparam>
/// <typeparam name="TEnumerator">The enumerator type of the underlying parallel source.</typeparam>
public readonly struct ParallelSkipSource<T, TSource, TEnumerator>
    : IVeloParallelSource<T, ParallelSkipEnumerator<T, TEnumerator>>
    where TSource : struct, IVeloParallelSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;
    private readonly int _count;
    private readonly ParallelQueryOptions _options;

    private int EffectiveSkip => Math.Max(0, _count);

    /// <inheritdoc />
    public SequenceInfo Info => _source.Info.AfterSkip(EffectiveSkip);

    /// <inheritdoc />
    public bool CanSlice => EffectiveSkip == 0
        ? _source.CanSlice
        : _source.CanSlice && _source.Info.ExactCount.HasValue;

    /// <inheritdoc />
    public bool PreservesIndices => _source.PreservesIndices;

    /// <inheritdoc />
    public int SliceCount => EffectiveSkip == 0
        ? _source.SliceCount
        : (_source.CanSlice && _source.Info.ExactCount is int total
            ? Math.Max(0, total - EffectiveSkip)
            : 0);

    internal ParallelSkipSource(TSource source, int count, ParallelQueryOptions options)
    {
        _source = source;
        _count = count;
        _options = options;
    }

    /// <inheritdoc />
    public ParallelSkipEnumerator<T, TEnumerator> GetEnumerator()
    {
        int skip = EffectiveSkip;
        if (CanSlice && _source.Info.ExactCount is int total)
        {
            int actualSkip = Math.Min(total, skip);
            return new(_source.GetSliceEnumerator(actualSkip, total - actualSkip), 0);
        }

        return new(_source.GetEnumerator(), skip);
    }

    /// <inheritdoc />
    public ParallelSkipEnumerator<T, TEnumerator> GetSliceEnumerator(int start, int count)
    {
        int skip = EffectiveSkip;
        if (skip == 0)
            return new(_source.GetSliceEnumerator(start, count), 0);

        return new(_source.GetSliceEnumerator(skip + start, count), 0);
    }

    /// <inheritdoc />
    public object? CreatePartitionSession(int workerCount, bool ordered)
    {
        T[] all = ParallelSourceHelpers.ToArray<T, TSource, TEnumerator>(_source, _options, forceOrdered: ordered);
        int skip = Math.Min(all.Length, EffectiveSkip);
        return new MaterializedSliceSession<T>(all, all.Length - skip, workerCount);
    }

    /// <inheritdoc />
    public ParallelSkipEnumerator<T, TEnumerator> GetPartitionEnumerator(int workerId, object? session)
    {
        MaterializedSliceSession<T> slice = (MaterializedSliceSession<T>)session!;
        int totalSkipped = Math.Min(slice.Items.Length, EffectiveSkip);
        slice.GetSliceRange(workerId, out int start, out int count);
        return new(slice.Items, totalSkipped + start, totalSkipped + start + count);
    }

    /// <inheritdoc />
    public int Count()
    {
        if (Info.ExactCount is int exact)
            return exact;

        ParallelSkipEnumerator<T, TEnumerator> enumerator = GetEnumerator();
        return VeloTerminals.Count<T, ParallelSkipEnumerator<T, TEnumerator>>(ref enumerator);
    }
}
