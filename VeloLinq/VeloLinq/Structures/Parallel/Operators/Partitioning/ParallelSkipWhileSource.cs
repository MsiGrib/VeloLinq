using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Parallel.Abstractions;

namespace VeloLinq.Structures.Parallel.Operators;

/// <summary>
/// Represents a parallelizable source that bypasses elements as long as a specified condition is true.
/// </summary>
/// <typeparam name="T">The type of elements in the sequence.</typeparam>
/// <typeparam name="TSource">The type of the underlying parallel source.</typeparam>
/// <typeparam name="TEnumerator">The enumerator type of the underlying parallel source.</typeparam>
/// <typeparam name="TPredicate">The value-type predicate tested against leading elements.</typeparam>
public readonly struct ParallelSkipWhileSource<T, TSource, TEnumerator, TPredicate>
    : IVeloParallelSource<T, ParallelSkipWhileEnumerator<T, TEnumerator, TPredicate>>
    where TSource : struct, IVeloParallelSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
    where TPredicate : struct, IPredicate<T>
{
    private readonly TSource _source;
    private readonly TPredicate _predicate;
    private readonly ParallelQueryOptions _options;

    /// <inheritdoc />
    public SequenceInfo Info => _source.Info.AfterWhile();
    /// <inheritdoc />
    public bool CanSlice => false;
    /// <inheritdoc />
    public bool PreservesIndices => false;
    /// <inheritdoc />
    public int SliceCount => 0;

    internal ParallelSkipWhileSource(TSource source, TPredicate predicate, ParallelQueryOptions options)
    {
        _source = source;
        _predicate = predicate;
        _options = options;
    }

    /// <inheritdoc />
    public ParallelSkipWhileEnumerator<T, TEnumerator, TPredicate> GetEnumerator()
        => new(_source.GetEnumerator(), _predicate);

    /// <inheritdoc />
    public ParallelSkipWhileEnumerator<T, TEnumerator, TPredicate> GetSliceEnumerator(int start, int count)
        => throw new InvalidOperationException("SkipWhile does not support direct slicing.");

    /// <inheritdoc />
    public object? CreatePartitionSession(int workerCount, bool ordered)
    {
        T[] all = ParallelSourceHelpers.ToArray<T, TSource, TEnumerator>(_source, _options, forceOrdered: true);
        TPredicate pred = _predicate;
        int i = 0;
        CancellationToken ct = _options.CancellationToken;
        while (i < all.Length)
        {
            if ((i & 255) == 0)
                ct.ThrowIfCancellationRequested();
            if (!pred.Invoke(all[i]))
                break;
            i++;
        }

        return new SkipSliceSession<T>(all, i, all.Length - i, workerCount);
    }

    /// <inheritdoc />
    public ParallelSkipWhileEnumerator<T, TEnumerator, TPredicate> GetPartitionEnumerator(int workerId, object? session)
    {
        SkipSliceSession<T> slice = (SkipSliceSession<T>)session!;
        slice.GetSliceRange(workerId, out int start, out int count);
        return new(slice.Items, slice.Offset + start, slice.Offset + start + count);
    }

    /// <inheritdoc />
    public int Count()
    {
        ParallelSkipWhileEnumerator<T, TEnumerator, TPredicate> enumerator = GetEnumerator();
        return VeloTerminals.Count<T, ParallelSkipWhileEnumerator<T, TEnumerator, TPredicate>>(ref enumerator);
    }
}

internal sealed class SkipSliceSession<T> : IChunkedOrderedSession
{
    private int _nextWorker;
    private readonly int[] _assignedChunk;

    public T[] Items { get; }
    public int Offset { get; }
    public int Count { get; }
    public int WorkerCount { get; }

    public SkipSliceSession(T[] items, int offset, int count, int workerCount)
    {
        Items = items;
        Offset = offset;
        Count = count;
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
