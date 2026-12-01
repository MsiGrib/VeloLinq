using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

public readonly struct ZipSource<TFirst, TSecond, TResult, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator, TSelector>
    : IVeloSource<TResult, ZipEnumerator<TFirst, TSecond, TResult, TFirstEnumerator, TSecondEnumerator, TSelector>>
    where TFirstSource : struct, IVeloSource<TFirst, TFirstEnumerator>
    where TFirstEnumerator : struct, IVeloEnumerator<TFirst>
    where TSecondSource : struct, IVeloSource<TSecond, TSecondEnumerator>
    where TSecondEnumerator : struct, IVeloEnumerator<TSecond>
    where TSelector : struct, ISelector<(TFirst First, TSecond Second), TResult>
{
    private readonly TFirstSource _first;
    private readonly TSecondSource _second;
    private readonly TSelector _selector;

    public SequenceInfo Info => _first.Info.AfterZip(_second.Info);

    internal ZipSource(TFirstSource first, TSecondSource second, TSelector selector)
    {
        _first = first;
        _second = second;
        _selector = selector;
    }

    public ZipEnumerator<TFirst, TSecond, TResult, TFirstEnumerator, TSecondEnumerator, TSelector> GetEnumerator()
    {
        TFirstEnumerator first = _first.GetEnumerator();
        try
        {
            TSecondEnumerator second = _second.GetEnumerator();
            return new ZipEnumerator<TFirst, TSecond, TResult, TFirstEnumerator, TSecondEnumerator, TSelector>(first, second, _selector);
        }
        catch
        {
            first.Dispose();
            throw;
        }
    }

    public int Count()
    {
        if (Info.ExactCount is int exact)
            return exact;
        ZipEnumerator<TFirst, TSecond, TResult, TFirstEnumerator, TSecondEnumerator, TSelector> enumerator = GetEnumerator();
        return VeloTerminals.Count<TResult, ZipEnumerator<TFirst, TSecond, TResult, TFirstEnumerator, TSecondEnumerator, TSelector>>(ref enumerator);
    }
}
