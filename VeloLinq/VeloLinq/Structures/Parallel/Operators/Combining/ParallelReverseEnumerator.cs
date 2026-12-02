using System.Buffers;
using System.Runtime.CompilerServices;
using VeloLinq.Interfaces;
using VeloLinq.Structures.Parallel.Abstractions;

namespace VeloLinq.Structures.Parallel.Operators;

/// <summary>
/// Enumerates elements of a source in reverse order for parallel execution.
/// </summary>
/// <typeparam name="T">The type of elements yielded by the enumerator.</typeparam>
/// <typeparam name="TEnumerator">The type of the underlying enumerator.</typeparam>
public struct ParallelReverseEnumerator<T, TEnumerator> : IVeloEnumerator<T>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private TEnumerator _inner;
    private readonly int _knownCount;
    private T[]? _buffer;
    private bool _isRented;
    private int _index;
    private readonly int _end;
    private bool _initialized;
    private T _current;

    /// <inheritdoc />
    public readonly T Current
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _current;
    }

    internal ParallelReverseEnumerator(TEnumerator inner, int knownCount)
    {
        _inner = inner;
        _knownCount = knownCount;
        _buffer = null;
        _isRented = false;
        _index = 0;
        _end = 0;
        _initialized = false;
        _current = default!;
    }

    internal ParallelReverseEnumerator(T[] items, int start, int end)
    {
        _inner = default;
        _knownCount = 0;
        _buffer = items;
        _isRented = false;
        _index = start;
        _end = end;
        _initialized = true;
        _current = default!;
    }

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool MoveNext()
    {
        if (!_initialized)
            Initialize();

        if (_end > 0) // Pre-reversed slice mode
        {
            if (_index < _end)
            {
                _current = _buffer![_index++];
                return true;
            }

            return false;
        }

        if (_index >= 0 && _buffer is not null)
        {
            _current = _buffer[_index--];
            return true;
        }

        return false;
    }

    private void Initialize()
    {
        _initialized = true;
        if (_knownCount == 0)
        {
            _inner.Dispose();
            _index = -1;
            return;
        }

        if (_knownCount > 0)
        {
            T[] rented = ArrayPool<T>.Shared.Rent(_knownCount);
            int count = 0;
            try
            {
                while (_inner.MoveNext())
                    rented[count++] = _inner.Current;
            }
            finally
            {
                _inner.Dispose();
            }

            _buffer = rented;
            _isRented = true;
            _index = count - 1;
            return;
        }

        PooledBuffer<T> pooled = new(16);
        try
        {
            try
            {
                while (_inner.MoveNext())
                    pooled.Add(_inner.Current);
            }
            finally
            {
                _inner.Dispose();
            }

            if (pooled.Count == 0)
            {
                _index = -1;
                return;
            }

            T[] rented = ArrayPool<T>.Shared.Rent(pooled.Count);
            pooled.CopyTo(rented, 0);
            _buffer = rented;
            _isRented = true;
            _index = pooled.Count - 1;
        }
        finally
        {
            pooled.Dispose();
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        if (!_initialized)
            _inner.Dispose();

        if (_isRented && _buffer is not null)
        {
            T[] buf = _buffer;
            _buffer = null;
            _isRented = false;
            ArrayPool<T>.Shared.Return(buf, clearArray: RuntimeHelpers.IsReferenceOrContainsReferences<T>());
        }
    }
}
