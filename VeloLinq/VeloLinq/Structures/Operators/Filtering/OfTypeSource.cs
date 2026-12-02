using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

/// <summary>
/// Represents a sequence source that filters elements of an inner source by type <typeparamref name="TResult"/>.
/// </summary>
/// <typeparam name="TSourceItem">The element type of the source sequence.</typeparam>
/// <typeparam name="TResult">The target element type to filter by.</typeparam>
/// <typeparam name="TSource">The underlying source type.</typeparam>
/// <typeparam name="TEnumerator">The underlying enumerator type.</typeparam>
public readonly struct OfTypeSource<TSourceItem, TResult, TSource, TEnumerator>
    : IVeloSource<TResult, OfTypeEnumerator<TSourceItem, TResult, TEnumerator>>
    where TSource : struct, IVeloSource<TSourceItem, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<TSourceItem>
{
    private readonly TSource _source;
    /// <inheritdoc />
    public SequenceInfo Info => _source.Info.AfterWhere();
    internal OfTypeSource(TSource source) => _source = source;
    /// <inheritdoc />
    public OfTypeEnumerator<TSourceItem, TResult, TEnumerator> GetEnumerator() => new(_source.GetEnumerator());
    /// <inheritdoc />
    public int Count()
    {
        OfTypeEnumerator<TSourceItem, TResult, TEnumerator> enumerator = GetEnumerator();
        return VeloTerminals.Count<TResult, OfTypeEnumerator<TSourceItem, TResult, TEnumerator>>(ref enumerator);
    }
}
