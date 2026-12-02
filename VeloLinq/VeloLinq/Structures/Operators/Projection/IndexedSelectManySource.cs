using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

/// <summary>
/// Represents a sequence source that projects each element with its index into a collection and flattens the results.
/// </summary>
/// <typeparam name="TSourceItem">The element type of the outer sequence.</typeparam>
/// <typeparam name="TCollection">The element type of the intermediate sub-collections.</typeparam>
/// <typeparam name="TResult">The type of the projected result elements.</typeparam>
/// <typeparam name="TSource">The underlying outer source type.</typeparam>
/// <typeparam name="TEnumerator">The underlying outer enumerator type.</typeparam>
public readonly struct IndexedSelectManySource<TSourceItem, TCollection, TResult, TSource, TEnumerator>
    : IVeloSource<TResult, IndexedSelectManyEnumerator<TSourceItem, TCollection, TResult, TEnumerator>>
    where TSource : struct, IVeloSource<TSourceItem, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<TSourceItem>
{
    private readonly TSource _source;
    private readonly Func<TSourceItem, int, IEnumerable<TCollection>> _collectionSelector;
    private readonly Func<TSourceItem, TCollection, TResult> _resultSelector;

    /// <inheritdoc />
    public SequenceInfo Info => new(null, null, false, (_source.Info.IsKnownEmpty || _source.Info.ExactCount == 0), false);

    internal IndexedSelectManySource(
        TSource source,
        Func<TSourceItem, int, IEnumerable<TCollection>> collectionSelector,
        Func<TSourceItem, TCollection, TResult> resultSelector)
    {
        ArgumentNullException.ThrowIfNull(collectionSelector);
        ArgumentNullException.ThrowIfNull(resultSelector);
        _source = source;
        _collectionSelector = collectionSelector;
        _resultSelector = resultSelector;
    }

    /// <inheritdoc />
    public IndexedSelectManyEnumerator<TSourceItem, TCollection, TResult, TEnumerator> GetEnumerator()
        => new(_source.GetEnumerator(), _collectionSelector, _resultSelector);

    /// <inheritdoc />
    public int Count()
    {
        IndexedSelectManyEnumerator<TSourceItem, TCollection, TResult, TEnumerator> enumerator = GetEnumerator();
        return VeloTerminals.Count<TResult, IndexedSelectManyEnumerator<TSourceItem, TCollection, TResult, TEnumerator>>(ref enumerator);
    }
}
