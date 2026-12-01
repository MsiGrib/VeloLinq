using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Sources;

public readonly ref struct SpanSource<T> : IVeloSource<T, SpanEnumerator<T>>
{
    private readonly ReadOnlySpan<T> _span;

    public SequenceInfo Info => new(
        _span.Length,
        _span.Length,
        true,
        _span.IsEmpty,
        false);

    internal SpanSource(ReadOnlySpan<T> span)
        => _span = span;

    public SpanEnumerator<T> GetEnumerator()
        => new(_span);

    public int Count()
        => _span.Length;
}
