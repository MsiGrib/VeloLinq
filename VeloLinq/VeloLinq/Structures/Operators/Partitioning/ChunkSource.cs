using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

public readonly struct ChunkSource<T, TSource, TEnumerator> : IVeloSource<T[], ChunkEnumerator<T, TEnumerator>>
    where TSource : struct, IVeloSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;
    private readonly int _size;

    public SequenceInfo Info => _source.Info.AfterChunk(_size);

    internal ChunkSource(TSource source, int size)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(size);
        _source = source;
        _size = size;
    }

    public ChunkEnumerator<T, TEnumerator> GetEnumerator() => new(_source.GetEnumerator(), _size);

    public int Count()
    {
        int count = _source.Count();
        return count / _size + (count % _size == 0 ? 0 : 1);
    }
}
