using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Sources;

public readonly struct RangeSource : IVeloSource<int, RangeEnumerator>
{
    private readonly int _start;
    private readonly int _count;

    internal int Start => _start;
    internal int ItemCount => _count;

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
