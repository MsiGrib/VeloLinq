using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

/// <summary>
/// Represents a sequence source that merges two sequences element-wise using a selector.
/// </summary>
/// <typeparam name="TFirst">The element type of the first sequence.</typeparam>
/// <typeparam name="TSecond">The element type of the second sequence.</typeparam>
/// <typeparam name="TResult">The type of the projected result elements.</typeparam>
/// <typeparam name="TFirstSource">The source type for the first sequence.</typeparam>
/// <typeparam name="TFirstEnumerator">The enumerator type for the first sequence.</typeparam>
/// <typeparam name="TSecondSource">The source type for the second sequence.</typeparam>
/// <typeparam name="TSecondEnumerator">The enumerator type for the second sequence.</typeparam>
/// <typeparam name="TSelector">The selector type combining pairs of elements.</typeparam>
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

    /// <inheritdoc />
    public SequenceInfo Info => _first.Info.AfterZip(_second.Info);

    internal ZipSource(TFirstSource first, TSecondSource second, TSelector selector)
    {
        _first = first;
        _second = second;
        _selector = selector;
    }

    /// <inheritdoc />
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

    /// <inheritdoc />
    public int Count()
    {
        if (Info.ExactCount is int exact)
            return exact;
        ZipEnumerator<TFirst, TSecond, TResult, TFirstEnumerator, TSecondEnumerator, TSelector> enumerator = GetEnumerator();
        return VeloTerminals.Count<TResult, ZipEnumerator<TFirst, TSecond, TResult, TFirstEnumerator, TSecondEnumerator, TSelector>>(ref enumerator);
    }
}
