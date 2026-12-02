using System.Runtime.CompilerServices;
using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Parallel.Operators;

/// <summary>
/// Enumerates paired elements from two enumerators or materialized slices, applying a result selector.
/// </summary>
/// <typeparam name="TFirst">The type of elements in the first sequence.</typeparam>
/// <typeparam name="TSecond">The type of elements in the second sequence.</typeparam>
/// <typeparam name="TResult">The type of elements yielded by the enumerator.</typeparam>
/// <typeparam name="TFirstEnumerator">The enumerator type of the first sequence.</typeparam>
/// <typeparam name="TSecondEnumerator">The enumerator type of the second sequence.</typeparam>
public struct ParallelZipEnumerator<TFirst, TSecond, TResult, TFirstEnumerator, TSecondEnumerator> : IVeloEnumerator<TResult>
    where TFirstEnumerator : struct, IVeloEnumerator<TFirst>
    where TSecondEnumerator : struct, IVeloEnumerator<TSecond>
{
    private TFirstEnumerator _first;
    private TSecondEnumerator _second;
    private readonly Func<TFirst, TSecond, TResult> _resultSelector;
    private readonly TFirst[]? _firstItems;
    private readonly TSecond[]? _secondItems;
    private int _index;
    private readonly int _end;
    private TResult _current;

    /// <inheritdoc />
    public readonly TResult Current
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _current;
    }

    internal ParallelZipEnumerator(
        TFirstEnumerator first,
        TSecondEnumerator second,
        Func<TFirst, TSecond, TResult> resultSelector)
    {
        _first = first;
        _second = second;
        _resultSelector = resultSelector;
        _firstItems = null;
        _secondItems = null;
        _index = 0;
        _end = 0;
        _current = default!;
    }

    internal ParallelZipEnumerator(
        TFirst[] firstItems,
        TSecond[] secondItems,
        int start,
        int end,
        Func<TFirst, TSecond, TResult> resultSelector)
    {
        _first = default;
        _second = default;
        _resultSelector = resultSelector;
        _firstItems = firstItems;
        _secondItems = secondItems;
        _index = start;
        _end = end;
        _current = default!;
    }

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool MoveNext()
    {
        if (_firstItems is not null)
        {
            if (_index < _end)
            {
                int idx = _index++;
                _current = _resultSelector(_firstItems[idx], _secondItems![idx]);
                return true;
            }

            return false;
        }

        if (_first.MoveNext() && _second.MoveNext())
        {
            _current = _resultSelector(_first.Current, _second.Current);
            return true;
        }

        return false;
    }

    /// <inheritdoc />
    public void Dispose()
    {
        if (_firstItems is not null)
            return;

        _first.Dispose();
        _second.Dispose();
    }
}
