using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

/// <summary>
/// Enumerates up to a specified number of trailing elements from an inner sequence.
/// </summary>
/// <typeparam name="T">The type of elements in the sequence.</typeparam>
/// <typeparam name="TEnumerator">The underlying enumerator type.</typeparam>
public struct TakeLastEnumerator<T, TEnumerator> : IVeloEnumerator<T>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private TEnumerator _inner;
    private readonly int _count;
    private Queue<T>? _buffer;
    private bool _innerDisposed;
    /// <inheritdoc />
    public T Current { get; private set; }
    internal TakeLastEnumerator(TEnumerator inner, int count)
    {
        _inner = inner;
        _count = count;
        _buffer = null;
        _innerDisposed = false;
        Current = default!;
    }
    /// <inheritdoc />
    public bool MoveNext()
    {
        if (_buffer is null)
        {
            Queue<T> buffer = new(Math.Min(_count, 64));
            try
            {
                if (_count > 0)
                {
                    while (_inner.MoveNext())
                    {
                        buffer.Enqueue(_inner.Current);
                        if (buffer.Count > _count)
                            buffer.Dequeue();
                    }
                }
            }
            finally
            {
                _inner.Dispose();
                _innerDisposed = true;
            }
            _buffer = buffer;
        }

        if (_buffer.Count == 0)
            return false;
        Current = _buffer.Dequeue();
        return true;
    }
    /// <inheritdoc />
    public void Dispose()
    {
        if (!_innerDisposed)
        {
            _inner.Dispose();
            _innerDisposed = true;
        }
        _buffer?.Clear();
    }
}
