using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Operators;

public ref struct SpanTakeEnumerator<T, TEnumerator> : IVeloEnumerator<T>
    where TEnumerator : IVeloEnumerator<T>, allows ref struct
{
    private TEnumerator _inner;
    private int _remaining;
    private bool _finished;

    public T Current => _inner.Current;

    internal SpanTakeEnumerator(TEnumerator inner, int count)
    {
        _inner = inner;
        _remaining = count;
        _finished = count == 0;
    }

    public bool MoveNext()
    {
        if (_finished || _remaining == 0)
            return false;

        if (!_inner.MoveNext())
        {
            _finished = true;
            return false;
        }

        _remaining--;
        return true;
    }

    public void Dispose() => _inner.Dispose();
}
