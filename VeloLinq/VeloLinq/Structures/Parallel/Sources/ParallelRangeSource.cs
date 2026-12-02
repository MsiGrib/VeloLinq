using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Parallel.Sources;

/// <summary>
/// Represents a parallelizable source that generates a sequence of integral numbers within a specified range.
/// </summary>
public readonly struct ParallelRangeSource : IVeloParallelSource<int, ParallelRangeEnumerator>
{
    private readonly int _start;
    private readonly int _count;

    /// <inheritdoc />
    public SequenceInfo Info => new(_count, _count, true, _count == 0, true);

    /// <inheritdoc />
    public bool CanSlice => true;
    /// <inheritdoc />
    public bool PreservesIndices => true;
    /// <inheritdoc />
    public int SliceCount => _count;

    internal ParallelRangeSource(int start, int count)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        if (count > 0 && (long)start + count - 1 > int.MaxValue)
            throw new ArgumentOutOfRangeException(nameof(count));

        _start = start;
        _count = count;
    }

    /// <inheritdoc />
    public ParallelRangeEnumerator GetEnumerator()
        => new(_start, _count);

    /// <inheritdoc />
    public ParallelRangeEnumerator GetSliceEnumerator(int start, int count)
        => new(_start + start, count);

    /// <inheritdoc />
    public object? CreatePartitionSession(int workerCount, bool ordered)
        => null;

    /// <inheritdoc />
    public ParallelRangeEnumerator GetPartitionEnumerator(int workerId, object? session)
        => GetEnumerator();

    /// <inheritdoc />
    public int Count()
        => _count;
}
