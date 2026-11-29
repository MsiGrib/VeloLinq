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
        var enumerator = GetEnumerator();
        return VeloTerminals.Count<TResult, IndexedSelectManyEnumerator<TSourceItem, TCollection, TResult, TEnumerator>>(ref enumerator);
    }
}

public struct IndexedSelectManyEnumerator<TSourceItem, TCollection, TResult, TEnumerator> : IVeloEnumerator<TResult>
    where TEnumerator : struct, IVeloEnumerator<TSourceItem>
{
    private TEnumerator _outer;
    private readonly Func<TSourceItem, int, IEnumerable<TCollection>> _collectionSelector;
    private readonly Func<TSourceItem, TCollection, TResult> _resultSelector;
    private IEnumerator<TCollection>? _inner;
    private TSourceItem _outerCurrent;
    private int _outerIndex;

    public TResult Current { get; private set; }

    internal IndexedSelectManyEnumerator(
        TEnumerator outer,
        Func<TSourceItem, int, IEnumerable<TCollection>> collectionSelector,
        Func<TSourceItem, TCollection, TResult> resultSelector)
    {
        _outer = outer;
        _collectionSelector = collectionSelector;
        _resultSelector = resultSelector;
        _inner = null;
        _outerCurrent = default!;
        _outerIndex = 0;
        Current = default!;
    }

    public bool MoveNext()
    {
        while (true)
        {
            if (_inner is not null && _inner.MoveNext())
            {
                Current = _resultSelector(_outerCurrent, _inner.Current);
                return true;
            }

            _inner?.Dispose();
            _inner = null;

            if (!_outer.MoveNext())
                return false;

            _outerCurrent = _outer.Current;
            int index = _outerIndex;
            _outerIndex = checked(_outerIndex + 1);
            IEnumerable<TCollection> collection = _collectionSelector(_outerCurrent, index)
                ?? throw new InvalidOperationException("The collection selector returned null.");
            _inner = collection.GetEnumerator();
        }
    }

    public void Dispose()
    {
        _inner?.Dispose();
        _outer.Dispose();
    }
}
