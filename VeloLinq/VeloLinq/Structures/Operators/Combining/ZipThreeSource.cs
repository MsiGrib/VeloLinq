using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

/// <summary>
/// Represents a sequence source that merges three sequences element-wise using a result selector.
/// </summary>
/// <typeparam name="TFirst">The element type of the first sequence.</typeparam>
/// <typeparam name="TSecond">The element type of the second sequence.</typeparam>
/// <typeparam name="TThird">The element type of the third sequence.</typeparam>
/// <typeparam name="TResult">The type of the projected result elements.</typeparam>
/// <typeparam name="TFirstSource">The source type for the first sequence.</typeparam>
/// <typeparam name="TFirstEnumerator">The enumerator type for the first sequence.</typeparam>
/// <typeparam name="TSecondSource">The source type for the second sequence.</typeparam>
/// <typeparam name="TSecondEnumerator">The enumerator type for the second sequence.</typeparam>
/// <typeparam name="TThirdSource">The source type for the third sequence.</typeparam>
/// <typeparam name="TThirdEnumerator">The enumerator type for the third sequence.</typeparam>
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

    /// <inheritdoc />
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

    /// <inheritdoc />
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

    /// <inheritdoc />
    public int Count()
    {
        if (Info.ExactCount is int exact)
            return exact;
        ZipThreeEnumerator<TFirst, TSecond, TThird, TResult, TFirstEnumerator, TSecondEnumerator, TThirdEnumerator> enumerator = GetEnumerator();
        return VeloTerminals.Count<TResult,
            ZipThreeEnumerator<TFirst, TSecond, TThird, TResult,
                TFirstEnumerator, TSecondEnumerator, TThirdEnumerator>>(ref enumerator);
    }
}
