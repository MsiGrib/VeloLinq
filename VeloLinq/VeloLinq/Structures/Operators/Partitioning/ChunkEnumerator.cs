using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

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
        Current = [];
    }

    public bool MoveNext()
    {
        if (!_inner.MoveNext())
            return false;

        var chunk = new T[_size];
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
