using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

/// <summary>
/// Represents a sequence source that yields the elements of an inner source in reverse order.
/// </summary>
/// <typeparam name="T">The type of elements in the sequence.</typeparam>
/// <typeparam name="TSource">The underlying source type.</typeparam>
/// <typeparam name="TEnumerator">The underlying enumerator type.</typeparam>
public readonly struct ReverseSource<T, TSource, TEnumerator> : IVeloSource<T, ReverseEnumerator<T, TSource, TEnumerator>>
    where TSource : struct, IVeloSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;

    /// <inheritdoc />
    public SequenceInfo Info => _source.Info.AfterReverse();

    internal ReverseSource(TSource source) => _source = source;

    /// <inheritdoc />
    public ReverseEnumerator<T, TSource, TEnumerator> GetEnumerator() => new(_source);

    /// <inheritdoc />
    public int Count() => _source.Count();
}
