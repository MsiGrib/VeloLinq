using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Parallel.Sources;

/// <summary>
/// Represents a parallelizable source backed by a bounded array buffer.
/// </summary>
/// <typeparam name="T">The type of elements in the buffer.</typeparam>
public readonly struct ParallelBufferSource<T> : IVeloParallelSource<T, ParallelArrayEnumerator<T>>
{
    private readonly T[] _items;
    private readonly int _count;

    internal T[] Items => _items;
    internal int ItemCount => _count;

    /// <inheritdoc />
    public SequenceInfo Info => new(_count, _count, true, _count == 0, false);

    /// <inheritdoc />
    public bool CanSlice => true;
    /// <inheritdoc />
    public bool PreservesIndices => true;
    /// <inheritdoc />
    public int SliceCount => _count;

    internal ParallelBufferSource(T[] items, int count)
    {
        _items = items;
        _count = count;
    }

    /// <inheritdoc />
    public ParallelArrayEnumerator<T> GetEnumerator()
        => new(_items, 0, _count);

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
        => _count;
}
