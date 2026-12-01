using System.Numerics;
using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Sources;

public struct SequenceEnumerator<T> : IVeloEnumerator<T>
    where T : INumber<T>
{
    private T _current;
    private readonly T _endInclusive;
    private readonly T _step;
    private readonly bool _ascending;
    private bool _started;
    private bool _finished;

    public T Current { get; private set; }

    internal SequenceEnumerator(T start, T endInclusive, T step, bool ascending)
    {
        _current = start;
        _endInclusive = endInclusive;
        _step = step;
        _ascending = ascending;
        _started = false;
        _finished = false;
        Current = default!;
    }

    public bool MoveNext()
    {
        if (_finished)
            return false;

        if (!_started)
        {
            _started = true;
            Current = _current;
            _finished = _current == _endInclusive || _step == T.Zero;
            return true;
        }

        T next;
        try
        {
            next = checked(_current + _step);
        }
        catch (OverflowException)
        {
            _finished = true;
            return false;
        }

        if ((_ascending && next > _endInclusive) || (!_ascending && next < _endInclusive))
        {
            _finished = true;
            return false;
        }

        _current = next;
        Current = next;
        if (_current == _endInclusive)
            _finished = true;
        return true;
    }

    public readonly void Dispose() { }
}
