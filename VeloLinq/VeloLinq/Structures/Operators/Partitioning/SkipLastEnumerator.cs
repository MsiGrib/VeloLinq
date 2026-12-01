using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

public struct SkipLastEnumerator<T, TEnumerator> : IVeloEnumerator<T>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private TEnumerator _inner;
    private readonly int _count;
    private Queue<T>? _buffer;
    public T Current { get; private set; }
    internal SkipLastEnumerator(TEnumerator inner, int count)
    {
        _inner = inner;
        _count = count;
        _buffer = null;
        Current = default!;
    }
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
    public void Dispose() => _inner.Dispose();
}
