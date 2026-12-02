using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

/// <summary>
/// Enumerates fixed-size array chunks produced from an inner sequence.
/// </summary>
/// <typeparam name="T">The type of elements in the sequence.</typeparam>
/// <typeparam name="TEnumerator">The underlying enumerator type.</typeparam>
public struct ChunkEnumerator<T, TEnumerator> : IVeloEnumerator<T[]>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private TEnumerator _inner;
    private readonly int _size;

    /// <inheritdoc />
    public T[] Current { get; private set; }

    internal ChunkEnumerator(TEnumerator inner, int size)
    {
        _inner = inner;
        _size = size;
        Current = [];
    }

    /// <inheritdoc />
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

    /// <inheritdoc />
    public void Dispose() => _inner.Dispose();
}
