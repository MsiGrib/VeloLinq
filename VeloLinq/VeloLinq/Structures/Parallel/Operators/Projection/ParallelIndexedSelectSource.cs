using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Parallel.Abstractions;

namespace VeloLinq.Structures.Parallel.Operators;

/// <summary>
/// Represents a parallelizable source that projects each element using an index-aware selector.
/// </summary>
/// <typeparam name="T">The type of elements in the underlying source.</typeparam>
/// <typeparam name="TResult">The type of elements in the projected sequence.</typeparam>
/// <typeparam name="TSource">The type of the underlying parallel source.</typeparam>
/// <typeparam name="TEnumerator">The enumerator type of the underlying parallel source.</typeparam>
public readonly struct ParallelIndexedSelectSource<T, TResult, TSource, TEnumerator>
    : IVeloParallelSource<TResult, ParallelIndexedSelectEnumerator<T, TResult, TEnumerator>>
    where TSource : struct, IVeloParallelSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;
    private readonly Func<T, int, TResult> _selector;
    private readonly ParallelQueryOptions _options;

    /// <inheritdoc />
    public SequenceInfo Info => _source.Info.AfterSelect();
    /// <inheritdoc />
    public bool CanSlice => _source.CanSlice && _source.PreservesIndices;
    /// <inheritdoc />
    public bool PreservesIndices => _source.PreservesIndices;
    /// <inheritdoc />
    public int SliceCount => CanSlice ? _source.SliceCount : 0;

    internal ParallelIndexedSelectSource(TSource source, Func<T, int, TResult> selector, ParallelQueryOptions options)
    {
        ArgumentNullException.ThrowIfNull(selector);
        _source = source;
        _selector = selector;
        _options = options;
    }

    /// <inheritdoc />
    public ParallelIndexedSelectEnumerator<T, TResult, TEnumerator> GetEnumerator()
        => new(_source.GetEnumerator(), _selector, 0);

    /// <inheritdoc />
    public ParallelIndexedSelectEnumerator<T, TResult, TEnumerator> GetSliceEnumerator(int start, int count)
        => new(_source.GetSliceEnumerator(start, count), _selector, start);

    /// <inheritdoc />
    public object? CreatePartitionSession(int workerCount, bool ordered)
    {
        T[] items = ParallelSourceHelpers.ToArray<T, TSource, TEnumerator>(_source, _options, forceOrdered: true);
        return new MaterializedSliceSession<T>(items, items.Length, workerCount);
    }

    /// <inheritdoc />
    public ParallelIndexedSelectEnumerator<T, TResult, TEnumerator> GetPartitionEnumerator(int workerId, object? session)
    {
        MaterializedSliceSession<T> sliceSession = (MaterializedSliceSession<T>)session!;
        sliceSession.GetSliceRange(workerId, out int start, out int count);
        return new(sliceSession.Items, start, start + count, _selector);
    }

    /// <inheritdoc />
    public int Count()
    {
        if (Info.ExactCount is int exact)
            return exact;

        if (Info.IsKnownEmpty)
            return 0;

        ParallelIndexedSelectEnumerator<T, TResult, TEnumerator> enumerator = GetEnumerator();
        return VeloTerminals.Count<TResult, ParallelIndexedSelectEnumerator<T, TResult, TEnumerator>>(ref enumerator);
    }
}
