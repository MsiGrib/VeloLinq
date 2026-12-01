using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

public struct ZipEnumerator<TFirst, TSecond, TResult, TFirstEnumerator, TSecondEnumerator, TSelector> : IVeloEnumerator<TResult>
    where TFirstEnumerator : struct, IVeloEnumerator<TFirst>
    where TSecondEnumerator : struct, IVeloEnumerator<TSecond>
    where TSelector : struct, ISelector<(TFirst First, TSecond Second), TResult>
{
    private TFirstEnumerator _first;
    private TSecondEnumerator _second;
    private TSelector _selector;

    public TResult Current { get; private set; }

    internal ZipEnumerator(TFirstEnumerator first, TSecondEnumerator second, TSelector selector)
    {
        _first = first;
        _second = second;
        _selector = selector;
        Current = default!;
    }

    public bool MoveNext()
    {
        if (!_first.MoveNext() || !_second.MoveNext())
            return false;

        Current = _selector.Invoke((_first.Current, _second.Current));
        return true;
    }

    public void Dispose()
    {
        _first.Dispose();
        _second.Dispose();
    }
}
