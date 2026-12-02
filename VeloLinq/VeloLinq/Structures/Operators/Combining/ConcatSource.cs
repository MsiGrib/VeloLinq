using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

/// <summary>
/// Represents a sequence source that concatenates two sequences.
/// </summary>
/// <typeparam name="T">The type of elements in the concatenated sequence.</typeparam>
/// <typeparam name="TFirstSource">The source type for the first sequence.</typeparam>
/// <typeparam name="TFirstEnumerator">The enumerator type for the first sequence.</typeparam>
/// <typeparam name="TSecondSource">The source type for the second sequence.</typeparam>
/// <typeparam name="TSecondEnumerator">The enumerator type for the second sequence.</typeparam>
public readonly struct ConcatSource<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>
    : IVeloSource<T, ConcatEnumerator<T, TFirstEnumerator, TSecondSource, TSecondEnumerator>>
    where TFirstSource : struct, IVeloSource<T, TFirstEnumerator>
    where TFirstEnumerator : struct, IVeloEnumerator<T>
    where TSecondSource : struct, IVeloSource<T, TSecondEnumerator>
    where TSecondEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TFirstSource _first;
    private readonly TSecondSource _second;

    /// <inheritdoc />
    public SequenceInfo Info => _first.Info.AfterConcat(_second.Info);

    internal ConcatSource(TFirstSource first, TSecondSource second)
    {
        _first = first;
        _second = second;
    }

    /// <inheritdoc />
    public ConcatEnumerator<T, TFirstEnumerator, TSecondSource, TSecondEnumerator> GetEnumerator()
        => new(_first.GetEnumerator(), _second);

    /// <inheritdoc />
    public int Count()
    {
        if (Info.ExactCount is int exact)
            return exact;
        ConcatEnumerator<T, TFirstEnumerator, TSecondSource, TSecondEnumerator> enumerator = GetEnumerator();
        return VeloTerminals.Count<T, ConcatEnumerator<T, TFirstEnumerator, TSecondSource, TSecondEnumerator>>(ref enumerator);
    }
}
