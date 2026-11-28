using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

public readonly ref struct SpanSkipSource<T, TSource, TEnumerator> : IVeloSource<T, SpanSkipEnumerator<T, TEnumerator>>
    where TSource : IVeloSource<T, TEnumerator>, allows ref struct
    where TEnumerator : IVeloEnumerator<T>, allows ref struct
{
    private readonly TSource _source;
    private readonly int _count;

    public SequenceInfo Info => _source.Info.AfterSkip(_count);

    internal SpanSkipSource(TSource source, int count)
    {
        _source = source;
        _count = count;
    }

    public SpanSkipEnumerator<T, TEnumerator> GetEnumerator() => new(_source.GetEnumerator(), _count);

    public int Count()
    {
        if (Info.ExactCount is int exact)
            return exact;

        SpanSkipEnumerator<T, TEnumerator> enumerator = GetEnumerator();
        return VeloTerminals.Count<T, SpanSkipEnumerator<T, TEnumerator>>(ref enumerator);
    }
}
