using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

public readonly struct TakeSource<T, TSource, TEnumerator> : IVeloSource<T, TakeEnumerator<T, TEnumerator>>
    where TSource : struct, IVeloSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;
    private readonly int _count;

    public SequenceInfo Info => _source.Info.AfterTake(_count);

    internal TakeSource(TSource source, int count)
    {
        _source = source;
        _count = count;
    }

    public TakeEnumerator<T, TEnumerator> GetEnumerator() => new(_source.GetEnumerator(), _count);

    public int Count()
    {
        if (Info.ExactCount is int exact)
            return exact;

        TakeEnumerator<T, TEnumerator> enumerator = GetEnumerator();
        return VeloTerminals.Count<T, TakeEnumerator<T, TEnumerator>>(ref enumerator);
    }
}
