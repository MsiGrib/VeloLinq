using System.Buffers;
using System.Runtime.CompilerServices;
using VeloLinq.Interfaces;
using VeloLinq.Structures.Parallel.Abstractions;

namespace VeloLinq.Structures.Parallel.Sources;

/// <summary>
/// Enumerates elements from an <see cref="IEnumerable{T}"/>, array, list, or chunked session for parallel execution.
/// </summary>
/// <typeparam name="T">The type of elements yielded by the enumerator.</typeparam>
public struct ParallelEnumerableEnumerator<T> : IVeloEnumerator<T>
{
    private const int ChunkSize = 64;

    private readonly T[]? _array;
    private readonly List<T>? _list;
    private readonly IEnumerator<T>? _enumerator;
    private readonly ChunkedEnumerableSession<T>? _session;
    private readonly bool _singleChunkMode;

    private int _index;
    private readonly int _end;

    private T[]? _chunk;
    private int _chunkIndex;
    private int _chunkCount;
    private T _current;

    /// <inheritdoc />
    public readonly T Current
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _current;
    }

    internal ParallelEnumerableEnumerator(T[] array, int start, int end)
    {
        _array = array;
        _list = null;
        _enumerator = null;
        _session = null;
        _singleChunkMode = false;
        _index = start - 1;
        _end = end;
        _chunk = null;
        _chunkIndex = 0;
        _chunkCount = 0;
        _current = default!;
    }

    internal ParallelEnumerableEnumerator(List<T> list, int start, int end)
    {
        _array = null;
        _list = list;
        _enumerator = null;
        _session = null;
        _singleChunkMode = false;
        _index = start - 1;
        _end = end;
        _chunk = null;
        _chunkIndex = 0;
        _chunkCount = 0;
        _current = default!;
    }

    internal ParallelEnumerableEnumerator(IEnumerator<T> enumerator)
    {
        _array = null;
        _list = null;
        _enumerator = enumerator;
        _session = null;
        _singleChunkMode = false;
        _index = 0;
        _end = 0;
        _chunk = null;
        _chunkIndex = 0;
        _chunkCount = 0;
        _current = default!;
    }

    internal ParallelEnumerableEnumerator(ChunkedEnumerableSession<T> session, int workerId)
    {
        _array = null;
        _list = null;
        _enumerator = null;
        _index = 0;
        _end = 0;
        _current = default!;

        if (session.TryGetAcquiredChunk(workerId, out T[] buf, out int count))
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
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool MoveNext()
    {
        if (_array is not null)
        {
            int next = _index + 1;
            if ((uint)next < (uint)_end && (uint)next < (uint)_array.Length)
            {
                _index = next;
                _current = _array[next];
                return true;
            }

            _index = _end;
            return false;
        }

        if (_list is not null)
        {
            int next = _index + 1;
            if (next < _end)
            {
                _index = next;
                _current = _list[next];
                return true;
            }

            _index = _end;
            return false;
        }

        if (_enumerator is not null)
        {
            if (_enumerator.MoveNext())
            {
                _current = _enumerator.Current;
                return true;
            }

            return false;
        }

        return MoveNextChunked();
    }

    private bool MoveNextChunked()
    {
        if (_chunkIndex < _chunkCount)
        {
            _current = _chunk![_chunkIndex++];
            return true;
        }

        if (_session is null)
            return false;

        _chunk ??= ArrayPool<T>.Shared.Rent(ChunkSize);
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
        _enumerator?.Dispose();
        T[]? chunk = _chunk;
        if (chunk is not null && !_singleChunkMode)
        {
            _chunk = null;
            ArrayPool<T>.Shared.Return(chunk, clearArray: RuntimeHelpers.IsReferenceOrContainsReferences<T>());
        }
    }
}
