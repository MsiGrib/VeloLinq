using System.Numerics;
using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Sources;

public struct InfiniteSequenceEnumerator<T> : IVeloEnumerator<T>
    where T : IAdditionOperators<T, T, T>
{
    private readonly T _step;
    private T _current;
    private bool _started;

    public T Current { get; private set; }

    internal InfiniteSequenceEnumerator(T start, T step)
    {
        _current = start;
        _step = step;
        _started = false;
        Current = default!;
    }

    public bool MoveNext()
    {
        if (_started)
            _current += _step;
        else
            _started = true;
        Current = _current;
        return true;
    }

    public readonly void Dispose() { }
}
