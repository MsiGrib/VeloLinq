using System.Collections.Concurrent;

namespace VeloLinq.Structures.Parallel.Abstractions;

internal interface IParallelWorkerAction
{
    void Execute(int workerId);
}

internal interface IChunkedOrderedSession : IDisposable
{
    bool TryAcquireNextChunk(int workerId, CancellationToken ct, out long chunkId);
}

internal static class ParallelExecutionEngine
{
    internal const int DefaultSliceParallelThreshold = 512;

    internal static bool ShouldRunParallel(int itemCount, ParallelQueryOptions options)
    {
        options.CancellationToken.ThrowIfCancellationRequested();

        int dop = options.EffectiveDegreeOfParallelism;
        if (dop <= 1)
            return false;

        if (itemCount == 0)
            return false;

        if (options.ExecutionMode == ParallelExecutionMode.ForceParallelism)
            return itemCount > 1 || itemCount < 0;

        if (itemCount < 0)
            return true;

        if (options.HasDegreeOfParallelism)
            return itemCount >= Math.Max(2, dop);

        return itemCount >= DefaultSliceParallelThreshold;
    }

    internal static int GetWorkerCount(int itemCount, ParallelQueryOptions options)
    {
        int dop = Math.Max(1, options.EffectiveDegreeOfParallelism);
        return itemCount > 0 ? Math.Min(dop, itemCount) : dop;
    }

    internal static void Run<TAction>(int workerCount, CancellationToken cancellationToken, TAction action)
        where TAction : struct, IParallelWorkerAction
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (workerCount <= 1)
        {
            try
            {
                action.Execute(0);
            }
            catch (OperationCanceledException oce) when (cancellationToken.IsCancellationRequested && oce.CancellationToken == cancellationToken)
            {
                throw;
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw new OperationCanceledException(cancellationToken);
            }
            catch (Exception ex) when (ex is not AggregateException)
            {
                throw new AggregateException(ex);
            }

            cancellationToken.ThrowIfCancellationRequested();
            return;
        }

        WorkerCoordinator<TAction> coordinator = new(workerCount, cancellationToken, action);
        for (int workerId = 1; workerId < workerCount; workerId++)
        {
            WorkerDispatch<TAction> dispatch = new(coordinator, workerId);
            ThreadPool.QueueUserWorkItem(static d => d.Run(), dispatch, preferLocal: false);
        }

        coordinator.ExecuteWorker(0);
        coordinator.WaitAndThrowIfFaulted();
    }

    private sealed class WorkerDispatch<TAction>(WorkerCoordinator<TAction> coordinator, int workerId)
        where TAction : struct, IParallelWorkerAction
    {
        private readonly WorkerCoordinator<TAction> _coordinator = coordinator;
        private readonly int _workerId = workerId;

        public void Run()
            => _coordinator.ExecuteWorker(_workerId);
    }

    private sealed class WorkerCoordinator<TAction>
        where TAction : struct, IParallelWorkerAction
    {
        private readonly TAction _action;
        private readonly CancellationToken _cancellationToken;
        private readonly object _sync = new();
        private int _remaining;
        private List<Exception>? _exceptions;

        public WorkerCoordinator(int workerCount, CancellationToken cancellationToken, TAction action)
        {
            _remaining = workerCount;
            _cancellationToken = cancellationToken;
            _action = action;
        }

        public void ExecuteWorker(int workerId)
        {
            try
            {
                TAction localAction = _action;
                localAction.Execute(workerId);
            }
            catch (Exception ex)
            {
                RecordException(ex);
            }
            finally
            {
                if (Interlocked.Decrement(ref _remaining) == 0)
                {
                    lock (_sync)
                    {
                        Monitor.PulseAll(_sync);
                    }
                }
            }
        }

        private void RecordException(Exception ex)
        {
            lock (_sync)
            {
                _exceptions ??= [];
                _exceptions.Add(ex);
            }
        }

        public void WaitAndThrowIfFaulted()
        {
            lock (_sync)
            {
                while (Volatile.Read(ref _remaining) > 0)
                    Monitor.Wait(_sync);
            }

            if (_exceptions is { Count: > 0 } exceptions)
            {
                if (_cancellationToken.IsCancellationRequested)
                {
                    bool allCanceled = true;
                    for (int i = 0; i < exceptions.Count; i++)
                    {
                        if (exceptions[i] is not OperationCanceledException)
                        {
                            allCanceled = false;
                            break;
                        }
                    }

                    if (allCanceled)
                        throw new OperationCanceledException(_cancellationToken);
                }

                throw new AggregateException(exceptions);
            }

            _cancellationToken.ThrowIfCancellationRequested();
        }
    }
}

internal sealed class ChunkedEnumerableSession<T> : IChunkedOrderedSession
{
    private const int OrderedChunkSize = 64;

    private readonly IEnumerator<T> _enumerator;
    private readonly Lock _lock = new();
    private readonly T[][]? _workerBuffers;
    private readonly int[]? _workerCounts;
    private long _nextChunkId;
    private bool _exhausted;

    public ChunkedEnumerableSession(IEnumerable<T> source, int workerCount = 0)
    {
        ArgumentNullException.ThrowIfNull(source);
        _enumerator = source.GetEnumerator();
        if (workerCount > 0)
        {
            _workerBuffers = new T[workerCount][];
            _workerCounts = new int[workerCount];
            for (int i = 0; i < workerCount; i++)
                _workerBuffers[i] = new T[OrderedChunkSize];
        }
    }

    public int ReadChunk(T[] destination, int maxCount, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();

        if (_exhausted)
            return 0;

        lock (_lock)
        {
            if (_exhausted)
                return 0;

            int read = 0;
            while (read < maxCount)
            {
                ct.ThrowIfCancellationRequested();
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

internal sealed class ChunkedNonGenericSession : IChunkedOrderedSession
{
    private const int OrderedChunkSize = 64;

    private readonly System.Collections.IEnumerator _enumerator;
    private readonly Lock _lock = new();
    private readonly object?[][]? _workerBuffers;
    private readonly int[]? _workerCounts;
    private long _nextChunkId;
    private bool _exhausted;

    public ChunkedNonGenericSession(System.Collections.IEnumerable source, int workerCount = 0)
    {
        ArgumentNullException.ThrowIfNull(source);
        _enumerator = source.GetEnumerator();
        if (workerCount > 0)
        {
            _workerBuffers = new object?[workerCount][];
            _workerCounts = new int[workerCount];
            for (int i = 0; i < workerCount; i++)
                _workerBuffers[i] = new object?[OrderedChunkSize];
        }
    }

    public int ReadChunk(object?[] destination, int maxCount, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();

        if (_exhausted)
            return 0;

        lock (_lock)
        {
            if (_exhausted)
                return 0;

            int read = 0;
            while (read < maxCount)
            {
                ct.ThrowIfCancellationRequested();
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

            object?[] buf = _workerBuffers[workerId];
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

    public bool TryGetAcquiredChunk(int workerId, out object?[] buffer, out int count)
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
            if (_enumerator is IDisposable disposable)
                disposable.Dispose();
        }
    }
}

internal sealed class PartitionerSession<T> : IDisposable
{
    public IList<IEnumerator<T>> Partitions { get; }

    public PartitionerSession(Partitioner<T> partitioner, int workerCount)
    {
        Partitions = partitioner.GetPartitions(workerCount);
    }

    public IEnumerator<T> GetPartition(int workerId)
        => Partitions[workerId];

    public void Dispose()
    {
        for (int i = 0; i < Partitions.Count; i++)
            Partitions[i].Dispose();
    }
}
