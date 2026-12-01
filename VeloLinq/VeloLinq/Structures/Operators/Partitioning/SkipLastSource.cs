using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

public readonly struct SkipLastSource<T, TSource, TEnumerator> : IVeloSource<T, SkipLastEnumerator<T, TEnumerator>>
    where TSource : struct, IVeloSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;
    private readonly int _count;
    public SequenceInfo Info => _source.Info.AfterSkip(_count);
    internal SkipLastSource(TSource source, int count) { _source = source; _count = Math.Max(0, count); }
    public SkipLastEnumerator<T, TEnumerator> GetEnumerator() => new(_source.GetEnumerator(), _count);
    public int Count() => Math.Max(0, _source.Count() - _count);
}
