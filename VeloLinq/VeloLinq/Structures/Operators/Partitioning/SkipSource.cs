using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

/// <summary>
/// Represents a sequence source that bypasses a specified number of leading elements from an inner source.
/// </summary>
/// <typeparam name="T">The type of elements in the sequence.</typeparam>
/// <typeparam name="TSource">The underlying source type.</typeparam>
/// <typeparam name="TEnumerator">The underlying enumerator type.</typeparam>
public readonly struct SkipSource<T, TSource, TEnumerator> : IVeloSource<T, SkipEnumerator<T, TEnumerator>>
    where TSource : struct, IVeloSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;
    private readonly int _count;

    /// <inheritdoc />
    public SequenceInfo Info => _source.Info.AfterSkip(_count);

    internal SkipSource(TSource source, int count)
    {
        _source = source;
        _count = count;
    }

    /// <inheritdoc />
    public SkipEnumerator<T, TEnumerator> GetEnumerator() => new(_source.GetEnumerator(), _count);

    /// <inheritdoc />
    public int Count()
    {
        if (Info.ExactCount is int exact)
            return exact;

        SkipEnumerator<T, TEnumerator> enumerator = GetEnumerator();
        return VeloTerminals.Count<T, SkipEnumerator<T, TEnumerator>>(ref enumerator);
    }
}
