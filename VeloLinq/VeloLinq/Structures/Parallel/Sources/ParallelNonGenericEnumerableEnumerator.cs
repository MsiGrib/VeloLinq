using System.Buffers;
using System.Collections;
using System.Runtime.CompilerServices;
using VeloLinq.Interfaces;
using VeloLinq.Structures.Parallel.Abstractions;

namespace VeloLinq.Structures.Parallel.Sources;

/// <summary>
/// Enumerates elements from a non-generic <see cref="IEnumerable"/> or chunked session for parallel execution.
/// </summary>
public struct ParallelNonGenericEnumerableEnumerator : IVeloEnumerator<object?>
{
    private const int ChunkSize = 64;

    private readonly IEnumerator? _enumerator;
    private readonly ChunkedNonGenericSession? _session;
    private readonly bool _singleChunkMode;
    private object?[]? _chunk;
    private int _chunkIndex;
    private int _chunkCount;
    private object? _current;

    /// <inheritdoc />
    public readonly object? Current
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _current;
    }

    internal ParallelNonGenericEnumerableEnumerator(IEnumerator enumerator)
    {
        _enumerator = enumerator;
        _session = null;
        _singleChunkMode = false;
        _chunk = null;
        _chunkIndex = 0;
        _chunkCount = 0;
        _current = null;
    }

    internal ParallelNonGenericEnumerableEnumerator(ChunkedNonGenericSession session, int workerId)
    {
        _enumerator = null;
        _current = null;

        if (session.TryGetAcquiredChunk(workerId, out object?[] buf, out int count))
        {
            _session = null;
            _singleChunkMode = true;
            _chunk = buf;
            _chunkIndex = 0;
            _chunkCount = count;
        }
        else
        {
            _session = session;
            _singleChunkMode = false;
            _chunk = null;
            _chunkIndex = 0;
            _chunkCount = 0;
        }
    }

    /// <inheritdoc />
    public bool MoveNext()
    {
        if (_enumerator is not null)
        {
            if (_enumerator.MoveNext())
            {
                _current = _enumerator.Current;
                return true;
            }

            return false;
        }

        if (_chunkIndex < _chunkCount)
        {
            _current = _chunk![_chunkIndex++];
            return true;
        }

        if (_session is null)
            return false;

        _chunk ??= ArrayPool<object?>.Shared.Rent(ChunkSize);
        int read = _session.ReadChunk(_chunk, ChunkSize, CancellationToken.None);
        if (read == 0)
        {
            _chunkIndex = 0;
            _chunkCount = 0;
            return false;
        }

        _chunkCount = read;
        _chunkIndex = 1;
        _current = _chunk[0];
        return true;
    }

    /// <inheritdoc />
    public void Dispose()
    {
        if (_enumerator is IDisposable disposable)
            disposable.Dispose();

        object?[]? chunk = _chunk;
        if (chunk is not null && !_singleChunkMode)
        {
            _chunk = null;
            ArrayPool<object?>.Shared.Return(chunk, clearArray: true);
        }
    }
}
