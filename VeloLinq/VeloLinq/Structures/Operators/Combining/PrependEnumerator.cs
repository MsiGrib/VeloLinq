using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

public struct PrependEnumerator<T, TEnumerator> : IVeloEnumerator<T>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private TEnumerator _inner;
    private readonly T _value;
    private bool _prepended;

    public T Current { get; private set; }

    internal PrependEnumerator(TEnumerator inner, T value)
    {
        _inner = inner;
        _value = value;
        _prepended = false;
        Current = default!;
    }

    public bool MoveNext()
    {
        if (!_prepended)
        {
            _prepended = true;
            Current = _value;
            return true;
        }

        if (!_inner.MoveNext())
            return false;

        Current = _inner.Current;
        return true;
    }

    public void Dispose() => _inner.Dispose();
}
