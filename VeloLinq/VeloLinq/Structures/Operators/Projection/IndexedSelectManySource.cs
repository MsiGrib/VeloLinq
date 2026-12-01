using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

public readonly struct IndexedSelectManySource<TSourceItem, TCollection, TResult, TSource, TEnumerator>
    : IVeloSource<TResult, IndexedSelectManyEnumerator<TSourceItem, TCollection, TResult, TEnumerator>>
    where TSource : struct, IVeloSource<TSourceItem, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<TSourceItem>
{
    private readonly TSource _source;
    private readonly Func<TSourceItem, int, IEnumerable<TCollection>> _collectionSelector;
    private readonly Func<TSourceItem, TCollection, TResult> _resultSelector;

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

    public IndexedSelectManyEnumerator<TSourceItem, TCollection, TResult, TEnumerator> GetEnumerator()
        => new(_source.GetEnumerator(), _collectionSelector, _resultSelector);

    public int Count()
    {
        IndexedSelectManyEnumerator<TSourceItem, TCollection, TResult, TEnumerator> enumerator = GetEnumerator();
        return VeloTerminals.Count<TResult, IndexedSelectManyEnumerator<TSourceItem, TCollection, TResult, TEnumerator>>(ref enumerator);
    }
}
