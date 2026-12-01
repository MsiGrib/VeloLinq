using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

public readonly struct OrderedSource<T, TSource, TEnumerator, TComparer>
    : IVeloSource<T, OrderedEnumerator<T, TSource, TEnumerator, TComparer>>
    where TSource : struct, IVeloSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
    where TComparer : struct, IOrderedComparer<T>
{
    private readonly TSource _source;
    private readonly TComparer _comparer;

    internal TSource InnerSource => _source;
    internal TComparer Comparer => _comparer;

    public SequenceInfo Info
    {
        get
        {
            SequenceInfo info = _source.Info;
            return new SequenceInfo(info.ExactCount, info.UpperBound, false, info.IsKnownEmpty || info.ExactCount == 0, false);
        }
    }

    internal OrderedSource(TSource source, TComparer comparer)
    {
        _source = source;
        _comparer = comparer;
    }

    public OrderedEnumerator<T, TSource, TEnumerator, TComparer> GetEnumerator()
        => new(_source, _comparer);

    public int Count() => _source.Count();
}
