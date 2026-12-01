using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

public readonly struct ReverseSource<T, TSource, TEnumerator> : IVeloSource<T, ReverseEnumerator<T, TSource, TEnumerator>>
    where TSource : struct, IVeloSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;

    public SequenceInfo Info => _source.Info.AfterReverse();

    internal ReverseSource(TSource source) => _source = source;

    public ReverseEnumerator<T, TSource, TEnumerator> GetEnumerator() => new(_source);

    public int Count() => _source.Count();
}
