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

public struct ChunkEnumerator<T, TEnumerator> : IVeloEnumerator<T[]>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private TEnumerator _inner;
    private readonly int _size;

    public T[] Current { get; private set; }

    internal ChunkEnumerator(TEnumerator inner, int size)
    {
        _inner = inner;
        _size = size;
        Current = Array.Empty<T>();
    }

    public bool MoveNext()
    {
        if (!_inner.MoveNext())
            return false;

        T[] chunk = new T[_size];
        chunk[0] = _inner.Current;
        int count = 1;

        while (count < chunk.Length && _inner.MoveNext())
            chunk[count++] = _inner.Current;

        if (count != chunk.Length)
            Array.Resize(ref chunk, count);

        Current = chunk;
        return true;
    }

    public void Dispose() => _inner.Dispose();
}
