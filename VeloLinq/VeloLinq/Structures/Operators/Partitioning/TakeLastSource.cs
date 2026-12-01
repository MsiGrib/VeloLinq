using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

public readonly struct TakeLastSource<T, TSource, TEnumerator> : IVeloSource<T, TakeLastEnumerator<T, TEnumerator>>
    where TSource : struct, IVeloSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;
    private readonly int _count;
    public SequenceInfo Info => _source.Info.AfterTake(_count);
    internal TakeLastSource(TSource source, int count) { _source = source; _count = Math.Max(0, count); }
    public TakeLastEnumerator<T, TEnumerator> GetEnumerator() => new(_source.GetEnumerator(), _count);
    public int Count() => _count == 0 ? 0 : Math.Min(_source.Count(), _count);
}
