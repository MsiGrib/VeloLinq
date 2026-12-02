using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Parallel.Sources;

/// <summary>
/// Represents a parallelizable source that generates a sequence containing one repeated value.
/// </summary>
/// <typeparam name="T">The type of the repeated element.</typeparam>
public readonly struct ParallelRepeatSource<T> : IVeloParallelSource<T, ParallelRepeatEnumerator<T>>
{
    private readonly T _element;
    private readonly int _count;

    /// <inheritdoc />
    public SequenceInfo Info => new(_count, _count, true, _count == 0, true);

    /// <inheritdoc />
    public bool CanSlice => true;
    /// <inheritdoc />
    public bool PreservesIndices => true;
    /// <inheritdoc />
    public int SliceCount => _count;

    internal ParallelRepeatSource(T element, int count)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        _element = element;
        _count = count;
    }

    /// <inheritdoc />
    public ParallelRepeatEnumerator<T> GetEnumerator()
        => new(_element, _count);

    /// <inheritdoc />
    public ParallelRepeatEnumerator<T> GetSliceEnumerator(int start, int count)
        => new(_element, count);

    /// <inheritdoc />
    public object? CreatePartitionSession(int workerCount, bool ordered)
        => null;

    /// <inheritdoc />
    public ParallelRepeatEnumerator<T> GetPartitionEnumerator(int workerId, object? session)
        => GetEnumerator();

    /// <inheritdoc />
    public int Count()
        => _count;
}
