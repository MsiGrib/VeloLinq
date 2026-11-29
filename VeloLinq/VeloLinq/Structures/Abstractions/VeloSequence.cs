using VeloLinq.Interfaces;
using VeloLinq.Structures.Operators;

namespace VeloLinq.Structures.Abstractions;

public readonly partial struct VeloSequence<T, TSource, TEnumerator>
    where TSource : struct, IVeloSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;

    internal TSource Source => _source;

    public SequenceInfo Info => _source.Info;

    internal VeloSequence(TSource source)
        => _source = source;

    public TEnumerator GetEnumerator()
        => _source.GetEnumerator();
}