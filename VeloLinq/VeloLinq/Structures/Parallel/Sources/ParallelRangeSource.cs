using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Parallel.Sources;

public readonly struct ParallelRangeSource : IVeloParallelSource<int, ParallelRangeEnumerator>
{
    private readonly int _start;
    private readonly int _count;

    public SequenceInfo Info => new(_count, _count, true, _count == 0, true);

    public bool CanSlice => true;
    public bool PreservesIndices => true;
    public int SliceCount => _count;

    internal ParallelRangeSource(int start, int count)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        if (count > 0 && (long)start + count - 1 > int.MaxValue)
            throw new ArgumentOutOfRangeException(nameof(count));

        _start = start;
        _count = count;
    }

    public ParallelRangeEnumerator GetEnumerator()
        => new(_start, _count);

    public ParallelRangeEnumerator GetSliceEnumerator(int start, int count)
        => new(_start + start, count);

    public object? CreatePartitionSession(int workerCount, bool ordered)
        => null;

    public ParallelRangeEnumerator GetPartitionEnumerator(int workerId, object? session)
        => GetEnumerator();

    public int Count()
        => _count;
}
