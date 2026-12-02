using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

/// <summary>
/// Represents a sequence source that yields distinct elements from an inner source.
/// </summary>
/// <typeparam name="T">The type of elements in the sequence.</typeparam>
/// <typeparam name="TSource">The underlying source type.</typeparam>
/// <typeparam name="TEnumerator">The underlying enumerator type.</typeparam>
public readonly struct DistinctSource<T, TSource, TEnumerator> : IVeloSource<T, DistinctEnumerator<T, TEnumerator>>
    where TSource : struct, IVeloSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;
    private readonly IEqualityComparer<T> _comparer;

    /// <inheritdoc />
    public SequenceInfo Info => _source.Info.AfterDistinct();

    internal DistinctSource(TSource source, IEqualityComparer<T>? comparer)
    {
        _source = source;
        _comparer = comparer ?? EqualityComparer<T>.Default;
    }

    /// <inheritdoc />
    public DistinctEnumerator<T, TEnumerator> GetEnumerator()
        => new(_source.GetEnumerator(), _comparer);

    /// <inheritdoc />
    public int Count()
    {
        if (Info.IsKnownEmpty)
            return 0;
        DistinctEnumerator<T, TEnumerator> enumerator = GetEnumerator();
        return VeloTerminals.Count<T, DistinctEnumerator<T, TEnumerator>>(ref enumerator);
    }
}
