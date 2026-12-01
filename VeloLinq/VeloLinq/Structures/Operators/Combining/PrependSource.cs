using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

public readonly struct PrependSource<T, TSource, TEnumerator> : IVeloSource<T, PrependEnumerator<T, TEnumerator>>
    where TSource : struct, IVeloSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;
    private readonly T _value;

    public SequenceInfo Info => _source.Info.AfterAppend();

    internal PrependSource(TSource source, T value)
    {
        _source = source;
        _value = value;
    }

    public PrependEnumerator<T, TEnumerator> GetEnumerator() => new(_source.GetEnumerator(), _value);

    public int Count()
    {
        if (Info.ExactCount is int exact)
            return exact;
        PrependEnumerator<T, TEnumerator> enumerator = GetEnumerator();
        return VeloTerminals.Count<T, PrependEnumerator<T, TEnumerator>>(ref enumerator);
    }
}
