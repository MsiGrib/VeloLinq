using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

public readonly struct OfTypeSource<TSourceItem, TResult, TSource, TEnumerator>
    : IVeloSource<TResult, OfTypeEnumerator<TSourceItem, TResult, TEnumerator>>
    where TSource : struct, IVeloSource<TSourceItem, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<TSourceItem>
{
    private readonly TSource _source;
    public SequenceInfo Info => _source.Info.AfterWhere();
    internal OfTypeSource(TSource source) => _source = source;
    public OfTypeEnumerator<TSourceItem, TResult, TEnumerator> GetEnumerator() => new(_source.GetEnumerator());
    public int Count()
    {
        OfTypeEnumerator<TSourceItem, TResult, TEnumerator> enumerator = GetEnumerator();
        return VeloTerminals.Count<TResult, OfTypeEnumerator<TSourceItem, TResult, TEnumerator>>(ref enumerator);
    }
}
