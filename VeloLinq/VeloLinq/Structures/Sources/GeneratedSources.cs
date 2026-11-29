using System.Numerics;
using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Sources;

public readonly struct InfiniteSequenceSource<T> : IVeloSource<T, InfiniteSequenceEnumerator<T>>
    where T : IAdditionOperators<T, T, T>
{
    private readonly T _start;
    private readonly T _step;

    public SequenceInfo Info => new(null, null, false, false, false);

    internal InfiniteSequenceSource(T start, T step)
    {
        _start = start;
        _step = step;
    }

    public InfiniteSequenceEnumerator<T> GetEnumerator() => new(_start, _step);

    public int Count()
    {
        // An infinite source has no finite count. Match Enumerable.Count's non-termination
        // semantics rather than returning a misleading sentinel value.
        int count = 0;
        InfiniteSequenceEnumerator<T> enumerator = GetEnumerator();
        try
        {
            while (enumerator.MoveNext())
                count = checked(count + 1);
        }
        finally
        {
            enumerator.Dispose();
        }
        return count;
    }
}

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
            _current = _current + _step;
        else
            _started = true;
        Current = _current;
        return true;
    }

    public void Dispose() { }
}

public readonly struct SequenceSource<T> : IVeloSource<T, SequenceEnumerator<T>>
    where T : INumber<T>
{
    private readonly T _start;
    private readonly T _endInclusive;
    private readonly T _step;
    private readonly bool _ascending;

    public SequenceInfo Info => new(null, null, false, false, false);

    internal SequenceSource(T start, T endInclusive, T step, bool ascending)
    {
        _start = start;
        _endInclusive = endInclusive;
        _step = step;
        _ascending = ascending;
    }

    public SequenceEnumerator<T> GetEnumerator() => new(_start, _endInclusive, _step, _ascending);

    public int Count()
    {
        SequenceEnumerator<T> enumerator = GetEnumerator();
        return VeloTerminals.Count<T, SequenceEnumerator<T>>(ref enumerator);
    }
}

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

    public void Dispose() { }
}
