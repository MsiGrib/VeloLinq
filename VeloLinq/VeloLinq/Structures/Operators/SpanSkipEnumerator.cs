using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Operators;

public ref struct SpanSkipEnumerator<T, TEnumerator> : IVeloEnumerator<T>
    where TEnumerator : IVeloEnumerator<T>, allows ref struct
{
    private TEnumerator _inner;
    private int _remaining;
    private bool _skipped;

    public T Current => _inner.Current;

    internal SpanSkipEnumerator(TEnumerator inner, int count)
    {
        _inner = inner;
        _remaining = count;
        _skipped = false;
    }

    public bool MoveNext()
    {
        if (!_skipped)
        {
            while (_remaining > 0 && _inner.MoveNext())
                _remaining--;

            _skipped = true;
        }

        return _inner.MoveNext();
    }

    public void Dispose() => _inner.Dispose();
}
