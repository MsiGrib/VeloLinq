using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Parallel.Sources;

public readonly struct ParallelBufferSource<T> : IVeloParallelSource<T, ParallelArrayEnumerator<T>>
{
    private readonly T[] _items;
    private readonly int _count;

    internal T[] Items => _items;
    internal int ItemCount => _count;

    public SequenceInfo Info => new(_count, _count, true, _count == 0, false);

    public bool CanSlice => true;
    public bool PreservesIndices => true;
    public int SliceCount => _count;

    internal ParallelBufferSource(T[] items, int count)
    {
        _items = items;
        _count = count;
    }

    public ParallelArrayEnumerator<T> GetEnumerator()
        => new(_items, 0, _count);

    public ParallelArrayEnumerator<T> GetSliceEnumerator(int start, int count)
        => new(_items, start, start + count);

    public object? CreatePartitionSession(int workerCount, bool ordered)
        => null;

    public ParallelArrayEnumerator<T> GetPartitionEnumerator(int workerId, object? session)
        => GetEnumerator();

    public int Count()
        => _count;
}
