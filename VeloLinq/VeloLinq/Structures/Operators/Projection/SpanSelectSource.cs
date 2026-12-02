using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

/// <summary>
/// Represents a span-compatible sequence source that projects each element using a selector.
/// </summary>
/// <typeparam name="T">The element type of the source sequence.</typeparam>
/// <typeparam name="TResult">The type of the projected result elements.</typeparam>
/// <typeparam name="TSource">The underlying source type.</typeparam>
/// <typeparam name="TEnumerator">The underlying enumerator type.</typeparam>
/// <typeparam name="TSelector">The selector type applied to each element.</typeparam>
public readonly ref struct SpanSelectSource<T, TResult, TSource, TEnumerator, TSelector>
    : IVeloSource<TResult, SpanSelectEnumerator<T, TResult, TEnumerator, TSelector>>
    where TSource : IVeloSource<T, TEnumerator>, allows ref struct
    where TEnumerator : IVeloEnumerator<T>, allows ref struct
    where TSelector : ISelector<T, TResult>
{
    private readonly TSource _source;
    private readonly TSelector _selector;

    /// <inheritdoc />
    public SequenceInfo Info => _source.Info.AfterSelect();

    internal SpanSelectSource(TSource source, TSelector selector)
    {
        _source = source;
        _selector = selector;
    }

    /// <inheritdoc />
    public SpanSelectEnumerator<T, TResult, TEnumerator, TSelector> GetEnumerator()
        => new(_source.GetEnumerator(), _selector);

    /// <inheritdoc />
    public int Count()
        => _source.Count();
}
