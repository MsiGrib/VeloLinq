using System.Buffers;
using System.Runtime.CompilerServices;

namespace VeloLinq.Structures.Parallel.Abstractions;

internal struct PooledBuffer<T> : IDisposable
{
    private T[]? _buffer;
    private int _count;

    public readonly int Count => _count;

    public readonly ReadOnlySpan<T> Span => _buffer is null ? default : _buffer.AsSpan(0, _count);

    public PooledBuffer(int initialCapacity)
    {
        _buffer = initialCapacity > 0 ? ArrayPool<T>.Shared.Rent(initialCapacity) : null;
        _count = 0;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Add(T item)
    {
        T[]? buffer = _buffer;
        int count = _count;
        if (buffer is null || count == buffer.Length)
        {
            Grow();
            buffer = _buffer!;
        }

        buffer[count] = item;
        _count = count + 1;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private void Grow()
    {
        T[]? old = _buffer;
        int newCapacity = old is null ? 16 : checked(old.Length * 2);
        T[] next = ArrayPool<T>.Shared.Rent(newCapacity);
        if (old is not null)
        {
            Array.Copy(old, 0, next, 0, _count);
            ArrayPool<T>.Shared.Return(old, clearArray: RuntimeHelpers.IsReferenceOrContainsReferences<T>());
        }

        _buffer = next;
    }

    public readonly void CopyTo(T[] destination, int destinationIndex)
    {
        if (_count > 0 && _buffer is not null)
            Array.Copy(_buffer, 0, destination, destinationIndex, _count);
    }

    public readonly T[] ToArray()
    {
        if (_count == 0)
            return [];

        var result = new T[_count];
        Array.Copy(_buffer!, 0, result, 0, _count);
        return result;
    }

    public void Dispose()
    {
        T[]? buffer = _buffer;
        if (buffer is not null)
        {
            _buffer = null;
            _count = 0;
            ArrayPool<T>.Shared.Return(buffer, clearArray: RuntimeHelpers.IsReferenceOrContainsReferences<T>());
        }
    }
}
