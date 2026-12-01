using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

public readonly ref struct SpanTakeSource<T, TSource, TEnumerator> : IVeloSource<T, SpanTakeEnumerator<T, TEnumerator>>
    where TSource : IVeloSource<T, TEnumerator>, allows ref struct
    where TEnumerator : IVeloEnumerator<T>, allows ref struct
{
    private readonly TSource _source;
    private readonly int _count;

    public SequenceInfo Info => _source.Info.AfterTake(_count);

    internal SpanTakeSource(TSource source, int count)
    {
        _source = source;
        _count = count;
    }

    public SpanTakeEnumerator<T, TEnumerator> GetEnumerator() => new(_source.GetEnumerator(), _count);

    public int Count()
    {
        if (Info.ExactCount is int exact)
            return exact;

        SpanTakeEnumerator<T, TEnumerator> enumerator = GetEnumerator();
        return VeloTerminals.Count<T, SpanTakeEnumerator<T, TEnumerator>>(ref enumerator);
    }
}
