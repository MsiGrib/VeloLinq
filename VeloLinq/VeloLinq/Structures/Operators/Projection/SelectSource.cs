using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

/// <summary>
/// Represents a sequence source that projects each element of an inner source using a selector.
/// </summary>
/// <typeparam name="T">The element type of the source sequence.</typeparam>
/// <typeparam name="TResult">The type of the projected result elements.</typeparam>
/// <typeparam name="TSource">The underlying source type.</typeparam>
/// <typeparam name="TEnumerator">The underlying enumerator type.</typeparam>
/// <typeparam name="TSelector">The selector type applied to each element.</typeparam>
public readonly struct SelectSource<T, TResult, TSource, TEnumerator, TSelector>
    : IVeloSource<TResult, SelectEnumerator<T, TResult, TEnumerator, TSelector>>
    where TSource : struct, IVeloSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
    where TSelector : ISelector<T, TResult>
{
    private readonly TSource _source;
    private readonly TSelector _selector;

    /// <inheritdoc />
    public SequenceInfo Info => _source.Info.AfterSelect();

    internal SelectSource(TSource source, TSelector selector)
    {
        _source = source;
        _selector = selector;
    }

    /// <inheritdoc />
    public SelectEnumerator<T, TResult, TEnumerator, TSelector> GetEnumerator()
        => new(_source.GetEnumerator(), _selector);

    /// <inheritdoc />
    public int Count()
        => _source.Count();
}
