using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Parallel.Abstractions;

namespace VeloLinq.Structures.Parallel.Operators;

/// <summary>
/// Represents a parallelizable source that yields the elements of the underlying source or a specified default value if empty.
/// </summary>
/// <typeparam name="T">The type of elements in the sequence.</typeparam>
/// <typeparam name="TSource">The type of the underlying parallel source.</typeparam>
/// <typeparam name="TEnumerator">The enumerator type of the underlying parallel source.</typeparam>
public readonly struct ParallelDefaultIfEmptySource<T, TSource, TEnumerator>
    : IVeloParallelSource<T, ParallelDefaultIfEmptyEnumerator<T, TEnumerator>>
    where TSource : struct, IVeloParallelSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;
    private readonly T _defaultValue;
    private readonly ParallelQueryOptions _options;

    /// <inheritdoc />
    public SequenceInfo Info => _source.Info.AfterDefaultIfEmpty();

    /// <inheritdoc />
    public bool CanSlice => _source.Info.IsKnownEmpty || _source.Info.ExactCount == 0
        || (_source.CanSlice && _source.Info.ExactCount > 0);

    /// <inheritdoc />
    public bool PreservesIndices => _source.PreservesIndices;

    /// <inheritdoc />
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

    /// <inheritdoc />
    public ParallelDefaultIfEmptyEnumerator<T, TEnumerator> GetEnumerator()
    {
        if (_source.Info.IsKnownEmpty || _source.Info.ExactCount == 0)
            return new([_defaultValue], 0, 1);

        return new(_source.GetEnumerator(), _defaultValue);
    }

    /// <inheritdoc />
    public ParallelDefaultIfEmptyEnumerator<T, TEnumerator> GetSliceEnumerator(int start, int count)
    {
        if (_source.Info.IsKnownEmpty || _source.Info.ExactCount == 0)
            return count > 0 ? new([_defaultValue], 0, 1) : new([], 0, 0);

        return new(_source.GetSliceEnumerator(start, count), _defaultValue);
    }

    /// <inheritdoc />
    public object? CreatePartitionSession(int workerCount, bool ordered)
    {
        T[] items = ParallelSourceHelpers.ToArray<T, TSource, TEnumerator>(_source, _options, forceOrdered: ordered);
        if (items.Length == 0)
            items = [_defaultValue];

        return new MaterializedSliceSession<T>(items, items.Length, workerCount);
    }

    /// <inheritdoc />
    public ParallelDefaultIfEmptyEnumerator<T, TEnumerator> GetPartitionEnumerator(int workerId, object? session)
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

        ParallelDefaultIfEmptyEnumerator<T, TEnumerator> enumerator = GetEnumerator();
        return VeloTerminals.Count<T, ParallelDefaultIfEmptyEnumerator<T, TEnumerator>>(ref enumerator);
    }
}
