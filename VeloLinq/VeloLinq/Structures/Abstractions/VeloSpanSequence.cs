using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Abstractions;

public readonly ref struct VeloSpanSequence<T, TSource, TEnumerator>
    where TSource : IVeloSource<T, TEnumerator>, allows ref struct
    where TEnumerator : IVeloEnumerator<T>, allows ref struct
{
    private readonly TSource _source;

    internal TSource Source => _source;

    public SequenceInfo Info => _source.Info;

    internal VeloSpanSequence(TSource source)
        => _source = source;

    public TEnumerator GetEnumerator()
        => _source.GetEnumerator();
}
