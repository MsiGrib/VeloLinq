using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

/// <summary>
/// Represents a sequence source that yields the elements of an inner source in randomized order.
/// </summary>
/// <typeparam name="T">The type of elements in the sequence.</typeparam>
/// <typeparam name="TSource">The underlying source type.</typeparam>
/// <typeparam name="TEnumerator">The underlying enumerator type.</typeparam>
public readonly struct ShuffleSource<T, TSource, TEnumerator>
    : IVeloSource<T, ShuffleEnumerator<T, TEnumerator>>
    where TSource : struct, IVeloSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;

    /// <inheritdoc />
    public SequenceInfo Info
    {
        get
        {
            SequenceInfo info = _source.Info;
            return new SequenceInfo(info.ExactCount, info.UpperBound ?? info.ExactCount,
                false, info.IsKnownEmpty || info.ExactCount == 0, false);
        }
    }

    internal ShuffleSource(TSource source) => _source = source;

    /// <inheritdoc />
    public ShuffleEnumerator<T, TEnumerator> GetEnumerator()
        => new(_source.GetEnumerator());

    /// <inheritdoc />
    public int Count() => _source.Count();
}
