using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Parallel.Abstractions;

namespace VeloLinq.Structures.Parallel.Operators;

public readonly struct ParallelReverseSource<T, TSource, TEnumerator>
    : IVeloParallelSource<T, ParallelReverseEnumerator<T, TEnumerator>>
    where TSource : struct, IVeloParallelSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;
    private readonly ParallelQueryOptions _options;

    public SequenceInfo Info => _source.Info.AfterReverse();
    public bool CanSlice => _source.CanSlice && _source.Info.ExactCount.HasValue;
    public bool PreservesIndices => _source.PreservesIndices;
    public int SliceCount => CanSlice ? _source.SliceCount : 0;

    internal ParallelReverseSource(TSource source, ParallelQueryOptions options)
    {
        _source = source;
        _options = options;
    }

    public ParallelReverseEnumerator<T, TEnumerator> GetEnumerator()
    {
        if (CanSlice && _source.Info.ExactCount is int total)
            return new(_source.GetSliceEnumerator(0, total), total);

        return new(_source.GetEnumerator(), _source.Info.ExactCount ?? -1);
    }

    public ParallelReverseEnumerator<T, TEnumerator> GetSliceEnumerator(int start, int count)
    {
        int total = _source.SliceCount;
        int sourceStart = total - start - count;
        return new(_source.GetSliceEnumerator(sourceStart, count), count);
    }

    public object? CreatePartitionSession(int workerCount, bool ordered)
    {
        T[] items = ParallelSourceHelpers.ToArray<T, TSource, TEnumerator>(_source, _options, forceOrdered: true);
        Array.Reverse(items);
        return new MaterializedSliceSession<T>(items, items.Length, workerCount);
    }

    public ParallelReverseEnumerator<T, TEnumerator> GetPartitionEnumerator(int workerId, object? session)
    {
        MaterializedSliceSession<T> slice = (MaterializedSliceSession<T>)session!;
        slice.GetSliceRange(workerId, out int start, out int count);
        return new(slice.Items, start, start + count);
    }

    public int Count() => _source.Count();
}
