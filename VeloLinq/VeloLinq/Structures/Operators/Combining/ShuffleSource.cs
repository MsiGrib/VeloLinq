using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

public readonly struct ShuffleSource<T, TSource, TEnumerator>
    : IVeloSource<T, ShuffleEnumerator<T, TEnumerator>>
    where TSource : struct, IVeloSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;

    public SequenceInfo Info
    {
        get
        {
            SequenceInfo info = _source.Info;
            return new SequenceInfo(info.ExactCount, info.UpperBound ?? info.ExactCount,
                false, info.IsKnownEmpty || info.ExactCount == 0, false);
        }
    }

    internal ShuffleSource(TSource source) => _source = source;

    public ShuffleEnumerator<T, TEnumerator> GetEnumerator()
        => new(_source.GetEnumerator());

    public int Count() => _source.Count();
}
