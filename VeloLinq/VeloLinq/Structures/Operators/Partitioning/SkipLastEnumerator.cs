using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

/// <summary>
/// Enumerates elements of an inner sequence while omitting a specified number of trailing elements.
/// </summary>
/// <typeparam name="T">The type of elements in the sequence.</typeparam>
/// <typeparam name="TEnumerator">The underlying enumerator type.</typeparam>
public struct SkipLastEnumerator<T, TEnumerator> : IVeloEnumerator<T>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private TEnumerator _inner;
    private readonly int _count;
    private Queue<T>? _buffer;
    /// <inheritdoc />
    public T Current { get; private set; }
    internal SkipLastEnumerator(TEnumerator inner, int count)
    {
        _inner = inner;
        _count = count;
        _buffer = null;
        Current = default!;
    }
    /// <inheritdoc />
    public bool MoveNext()
    {
        if (_count == 0)
        {
            if (!_inner.MoveNext())
                return false;
            Current = _inner.Current;
            return true;
        }

        while (_inner.MoveNext())
        {
            _buffer ??= new Queue<T>(Math.Min(_count, 64));
            _buffer.Enqueue(_inner.Current);
            if (_buffer.Count > _count)
            {
                Current = _buffer.Dequeue();
                return true;
            }
        }
        return false;
    }
    /// <inheritdoc />
    public void Dispose() => _inner.Dispose();
}
