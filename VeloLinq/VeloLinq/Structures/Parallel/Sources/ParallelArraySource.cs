using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Parallel.Sources;

public readonly struct ParallelArraySource<T> : IVeloParallelSource<T, ParallelArrayEnumerator<T>>
{
    private readonly T[] _items;

    internal T[] Items => _items;

    public SequenceInfo Info => new(
        _items.Length,
        _items.Length,
        true,
        _items.Length == 0,
        false);

    public bool CanSlice => true;
    public bool PreservesIndices => true;
    public int SliceCount => _items.Length;

    internal ParallelArraySource(T[] items)
        => _items = items;

    public ParallelArrayEnumerator<T> GetEnumerator()
        => new(_items, 0, _items.Length);

    public ParallelArrayEnumerator<T> GetSliceEnumerator(int start, int count)
        => new(_items, start, start + count);

    public object? CreatePartitionSession(int workerCount, bool ordered)
        => null;

    public ParallelArrayEnumerator<T> GetPartitionEnumerator(int workerId, object? session)
        => GetEnumerator();

    public int Count()
        => _items.Length;
}
