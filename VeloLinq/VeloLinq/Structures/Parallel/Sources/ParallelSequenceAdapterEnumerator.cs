using System.Buffers;
using System.Runtime.CompilerServices;
using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Parallel.Sources;

/// <summary>
/// Enumerates elements from a sequential <see cref="IVeloEnumerator{T}"/> or a chunked parallel session.
/// </summary>
/// <typeparam name="T">The type of elements yielded by the enumerator.</typeparam>
/// <typeparam name="TSource">The type of the underlying sequential source.</typeparam>
/// <typeparam name="TEnumerator">The enumerator type of the underlying sequential source.</typeparam>
public struct ParallelSequenceAdapterEnumerator<T, TSource, TEnumerator> : IVeloEnumerator<T>
    where TSource : struct, IVeloSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private const int ChunkSize = 64;

    private TEnumerator _enumerator;
    private readonly bool _hasInner;
    private readonly bool _singleChunkMode;
    private readonly ChunkedVeloSession<T, TSource, TEnumerator>? _session;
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

    internal ParallelSequenceAdapterEnumerator(TEnumerator enumerator)
    {
        _enumerator = enumerator;
        _hasInner = true;
        _singleChunkMode = false;
        _session = null;
        _chunk = null;
        _chunkIndex = 0;
        _chunkCount = 0;
        _current = default!;
    }

    internal ParallelSequenceAdapterEnumerator(ChunkedVeloSession<T, TSource, TEnumerator> session, int workerId)
    {
        _enumerator = default;
        _hasInner = false;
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
        if (_hasInner)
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

        _chunk ??= ArrayPool<T>.Shared.Rent(ChunkSize);
        int read = _session.ReadChunk(_chunk, ChunkSize);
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
        if (_hasInner)
            _enumerator.Dispose();

        T[]? chunk = _chunk;
        if (chunk is not null && !_singleChunkMode)
        {
            _chunk = null;
            ArrayPool<T>.Shared.Return(chunk, clearArray: RuntimeHelpers.IsReferenceOrContainsReferences<T>());
        }
    }
}
