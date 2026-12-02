using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Parallel.Sources;

public readonly struct ParallelListSource<T> : IVeloParallelSource<T, ParallelListEnumerator<T>>
{
    private readonly List<T> _items;

    internal List<T> Items => _items;

    public SequenceInfo Info => new(
        _items.Count,
        _items.Count,
        true,
        _items.Count == 0,
        false);

    public bool CanSlice => true;
    public bool PreservesIndices => true;
    public int SliceCount => _items.Count;

    internal ParallelListSource(List<T> items)
        => _items = items;

    public ParallelListEnumerator<T> GetEnumerator()
        => new(_items, 0, _items.Count);

    public ParallelListEnumerator<T> GetSliceEnumerator(int start, int count)
        => new(_items, start, start + count);

    public object? CreatePartitionSession(int workerCount, bool ordered)
        => null;

    public ParallelListEnumerator<T> GetPartitionEnumerator(int workerId, object? session)
        => GetEnumerator();

    public int Count()
        => _items.Count;
}
