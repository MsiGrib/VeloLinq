using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

public readonly struct SkipSource<T, TSource, TEnumerator> : IVeloSource<T, SkipEnumerator<T, TEnumerator>>
    where TSource : struct, IVeloSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;
    private readonly int _count;

    public SequenceInfo Info => _source.Info.AfterSkip(_count);

    internal SkipSource(TSource source, int count)
    {
        _source = source;
        _count = count;
    }

    public SkipEnumerator<T, TEnumerator> GetEnumerator() => new(_source.GetEnumerator(), _count);

    public int Count()
    {
        if (Info.ExactCount is int exact)
            return exact;

        SkipEnumerator<T, TEnumerator> enumerator = GetEnumerator();
        return VeloTerminals.Count<T, SkipEnumerator<T, TEnumerator>>(ref enumerator);
    }
}
