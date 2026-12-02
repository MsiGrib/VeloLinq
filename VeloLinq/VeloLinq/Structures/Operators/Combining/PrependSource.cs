using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

/// <summary>
/// Represents a sequence source that prepends a single element to the beginning of an inner source.
/// </summary>
/// <typeparam name="T">The type of elements in the sequence.</typeparam>
/// <typeparam name="TSource">The underlying source type.</typeparam>
/// <typeparam name="TEnumerator">The underlying enumerator type.</typeparam>
public readonly struct PrependSource<T, TSource, TEnumerator> : IVeloSource<T, PrependEnumerator<T, TEnumerator>>
    where TSource : struct, IVeloSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;
    private readonly T _value;

    /// <inheritdoc />
    public SequenceInfo Info => _source.Info.AfterAppend();

    internal PrependSource(TSource source, T value)
    {
        _source = source;
        _value = value;
    }

    /// <inheritdoc />
    public PrependEnumerator<T, TEnumerator> GetEnumerator() => new(_source.GetEnumerator(), _value);

    /// <inheritdoc />
    public int Count()
    {
        if (Info.ExactCount is int exact)
            return exact;
        PrependEnumerator<T, TEnumerator> enumerator = GetEnumerator();
        return VeloTerminals.Count<T, PrependEnumerator<T, TEnumerator>>(ref enumerator);
    }
}
