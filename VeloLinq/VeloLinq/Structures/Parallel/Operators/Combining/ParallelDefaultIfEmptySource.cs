using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Parallel.Abstractions;

namespace VeloLinq.Structures.Parallel.Operators;

public readonly struct ParallelDefaultIfEmptySource<T, TSource, TEnumerator>
    : IVeloParallelSource<T, ParallelDefaultIfEmptyEnumerator<T, TEnumerator>>
    where TSource : struct, IVeloParallelSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;
    private readonly T _defaultValue;
    private readonly ParallelQueryOptions _options;

    public SequenceInfo Info => _source.Info.AfterDefaultIfEmpty();

    public bool CanSlice => _source.Info.IsKnownEmpty || _source.Info.ExactCount == 0
        || (_source.CanSlice && _source.Info.ExactCount > 0);

    public bool PreservesIndices => _source.PreservesIndices;

    public int SliceCount
    {
        get
        {
            if (_source.Info.IsKnownEmpty || _source.Info.ExactCount == 0)
                return 1;

            return CanSlice ? _source.SliceCount : 0;
        }
    }

    internal ParallelDefaultIfEmptySource(TSource source, T defaultValue, ParallelQueryOptions options)
    {
        _source = source;
        _defaultValue = defaultValue;
        _options = options;
    }

    public ParallelDefaultIfEmptyEnumerator<T, TEnumerator> GetEnumerator()
    {
        if (_source.Info.IsKnownEmpty || _source.Info.ExactCount == 0)
            return new([_defaultValue], 0, 1);

        return new(_source.GetEnumerator(), _defaultValue);
    }

    public ParallelDefaultIfEmptyEnumerator<T, TEnumerator> GetSliceEnumerator(int start, int count)
    {
        if (_source.Info.IsKnownEmpty || _source.Info.ExactCount == 0)
            return count > 0 ? new([_defaultValue], 0, 1) : new([], 0, 0);

        return new(_source.GetSliceEnumerator(start, count), _defaultValue);
    }

    public object? CreatePartitionSession(int workerCount, bool ordered)
    {
        T[] items = ParallelSourceHelpers.ToArray<T, TSource, TEnumerator>(_source, _options, forceOrdered: ordered);
        if (items.Length == 0)
            items = [_defaultValue];

        return new MaterializedSliceSession<T>(items, items.Length, workerCount);
    }

    public ParallelDefaultIfEmptyEnumerator<T, TEnumerator> GetPartitionEnumerator(int workerId, object? session)
    {
        MaterializedSliceSession<T> slice = (MaterializedSliceSession<T>)session!;
        slice.GetSliceRange(workerId, out int start, out int count);
        return new(slice.Items, start, start + count);
    }

    public int Count()
    {
        if (Info.ExactCount is int exact)
            return exact;

        ParallelDefaultIfEmptyEnumerator<T, TEnumerator> enumerator = GetEnumerator();
        return VeloTerminals.Count<T, ParallelDefaultIfEmptyEnumerator<T, TEnumerator>>(ref enumerator);
    }
}
