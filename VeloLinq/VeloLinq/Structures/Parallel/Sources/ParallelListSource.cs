using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Parallel.Sources;

/// <summary>
/// Represents a parallelizable source backed by a <see cref="List{T}"/>.
/// </summary>
/// <typeparam name="T">The type of elements in the list.</typeparam>
public readonly struct ParallelListSource<T> : IVeloParallelSource<T, ParallelListEnumerator<T>>
{
    private readonly List<T> _items;

    internal List<T> Items => _items;

    /// <inheritdoc />
    public SequenceInfo Info => new(
        _items.Count,
        _items.Count,
        true,
        _items.Count == 0,
        false);

    /// <inheritdoc />
    public bool CanSlice => true;
    /// <inheritdoc />
    public bool PreservesIndices => true;
    /// <inheritdoc />
    public int SliceCount => _items.Count;

    internal ParallelListSource(List<T> items)
        => _items = items;

    /// <inheritdoc />
    public ParallelListEnumerator<T> GetEnumerator()
        => new(_items, 0, _items.Count);

    /// <inheritdoc />
    public ParallelListEnumerator<T> GetSliceEnumerator(int start, int count)
        => new(_items, start, start + count);

    /// <inheritdoc />
    public object? CreatePartitionSession(int workerCount, bool ordered)
        => null;

    /// <inheritdoc />
    public ParallelListEnumerator<T> GetPartitionEnumerator(int workerId, object? session)
        => GetEnumerator();

    /// <inheritdoc />
    public int Count()
        => _items.Count;
}
