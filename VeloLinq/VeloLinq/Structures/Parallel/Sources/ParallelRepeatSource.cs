using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Parallel.Sources;

public readonly struct ParallelRepeatSource<T> : IVeloParallelSource<T, ParallelRepeatEnumerator<T>>
{
    private readonly T _element;
    private readonly int _count;

    public SequenceInfo Info => new(_count, _count, true, _count == 0, true);

    public bool CanSlice => true;
    public bool PreservesIndices => true;
    public int SliceCount => _count;

    internal ParallelRepeatSource(T element, int count)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        _element = element;
        _count = count;
    }

    public ParallelRepeatEnumerator<T> GetEnumerator()
        => new(_element, _count);

    public ParallelRepeatEnumerator<T> GetSliceEnumerator(int start, int count)
        => new(_element, count);

    public object? CreatePartitionSession(int workerCount, bool ordered)
        => null;

    public ParallelRepeatEnumerator<T> GetPartitionEnumerator(int workerId, object? session)
        => GetEnumerator();

    public int Count()
        => _count;
}
