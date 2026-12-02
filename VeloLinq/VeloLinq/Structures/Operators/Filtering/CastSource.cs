using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

/// <summary>
/// Represents a sequence source that casts elements of an inner source to <typeparamref name="TResult"/>.
/// </summary>
/// <typeparam name="TSourceItem">The element type of the source sequence.</typeparam>
/// <typeparam name="TResult">The target element type to cast to.</typeparam>
/// <typeparam name="TSource">The underlying source type.</typeparam>
/// <typeparam name="TEnumerator">The underlying enumerator type.</typeparam>
public readonly struct CastSource<TSourceItem, TResult, TSource, TEnumerator>
    : IVeloSource<TResult, CastEnumerator<TSourceItem, TResult, TEnumerator>>
    where TSource : struct, IVeloSource<TSourceItem, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<TSourceItem>
{
    private readonly TSource _source;
    /// <inheritdoc />
    public SequenceInfo Info => _source.Info.AfterSelect();
    internal CastSource(TSource source) => _source = source;
    /// <inheritdoc />
    public CastEnumerator<TSourceItem, TResult, TEnumerator> GetEnumerator() => new(_source.GetEnumerator());
    /// <inheritdoc />
    public int Count() => _source.Count();
}
