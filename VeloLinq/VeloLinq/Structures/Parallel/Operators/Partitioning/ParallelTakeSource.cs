using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Parallel.Abstractions;

namespace VeloLinq.Structures.Parallel.Operators;

/// <summary>
/// Represents a parallelizable source that returns a specified number of contiguous elements from the start of a sequence.
/// </summary>
/// <typeparam name="T">The type of elements in the sequence.</typeparam>
/// <typeparam name="TSource">The type of the underlying parallel source.</typeparam>
/// <typeparam name="TEnumerator">The enumerator type of the underlying parallel source.</typeparam>
public readonly struct ParallelTakeSource<T, TSource, TEnumerator>
    : IVeloParallelSource<T, ParallelTakeEnumerator<T, TEnumerator>>
    where TSource : struct, IVeloParallelSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;
    private readonly int _count;
    private readonly ParallelQueryOptions _options;

    private int EffectiveTake => Math.Max(0, _count);

    /// <inheritdoc />
    public SequenceInfo Info => _source.Info.AfterTake(EffectiveTake);

    /// <inheritdoc />
    public bool CanSlice => EffectiveTake == 0
        || (_source.CanSlice && _source.Info.ExactCount.HasValue);

    /// <inheritdoc />
    public bool PreservesIndices => _source.PreservesIndices;

    /// <inheritdoc />
    public int SliceCount => EffectiveTake == 0
        ? 0
        : (_source.CanSlice && _source.Info.ExactCount is int total
            ? Math.Min(total, EffectiveTake)
            : 0);

    internal ParallelTakeSource(TSource source, int count, ParallelQueryOptions options)
    {
        _source = source;
        _count = count;
        _options = options;
    }

    /// <inheritdoc />
    public ParallelTakeEnumerator<T, TEnumerator> GetEnumerator()
    {
        int take = EffectiveTake;
        if (take == 0)
            return new([], 0, 0);

        if (CanSlice && _source.Info.ExactCount is int total)
            return new(_source.GetSliceEnumerator(0, Math.Min(total, take)), int.MaxValue);

        return new(_source.GetEnumerator(), take);
    }

    /// <inheritdoc />
    public ParallelTakeEnumerator<T, TEnumerator> GetSliceEnumerator(int start, int count)
        => EffectiveTake == 0
            ? new([], 0, 0)
            : new(_source.GetSliceEnumerator(start, count), int.MaxValue);

    /// <inheritdoc />
    public object? CreatePartitionSession(int workerCount, bool ordered)
    {
        int take = EffectiveTake;
        if (take == 0)
            return new MaterializedSliceSession<T>([], 0, workerCount);

        PooledBuffer<T> buffer = new(Math.Min(take, 256));
        try
        {
            if (ordered || !_source.CanSlice)
            {
                TEnumerator enumerator = _source.GetEnumerator();
                CancellationToken ct = _options.CancellationToken;
                try
                {
                    int taken = 0;
                    while (taken < take && enumerator.MoveNext())
                    {
                        if ((taken & 255) == 0)
                            ct.ThrowIfCancellationRequested();
                        buffer.Add(enumerator.Current);
                        taken++;
                    }
                }
                finally
                {
                    enumerator.Dispose();
                }
            }
            else
            {
                T[] all = ParallelSourceHelpers.ToArray<T, TSource, TEnumerator>(_source, _options, forceOrdered: false);
                int len = Math.Min(all.Length, take);
                return new MaterializedSliceSession<T>(all, len, workerCount);
            }

            T[] items = buffer.ToArray();
            return new MaterializedSliceSession<T>(items, items.Length, workerCount);
        }
        finally
        {
            buffer.Dispose();
        }
    }

    /// <inheritdoc />
    public ParallelTakeEnumerator<T, TEnumerator> GetPartitionEnumerator(int workerId, object? session)
    {
        MaterializedSliceSession<T> slice = (MaterializedSliceSession<T>)session!;
        slice.GetSliceRange(workerId, out int start, out int count);
        return new(slice.Items, start, start + count);
    }

    /// <inheritdoc />
    public int Count()
    {
        if (Info.ExactCount is int exact)
            return exact;

        ParallelTakeEnumerator<T, TEnumerator> enumerator = GetEnumerator();
        return VeloTerminals.Count<T, ParallelTakeEnumerator<T, TEnumerator>>(ref enumerator);
    }
}
