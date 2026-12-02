using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Sources;

/// <summary>
/// Represents a VeloLinq sequence source backed by a <see cref="ReadOnlySpan{T}"/>.
/// </summary>
/// <typeparam name="T">The type of elements in the span.</typeparam>
public readonly ref struct SpanSource<T> : IVeloSource<T, SpanEnumerator<T>>
{
    private readonly ReadOnlySpan<T> _span;

    /// <inheritdoc />
    public SequenceInfo Info => new(
        _span.Length,
        _span.Length,
        true,
        _span.IsEmpty,
        false);

    internal SpanSource(ReadOnlySpan<T> span)
        => _span = span;

    /// <inheritdoc />
    public SpanEnumerator<T> GetEnumerator()
        => new(_span);

    /// <inheritdoc />
    public int Count()
        => _span.Length;
}
