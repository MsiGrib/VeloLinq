using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

public readonly struct SkipLastSource<T, TSource, TEnumerator> : IVeloSource<T, SkipLastEnumerator<T, TEnumerator>>
    where TSource : struct, IVeloSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;
    private readonly int _count;
    public SequenceInfo Info => _source.Info.AfterSkip(_count);
    internal SkipLastSource(TSource source, int count) { _source = source; _count = Math.Max(0, count); }
    public SkipLastEnumerator<T, TEnumerator> GetEnumerator() => new(_source.GetEnumerator(), _count);
    public int Count() => Math.Max(0, _source.Count() - _count);
}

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

public readonly struct TakeLastSource<T, TSource, TEnumerator> : IVeloSource<T, TakeLastEnumerator<T, TEnumerator>>
    where TSource : struct, IVeloSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;
    private readonly int _count;
    public SequenceInfo Info => _source.Info.AfterTake(_count);
    internal TakeLastSource(TSource source, int count) { _source = source; _count = Math.Max(0, count); }
    public TakeLastEnumerator<T, TEnumerator> GetEnumerator() => new(_source.GetEnumerator(), _count);
    public int Count() => _count == 0 ? 0 : Math.Min(_source.Count(), _count);
}

public struct TakeLastEnumerator<T, TEnumerator> : IVeloEnumerator<T>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private TEnumerator _inner;
    private readonly int _count;
    private Queue<T>? _buffer;
    private bool _innerDisposed;
    public T Current { get; private set; }
    internal TakeLastEnumerator(TEnumerator inner, int count)
    {
        _inner = inner;
        _count = count;
        _buffer = null;
        _innerDisposed = false;
        Current = default!;
    }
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
