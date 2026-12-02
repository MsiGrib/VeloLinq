using System.Runtime.CompilerServices;
using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Parallel.Operators;

/// <summary>
/// Enumerates flattened elements produced by a collection selector and result selector.
/// </summary>
/// <typeparam name="T">The type of elements in the outer sequence.</typeparam>
/// <typeparam name="TCollection">The type of elements in the intermediate projected collections.</typeparam>
/// <typeparam name="TResult">The type of elements yielded by the enumerator.</typeparam>
/// <typeparam name="TEnumerator">The enumerator type of the outer sequence.</typeparam>
public struct ParallelSelectManyEnumerator<T, TCollection, TResult, TEnumerator> : IVeloEnumerator<TResult>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private TEnumerator _outer;
    private readonly Func<T, IEnumerable<TCollection>> _collectionSelector;
    private readonly Func<T, TCollection, TResult> _resultSelector;
    private IEnumerator<TCollection>? _inner;
    private T _currentOuter;
    private TResult _current;

    /// <inheritdoc />
    public readonly TResult Current
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _current;
    }

    internal ParallelSelectManyEnumerator(
        TEnumerator outer,
        Func<T, IEnumerable<TCollection>> collectionSelector,
        Func<T, TCollection, TResult> resultSelector)
    {
        _outer = outer;
        _collectionSelector = collectionSelector;
        _resultSelector = resultSelector;
        _inner = null;
        _currentOuter = default!;
        _current = default!;
    }

    /// <inheritdoc />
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

            if (!_outer.MoveNext())
                return false;

            _currentOuter = _outer.Current;
            IEnumerable<TCollection> collection = _collectionSelector(_currentOuter);
            if (collection is not null)
                _inner = collection.GetEnumerator();
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        _inner?.Dispose();
        _inner = null;
        _outer.Dispose();
    }
}
