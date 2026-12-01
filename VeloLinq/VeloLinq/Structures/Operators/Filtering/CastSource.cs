using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

public readonly struct CastSource<TSourceItem, TResult, TSource, TEnumerator>
    : IVeloSource<TResult, CastEnumerator<TSourceItem, TResult, TEnumerator>>
    where TSource : struct, IVeloSource<TSourceItem, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<TSourceItem>
{
    private readonly TSource _source;
    public SequenceInfo Info => _source.Info.AfterSelect();
    internal CastSource(TSource source) => _source = source;
    public CastEnumerator<TSourceItem, TResult, TEnumerator> GetEnumerator() => new(_source.GetEnumerator());
    public int Count() => _source.Count();
}
