using System.Runtime.CompilerServices;
using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Parallel.Operators;

public struct ParallelIndexedSelectManyEnumerator<T, TCollection, TResult, TEnumerator> : IVeloEnumerator<TResult>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private TEnumerator _outer;
    private readonly Func<T, int, IEnumerable<TCollection>> _collectionSelector;
    private readonly Func<T, TCollection, TResult> _resultSelector;
    private readonly T[]? _items;
    private readonly int _end;
    private IEnumerator<TCollection>? _inner;
    private T _currentOuter;
    private int _index;
    private TResult _current;

    public readonly TResult Current
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _current;
    }

    internal ParallelIndexedSelectManyEnumerator(
        TEnumerator outer,
        Func<T, int, IEnumerable<TCollection>> collectionSelector,
        Func<T, TCollection, TResult> resultSelector,
        int startIndex)
    {
        _outer = outer;
        _collectionSelector = collectionSelector;
        _resultSelector = resultSelector;
        _items = null;
        _end = 0;
        _inner = null;
        _currentOuter = default!;
        _index = startIndex;
        _current = default!;
    }

    internal ParallelIndexedSelectManyEnumerator(
        T[] items,
        int start,
        int end,
        Func<T, int, IEnumerable<TCollection>> collectionSelector,
        Func<T, TCollection, TResult> resultSelector)
    {
        _outer = default;
        _collectionSelector = collectionSelector;
        _resultSelector = resultSelector;
        _items = items;
        _end = end;
        _inner = null;
        _currentOuter = default!;
        _index = start;
        _current = default!;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool MoveNext()
    {
        while (true)
        {
            if (_inner is not null)
            {
                if (_inner.MoveNext())
                {
                    _current = _resultSelector(_currentOuter, _inner.Current);
                    return true;
                }

                _inner.Dispose();
                _inner = null;
            }

            if (_items is not null)
            {
                if (_index >= _end)
                    return false;

                int idx = _index++;
                _currentOuter = _items[idx];
                IEnumerable<TCollection> collection = _collectionSelector(_currentOuter, idx);
                if (collection is not null)
                    _inner = collection.GetEnumerator();
            }
            else
            {
                if (!_outer.MoveNext())
                    return false;

                _currentOuter = _outer.Current;
                IEnumerable<TCollection> collection = _collectionSelector(_currentOuter, _index++);
                if (collection is not null)
                    _inner = collection.GetEnumerator();
            }
        }
    }

    public void Dispose()
    {
        _inner?.Dispose();
        _inner = null;
        if (_items is null)
            _outer.Dispose();
    }
}
