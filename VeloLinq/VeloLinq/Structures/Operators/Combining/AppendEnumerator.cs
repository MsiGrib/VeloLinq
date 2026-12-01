using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

public struct AppendEnumerator<T, TEnumerator> : IVeloEnumerator<T>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private TEnumerator _inner;
    private readonly T _value;
    private bool _appended;

    public T Current { get; private set; }

    internal AppendEnumerator(TEnumerator inner, T value)
    {
        _inner = inner;
        _value = value;
        _appended = false;
        Current = default!;
    }

    public bool MoveNext()
    {
        if (_inner.MoveNext())
        {
            Current = _inner.Current;
            return true;
        }

        if (_appended)
            return false;

        _appended = true;
        Current = _value;
        return true;
    }

    public void Dispose() => _inner.Dispose();
}
