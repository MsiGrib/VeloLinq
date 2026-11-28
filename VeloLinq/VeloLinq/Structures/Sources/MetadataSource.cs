using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Sources;

public readonly struct MetadataSource<T, TSource, TEnumerator> : IVeloSource<T, TEnumerator>
    where TSource : struct, IVeloSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;

    public SequenceInfo Info => _source.Info.WithSortedAscending();

    internal MetadataSource(TSource source)
        => _source = source;

    public TEnumerator GetEnumerator()
        => _source.GetEnumerator();
    
    public int Count()
        => _source.Count();
}