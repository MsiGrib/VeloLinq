using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Parallel.Abstractions;
using VeloLinq.Structures.Parallel.Sources;

namespace VeloLinq.Structures.Parallel.Operators;

/// <summary>
/// Represents a parallelizable source that produces the set union of two parallel sources.
/// </summary>
/// <typeparam name="T">The type of elements in the sequences.</typeparam>
/// <typeparam name="TFirstSource">The type of the first parallel source.</typeparam>
/// <typeparam name="TFirstEnumerator">The enumerator type of the first parallel source.</typeparam>
/// <typeparam name="TSecondSource">The type of the second parallel source.</typeparam>
/// <typeparam name="TSecondEnumerator">The enumerator type of the second parallel source.</typeparam>
public readonly struct ParallelUnionSource<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>
    : IVeloParallelSource<T, ParallelArrayEnumerator<T>>
    where TFirstSource : struct, IVeloParallelSource<T, TFirstEnumerator>
    where TFirstEnumerator : struct, IVeloEnumerator<T>
    where TSecondSource : struct, IVeloParallelSource<T, TSecondEnumerator>
    where TSecondEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TFirstSource _first;
    private readonly TSecondSource _second;
    private readonly IEqualityComparer<T>? _comparer;
    private readonly ParallelQueryOptions _options;

    /// <inheritdoc />
    public SequenceInfo Info => _first.Info.AfterConcat(_second.Info).AfterDistinct();
    /// <inheritdoc />
    public bool CanSlice => false;
    /// <inheritdoc />
    public bool PreservesIndices => false;
    /// <inheritdoc />
    public int SliceCount => 0;

    internal ParallelUnionSource(
        TFirstSource first,
        TSecondSource second,
        IEqualityComparer<T>? comparer,
        ParallelQueryOptions options)
    {
        _first = first;
        _second = second;
        _comparer = comparer;
        _options = options;
    }

    /// <inheritdoc />
    public ParallelArrayEnumerator<T> GetEnumerator()
    {
        T[] items = ParallelSetEngine.Union<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>(
            _first, _second, _comparer, _options);
        return new(items, 0, items.Length);
    }

    /// <inheritdoc />
    public ParallelArrayEnumerator<T> GetSliceEnumerator(int start, int count)
        => throw new InvalidOperationException("Union does not support direct slicing.");

    /// <inheritdoc />
    public object? CreatePartitionSession(int workerCount, bool ordered)
    {
        T[] items = ParallelSetEngine.Union<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>(
            _first, _second, _comparer, _options);
        return new MaterializedSliceSession<T>(items, items.Length, workerCount);
    }

    /// <inheritdoc />
    public ParallelArrayEnumerator<T> GetPartitionEnumerator(int workerId, object? session)
    {
        MaterializedSliceSession<T> slice = (MaterializedSliceSession<T>)session!;
        slice.GetSliceRange(workerId, out int start, out int count);
        return new(slice.Items, start, start + count);
    }

    /// <inheritdoc />
    public int Count()
        => ParallelSetEngine.Union<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>(
            _first, _second, _comparer, _options).Length;
}
