using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

/// <summary>
/// Represents a span-compatible sequence source that yields up to a specified number of leading elements.
/// </summary>
/// <typeparam name="T">The type of elements in the sequence.</typeparam>
/// <typeparam name="TSource">The underlying source type.</typeparam>
/// <typeparam name="TEnumerator">The underlying enumerator type.</typeparam>
public readonly ref struct SpanTakeSource<T, TSource, TEnumerator> : IVeloSource<T, SpanTakeEnumerator<T, TEnumerator>>
    where TSource : IVeloSource<T, TEnumerator>, allows ref struct
    where TEnumerator : IVeloEnumerator<T>, allows ref struct
{
    private readonly TSource _source;
    private readonly int _count;

    /// <inheritdoc />
    public SequenceInfo Info => _source.Info.AfterTake(_count);

    internal SpanTakeSource(TSource source, int count)
    {
        _source = source;
        _count = count;
    }

    /// <inheritdoc />
    public SpanTakeEnumerator<T, TEnumerator> GetEnumerator() => new(_source.GetEnumerator(), _count);

    /// <inheritdoc />
    public int Count()
    {
        if (Info.ExactCount is int exact)
            return exact;

        SpanTakeEnumerator<T, TEnumerator> enumerator = GetEnumerator();
        return VeloTerminals.Count<T, SpanTakeEnumerator<T, TEnumerator>>(ref enumerator);
    }
}
