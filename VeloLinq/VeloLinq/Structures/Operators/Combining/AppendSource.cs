using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

public readonly struct AppendSource<T, TSource, TEnumerator> : IVeloSource<T, AppendEnumerator<T, TEnumerator>>
    where TSource : struct, IVeloSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;
    private readonly T _value;

    public SequenceInfo Info => _source.Info.AfterAppend();

    internal AppendSource(TSource source, T value)
    {
        _source = source;
        _value = value;
    }

    public AppendEnumerator<T, TEnumerator> GetEnumerator() => new(_source.GetEnumerator(), _value);

    public int Count()
    {
        if (Info.ExactCount is int exact)
            return exact;
        AppendEnumerator<T, TEnumerator> enumerator = GetEnumerator();
        return VeloTerminals.Count<T, AppendEnumerator<T, TEnumerator>>(ref enumerator);
    }
}
