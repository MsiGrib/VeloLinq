using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Sources;

public readonly struct RangeSource : IVeloSource<int, RangeEnumerator>
{
    private readonly int _start;
    private readonly int _count;

    public SequenceInfo Info => new(_count, _count, true, _count == 0, true);

    internal RangeSource(int start, int count)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        if (count > 0 && (long)start + count - 1 > int.MaxValue)
            throw new ArgumentOutOfRangeException(nameof(count));
        _start = start;
        _count = count;
    }

    public RangeEnumerator GetEnumerator() => new(_start, _count);
    public int Count() => _count;
}

public struct RangeEnumerator : IVeloEnumerator<int>
{
    private readonly int _start;
    private readonly int _count;
    private int _index;

    public int Current => _start + _index;

    internal RangeEnumerator(int start, int count)
    {
        _start = start;
        _count = count;
        _index = -1;
    }

    public bool MoveNext()
    {
        int next = _index + 1;
        if (next >= _count)
        {
            _index = _count;
            return false;
        }
        _index = next;
        return true;
    }

    public void Dispose() { }
}

public readonly struct RepeatSource<T> : IVeloSource<T, RepeatEnumerator<T>>
{
    private readonly T _element;
    private readonly int _count;

    public SequenceInfo Info => new(_count, _count, false, _count == 0, false);

    internal RepeatSource(T element, int count)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        _element = element;
        _count = count;
    }

    public RepeatEnumerator<T> GetEnumerator() => new(_element, _count);
    public int Count() => _count;
}

public struct RepeatEnumerator<T> : IVeloEnumerator<T>
{
    private readonly T _element;
    private readonly int _count;
    private int _index;

    public T Current => _element;

    internal RepeatEnumerator(T element, int count)
    {
        _element = element;
        _count = count;
        _index = 0;
    }

    public bool MoveNext()
    {
        if (_index >= _count)
            return false;
        _index++;
        return true;
    }

    public void Dispose() { }
}
