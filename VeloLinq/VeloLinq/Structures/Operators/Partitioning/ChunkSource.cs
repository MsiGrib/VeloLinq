using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

/// <summary>
/// Represents a sequence source that splits an inner source into fixed-size array chunks.
/// </summary>
/// <typeparam name="T">The type of elements in the sequence.</typeparam>
/// <typeparam name="TSource">The underlying source type.</typeparam>
/// <typeparam name="TEnumerator">The underlying enumerator type.</typeparam>
public readonly struct ChunkSource<T, TSource, TEnumerator> : IVeloSource<T[], ChunkEnumerator<T, TEnumerator>>
    where TSource : struct, IVeloSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;
    private readonly int _size;

    /// <inheritdoc />
    public SequenceInfo Info => _source.Info.AfterChunk(_size);

    internal ChunkSource(TSource source, int size)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(size);
        _source = source;
        _size = size;
    }

    /// <inheritdoc />
    public ChunkEnumerator<T, TEnumerator> GetEnumerator() => new(_source.GetEnumerator(), _size);

    /// <inheritdoc />
    public int Count()
    {
        int count = _source.Count();
        return count / _size + (count % _size == 0 ? 0 : 1);
    }
}
