using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

public readonly struct ZipThreeSource<TFirst, TSecond, TThird, TResult,
    TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator, TThirdSource, TThirdEnumerator>
    : IVeloSource<TResult, ZipThreeEnumerator<TFirst, TSecond, TThird, TResult,
        TFirstEnumerator, TSecondEnumerator, TThirdEnumerator>>
    where TFirstSource : struct, IVeloSource<TFirst, TFirstEnumerator>
    where TFirstEnumerator : struct, IVeloEnumerator<TFirst>
    where TSecondSource : struct, IVeloSource<TSecond, TSecondEnumerator>
    where TSecondEnumerator : struct, IVeloEnumerator<TSecond>
    where TThirdSource : struct, IVeloSource<TThird, TThirdEnumerator>
    where TThirdEnumerator : struct, IVeloEnumerator<TThird>
{
    private readonly TFirstSource _first;
    private readonly TSecondSource _second;
    private readonly TThirdSource _third;
    private readonly Func<TFirst, TSecond, TThird, TResult> _resultSelector;

    public SequenceInfo Info
    {
        get
        {
            SequenceInfo first = _first.Info;
            SequenceInfo second = _second.Info;
            SequenceInfo third = _third.Info;
            int? exact = first.ExactCount is int a && second.ExactCount is int b && third.ExactCount is int c
                ? Math.Min(a, Math.Min(b, c)) : null;
            int? firstBound = first.UpperBound ?? first.ExactCount;
            int? secondBound = second.UpperBound ?? second.ExactCount;
            int? thirdBound = third.UpperBound ?? third.ExactCount;
            int? bound = firstBound is int x && secondBound is int y && thirdBound is int z
                ? Math.Min(x, Math.Min(y, z)) : exact;
            bool empty = first.IsKnownEmpty || first.ExactCount == 0
                || second.IsKnownEmpty || second.ExactCount == 0
                || third.IsKnownEmpty || third.ExactCount == 0;
            return new SequenceInfo(exact, bound, false, empty || exact == 0, false);
        }
    }

    internal ZipThreeSource(TFirstSource first, TSecondSource second, TThirdSource third,
        Func<TFirst, TSecond, TThird, TResult> resultSelector)
    {
        ArgumentNullException.ThrowIfNull(resultSelector);
        _first = first;
        _second = second;
        _third = third;
        _resultSelector = resultSelector;
    }

    public ZipThreeEnumerator<TFirst, TSecond, TThird, TResult,
        TFirstEnumerator, TSecondEnumerator, TThirdEnumerator> GetEnumerator()
    {
        TFirstEnumerator first = _first.GetEnumerator();
        try
        {
            TSecondEnumerator second = _second.GetEnumerator();
            try
            {
                TThirdEnumerator third = _third.GetEnumerator();
                return new(first, second, third, _resultSelector);
            }
            catch
            {
                second.Dispose();
                throw;
            }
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
        var enumerator = GetEnumerator();
        return VeloTerminals.Count<TResult,
            ZipThreeEnumerator<TFirst, TSecond, TThird, TResult,
                TFirstEnumerator, TSecondEnumerator, TThirdEnumerator>>(ref enumerator);
    }
}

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
