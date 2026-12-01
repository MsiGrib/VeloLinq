using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

public struct SelectManyEnumerator<TSourceItem, TCollection, TResult, TEnumerator> : IVeloEnumerator<TResult>
    where TEnumerator : struct, IVeloEnumerator<TSourceItem>
{
    private TEnumerator _outer;
    private readonly Func<TSourceItem, IEnumerable<TCollection>> _collectionSelector;
    private readonly Func<TSourceItem, TCollection, TResult> _resultSelector;
    private IEnumerator<TCollection>? _inner;
    private TSourceItem _outerCurrent;

    public TResult Current { get; private set; }

    internal SelectManyEnumerator(
        TEnumerator outer,
        Func<TSourceItem, IEnumerable<TCollection>> collectionSelector,
        Func<TSourceItem, TCollection, TResult> resultSelector)
    {
        _outer = outer;
        _collectionSelector = collectionSelector;
        _resultSelector = resultSelector;
        _inner = null;
        _outerCurrent = default!;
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
            IEnumerable<TCollection> collection = _collectionSelector(_outerCurrent)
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
