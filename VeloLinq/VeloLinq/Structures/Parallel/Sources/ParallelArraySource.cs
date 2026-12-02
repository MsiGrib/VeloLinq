using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Parallel.Sources;

/// <summary>
/// Represents a parallelizable source backed by an array.
/// </summary>
/// <typeparam name="T">The type of elements in the array.</typeparam>
public readonly struct ParallelArraySource<T> : IVeloParallelSource<T, ParallelArrayEnumerator<T>>
{
    private readonly T[] _items;

    internal T[] Items => _items;

    /// <inheritdoc />
    public SequenceInfo Info => new(
        _items.Length,
        _items.Length,
        true,
        _items.Length == 0,
        false);

    /// <inheritdoc />
    public bool CanSlice => true;
    /// <inheritdoc />
    public bool PreservesIndices => true;
    /// <inheritdoc />
    public int SliceCount => _items.Length;

    internal ParallelArraySource(T[] items)
        => _items = items;

    /// <inheritdoc />
    public ParallelArrayEnumerator<T> GetEnumerator()
        => new(_items, 0, _items.Length);

    /// <inheritdoc />
    public ParallelArrayEnumerator<T> GetSliceEnumerator(int start, int count)
        => new(_items, start, start + count);

    /// <inheritdoc />
    public object? CreatePartitionSession(int workerCount, bool ordered)
        => null;

    /// <inheritdoc />
    public ParallelArrayEnumerator<T> GetPartitionEnumerator(int workerId, object? session)
        => GetEnumerator();

    /// <inheritdoc />
    public int Count()
        => _items.Length;
}
