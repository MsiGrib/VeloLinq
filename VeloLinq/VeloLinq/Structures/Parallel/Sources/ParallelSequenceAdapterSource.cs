using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Parallel.Abstractions;

namespace VeloLinq.Structures.Parallel.Sources;

internal sealed class ChunkedVeloSession<T, TSource, TEnumerator> : IChunkedOrderedSession
    where TSource : struct, IVeloSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private const int OrderedChunkSize = 64;

    private TEnumerator _enumerator;
    private readonly Lock _lock = new();
    private readonly T[][]? _workerBuffers;
    private readonly int[]? _workerCounts;
    private long _nextChunkId;
    private bool _exhausted;

    public ChunkedVeloSession(TSource source, int workerCount = 0)
    {
        _enumerator = source.GetEnumerator();
        if (workerCount > 0)
        {
            _workerBuffers = new T[workerCount][];
            _workerCounts = new int[workerCount];
            for (int i = 0; i < workerCount; i++)
                _workerBuffers[i] = new T[OrderedChunkSize];
        }
    }

    public int ReadChunk(T[] destination, int maxCount)
    {
        if (_exhausted)
            return 0;

        lock (_lock)
        {
            if (_exhausted)
                return 0;

            int read = 0;
            while (read < maxCount)
            {
                if (!_enumerator.MoveNext())
                {
                    _exhausted = true;
                    break;
                }

                destination[read++] = _enumerator.Current;
            }

            return read;
        }
    }

    public bool TryAcquireNextChunk(int workerId, CancellationToken ct, out long chunkId)
    {
        ct.ThrowIfCancellationRequested();

        if (_exhausted || _workerBuffers is null || _workerCounts is null)
        {
            chunkId = 0;
            return false;
        }

        lock (_lock)
        {
            if (_exhausted)
            {
                chunkId = 0;
                _workerCounts[workerId] = 0;
                return false;
            }

            T[] buf = _workerBuffers[workerId];
            int read = 0;
            while (read < OrderedChunkSize)
            {
                ct.ThrowIfCancellationRequested();
                if (!_enumerator.MoveNext())
                {
                    _exhausted = true;
                    break;
                }

                buf[read++] = _enumerator.Current;
            }

            _workerCounts[workerId] = read;
            if (read == 0)
            {
                chunkId = 0;
                return false;
            }

            chunkId = _nextChunkId++;
            return true;
        }
    }

    public bool TryGetAcquiredChunk(int workerId, out T[] buffer, out int count)
    {
        if (_workerBuffers is not null && _workerCounts is not null)
        {
            buffer = _workerBuffers[workerId];
            count = _workerCounts[workerId];
            return true;
        }

        buffer = [];
        count = 0;
        return false;
    }

    public void Dispose()
    {
        lock (_lock)
        {
            _exhausted = true;
            _enumerator.Dispose();
        }
    }
}

public readonly struct ParallelSequenceAdapterSource<T, TSource, TEnumerator>
    : IVeloParallelSource<T, ParallelSequenceAdapterEnumerator<T, TSource, TEnumerator>>
    where TSource : struct, IVeloSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;

    public SequenceInfo Info => _source.Info;
    public bool CanSlice => false;
    public bool PreservesIndices => false;
    public int SliceCount => 0;

    internal ParallelSequenceAdapterSource(TSource source)
        => _source = source;

    public ParallelSequenceAdapterEnumerator<T, TSource, TEnumerator> GetEnumerator()
        => new(_source.GetEnumerator());

    public ParallelSequenceAdapterEnumerator<T, TSource, TEnumerator> GetSliceEnumerator(int start, int count)
        => throw new InvalidOperationException("Source does not support slicing.");

    public object? CreatePartitionSession(int workerCount, bool ordered)
        => new ChunkedVeloSession<T, TSource, TEnumerator>(_source, ordered ? workerCount : 0);

    public ParallelSequenceAdapterEnumerator<T, TSource, TEnumerator> GetPartitionEnumerator(int workerId, object? session)
        => new((ChunkedVeloSession<T, TSource, TEnumerator>)session!, workerId);

    public int Count()
        => _source.Count();
}
