using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

/// <summary>
/// Enumerates and flattens sub-collections projected with each outer element's zero-based index.
/// </summary>
/// <typeparam name="TSourceItem">The element type of the outer sequence.</typeparam>
/// <typeparam name="TCollection">The element type of the intermediate sub-collections.</typeparam>
/// <typeparam name="TResult">The type of the projected result elements.</typeparam>
/// <typeparam name="TEnumerator">The underlying outer enumerator type.</typeparam>
public struct IndexedSelectManyEnumerator<TSourceItem, TCollection, TResult, TEnumerator> : IVeloEnumerator<TResult>
    where TEnumerator : struct, IVeloEnumerator<TSourceItem>
{
    private TEnumerator _outer;
    private readonly Func<TSourceItem, int, IEnumerable<TCollection>> _collectionSelector;
    private readonly Func<TSourceItem, TCollection, TResult> _resultSelector;
    private IEnumerator<TCollection>? _inner;
    private TSourceItem _outerCurrent;
    private int _outerIndex;

    /// <inheritdoc />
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

    /// <inheritdoc />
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

    /// <inheritdoc />
    public void Dispose()
    {
        _inner?.Dispose();
        _outer.Dispose();
    }
}
