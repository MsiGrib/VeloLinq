using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

public readonly struct DistinctSource<T, TSource, TEnumerator> : IVeloSource<T, DistinctEnumerator<T, TEnumerator>>
    where TSource : struct, IVeloSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;
    private readonly IEqualityComparer<T> _comparer;

    public SequenceInfo Info => _source.Info.AfterDistinct();

    internal DistinctSource(TSource source, IEqualityComparer<T>? comparer)
    {
        _source = source;
        _comparer = comparer ?? EqualityComparer<T>.Default;
    }

    public DistinctEnumerator<T, TEnumerator> GetEnumerator()
        => new(_source.GetEnumerator(), _comparer);

    public int Count()
    {
        if (Info.IsKnownEmpty)
            return 0;
        DistinctEnumerator<T, TEnumerator> enumerator = GetEnumerator();
        return VeloTerminals.Count<T, DistinctEnumerator<T, TEnumerator>>(ref enumerator);
    }
}
