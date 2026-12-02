using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Parallel.Abstractions;

namespace VeloLinq.Structures.Parallel.Operators;

/// <summary>
/// Represents a parallelizable source that combines elements from two parallel sources using a result selector.
/// </summary>
/// <typeparam name="TFirst">The type of elements in the first source.</typeparam>
/// <typeparam name="TSecond">The type of elements in the second source.</typeparam>
/// <typeparam name="TResult">The type of elements in the resulting sequence.</typeparam>
/// <typeparam name="TFirstSource">The type of the first parallel source.</typeparam>
/// <typeparam name="TFirstEnumerator">The enumerator type of the first parallel source.</typeparam>
/// <typeparam name="TSecondSource">The type of the second parallel source.</typeparam>
/// <typeparam name="TSecondEnumerator">The enumerator type of the second parallel source.</typeparam>
public readonly struct ParallelZipSource<TFirst, TSecond, TResult, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>
    : IVeloParallelSource<TResult, ParallelZipEnumerator<TFirst, TSecond, TResult, TFirstEnumerator, TSecondEnumerator>>
    where TFirstSource : struct, IVeloParallelSource<TFirst, TFirstEnumerator>
    where TFirstEnumerator : struct, IVeloEnumerator<TFirst>
    where TSecondSource : struct, IVeloParallelSource<TSecond, TSecondEnumerator>
    where TSecondEnumerator : struct, IVeloEnumerator<TSecond>
{
    private readonly TFirstSource _first;
    private readonly TSecondSource _second;
    private readonly Func<TFirst, TSecond, TResult> _resultSelector;
    private readonly ParallelQueryOptions _options;

    /// <inheritdoc />
    public SequenceInfo Info => _first.Info.AfterZip(_second.Info);

    /// <inheritdoc />
    public bool CanSlice => _first.CanSlice && _second.CanSlice
        && _first.Info.ExactCount is int fExact && fExact == _first.SliceCount
        && _second.Info.ExactCount is int sExact && sExact == _second.SliceCount;

    /// <inheritdoc />
    public bool PreservesIndices => _first.PreservesIndices && _second.PreservesIndices;
    /// <inheritdoc />
    public int SliceCount => CanSlice ? Math.Min(_first.SliceCount, _second.SliceCount) : 0;

    internal ParallelZipSource(
        TFirstSource first,
        TSecondSource second,
        Func<TFirst, TSecond, TResult> resultSelector,
        ParallelQueryOptions options)
    {
        ArgumentNullException.ThrowIfNull(resultSelector);
        _first = first;
        _second = second;
        _resultSelector = resultSelector;
        _options = options;
    }

    /// <inheritdoc />
    public ParallelZipEnumerator<TFirst, TSecond, TResult, TFirstEnumerator, TSecondEnumerator> GetEnumerator()
        => new(_first.GetEnumerator(), _second.GetEnumerator(), _resultSelector);

    /// <inheritdoc />
    public ParallelZipEnumerator<TFirst, TSecond, TResult, TFirstEnumerator, TSecondEnumerator> GetSliceEnumerator(int start, int count)
        => new(_first.GetSliceEnumerator(start, count), _second.GetSliceEnumerator(start, count), _resultSelector);

    /// <inheritdoc />
    public object? CreatePartitionSession(int workerCount, bool ordered)
    {
        TFirst[] firstArr = ParallelSourceHelpers.ToArray<TFirst, TFirstSource, TFirstEnumerator>(_first, _options, forceOrdered: true);
        TSecond[] secondArr = ParallelSourceHelpers.ToArray<TSecond, TSecondSource, TSecondEnumerator>(_second, _options, forceOrdered: true);
        return new ZipSliceSession<TFirst, TSecond>(firstArr, secondArr, workerCount);
    }

    /// <inheritdoc />
    public ParallelZipEnumerator<TFirst, TSecond, TResult, TFirstEnumerator, TSecondEnumerator> GetPartitionEnumerator(int workerId, object? session)
    {
        ZipSliceSession<TFirst, TSecond> zip = (ZipSliceSession<TFirst, TSecond>)session!;
        zip.GetSliceRange(workerId, out int start, out int count);
        return new(zip.First, zip.Second, start, start + count, _resultSelector);
    }

    /// <inheritdoc />
    public int Count()
    {
        if (Info.ExactCount is int exact)
            return exact;

        ParallelZipEnumerator<TFirst, TSecond, TResult, TFirstEnumerator, TSecondEnumerator> enumerator = GetEnumerator();
        return VeloTerminals.Count<TResult, ParallelZipEnumerator<TFirst, TSecond, TResult, TFirstEnumerator, TSecondEnumerator>>(ref enumerator);
    }
}

internal sealed class ZipSliceSession<TFirst, TSecond> : IChunkedOrderedSession
{
    private int _nextWorker;
    private readonly int[] _assignedChunk;

    public TFirst[] First { get; }
    public TSecond[] Second { get; }
    public int Count { get; }
    public int WorkerCount { get; }

    public ZipSliceSession(TFirst[] first, TSecond[] second, int workerCount)
    {
        First = first;
        Second = second;
        Count = Math.Min(first.Length, second.Length);
        WorkerCount = Math.Max(1, workerCount);
        _assignedChunk = new int[WorkerCount];
        Array.Fill(_assignedChunk, -1);
    }

    public void GetSliceRange(int workerId, out int start, out int count)
    {
        int sliceIndex = (uint)workerId < (uint)_assignedChunk.Length && _assignedChunk[workerId] >= 0
            ? _assignedChunk[workerId]
            : workerId;
        start = (int)((long)sliceIndex * Count / WorkerCount);
        int end = (int)((long)(sliceIndex + 1) * Count / WorkerCount);
        count = end - start;
    }

    public bool TryAcquireNextChunk(int workerId, CancellationToken ct, out long chunkId)
    {
        ct.ThrowIfCancellationRequested();
        int idx = Interlocked.Increment(ref _nextWorker) - 1;
        if (idx >= WorkerCount)
        {
            chunkId = 0;
            return false;
        }

        _assignedChunk[workerId] = idx;
        chunkId = idx;
        return true;
    }

    public void Dispose() { }
}
