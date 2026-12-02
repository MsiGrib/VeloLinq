using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

/// <summary>
/// Enumerates pairs of elements from two sequences and projects each pair using a selector.
/// </summary>
/// <typeparam name="TFirst">The element type of the first sequence.</typeparam>
/// <typeparam name="TSecond">The element type of the second sequence.</typeparam>
/// <typeparam name="TResult">The type of the projected result elements.</typeparam>
/// <typeparam name="TFirstEnumerator">The enumerator type for the first sequence.</typeparam>
/// <typeparam name="TSecondEnumerator">The enumerator type for the second sequence.</typeparam>
/// <typeparam name="TSelector">The selector type combining pairs of elements.</typeparam>
public struct ZipEnumerator<TFirst, TSecond, TResult, TFirstEnumerator, TSecondEnumerator, TSelector> : IVeloEnumerator<TResult>
    where TFirstEnumerator : struct, IVeloEnumerator<TFirst>
    where TSecondEnumerator : struct, IVeloEnumerator<TSecond>
    where TSelector : struct, ISelector<(TFirst First, TSecond Second), TResult>
{
    private TFirstEnumerator _first;
    private TSecondEnumerator _second;
    private TSelector _selector;

    /// <inheritdoc />
    public TResult Current { get; private set; }

    internal ZipEnumerator(TFirstEnumerator first, TSecondEnumerator second, TSelector selector)
    {
        _first = first;
        _second = second;
        _selector = selector;
        Current = default!;
    }

    /// <inheritdoc />
    public bool MoveNext()
    {
        if (!_first.MoveNext() || !_second.MoveNext())
            return false;

        Current = _selector.Invoke((_first.Current, _second.Current));
        return true;
    }

    /// <inheritdoc />
    public void Dispose()
    {
        _first.Dispose();
        _second.Dispose();
    }
}
