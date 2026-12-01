using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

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
