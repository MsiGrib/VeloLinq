using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

/// <summary>
/// Enumerates triples of elements from three sequences and projects each triple using a result selector.
/// </summary>
/// <typeparam name="TFirst">The element type of the first sequence.</typeparam>
/// <typeparam name="TSecond">The element type of the second sequence.</typeparam>
/// <typeparam name="TThird">The element type of the third sequence.</typeparam>
/// <typeparam name="TResult">The type of the projected result elements.</typeparam>
/// <typeparam name="TFirstEnumerator">The enumerator type for the first sequence.</typeparam>
/// <typeparam name="TSecondEnumerator">The enumerator type for the second sequence.</typeparam>
/// <typeparam name="TThirdEnumerator">The enumerator type for the third sequence.</typeparam>
public struct ZipThreeEnumerator<TFirst, TSecond, TThird, TResult,
    TFirstEnumerator, TSecondEnumerator, TThirdEnumerator> : IVeloEnumerator<TResult>
    where TFirstEnumerator : struct, IVeloEnumerator<TFirst>
    where TSecondEnumerator : struct, IVeloEnumerator<TSecond>
    where TThirdEnumerator : struct, IVeloEnumerator<TThird>
{
    private TFirstEnumerator _first;
    private TSecondEnumerator _second;
    private TThirdEnumerator _third;
    private readonly Func<TFirst, TSecond, TThird, TResult> _resultSelector;
    private bool _disposed;

    /// <inheritdoc />
    public TResult Current { get; private set; }

    internal ZipThreeEnumerator(TFirstEnumerator first, TSecondEnumerator second,
        TThirdEnumerator third, Func<TFirst, TSecond, TThird, TResult> resultSelector)
    {
        _first = first;
        _second = second;
        _third = third;
        _resultSelector = resultSelector;
        _disposed = false;
        Current = default!;
    }

    /// <inheritdoc />
    public bool MoveNext()
    {
        if (_disposed)
            return false;
        if (!_first.MoveNext() || !_second.MoveNext() || !_third.MoveNext())
        {
            Dispose();
            return false;
        }

        Current = _resultSelector(_first.Current, _second.Current, _third.Current);
        return true;
    }

    /// <inheritdoc />
    public void Dispose()
    {
        if (_disposed)
            return;
        _disposed = true;
        _first.Dispose();
        _second.Dispose();
        _third.Dispose();
    }
}
