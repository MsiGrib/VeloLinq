using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

/// <summary>
/// Represents a sequence source that yields a default value when the inner source is empty.
/// </summary>
/// <typeparam name="T">The type of elements in the sequence.</typeparam>
/// <typeparam name="TSource">The underlying source type.</typeparam>
/// <typeparam name="TEnumerator">The underlying enumerator type.</typeparam>
public readonly struct DefaultIfEmptySource<T, TSource, TEnumerator>
    : IVeloSource<T, DefaultIfEmptyEnumerator<T, TEnumerator>>
    where TSource : struct, IVeloSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;
    private readonly T _defaultValue;

    /// <inheritdoc />
    public SequenceInfo Info => _source.Info.AfterDefaultIfEmpty();

    internal DefaultIfEmptySource(TSource source, T defaultValue)
    {
        _source = source;
        _defaultValue = defaultValue;
    }

    /// <inheritdoc />
    public DefaultIfEmptyEnumerator<T, TEnumerator> GetEnumerator()
        => new(_source.GetEnumerator(), _defaultValue);

    /// <inheritdoc />
    public int Count()
    {
        if (Info.ExactCount is int exact)
            return exact;
        DefaultIfEmptyEnumerator<T, TEnumerator> enumerator = GetEnumerator();
        return VeloTerminals.Count<T, DefaultIfEmptyEnumerator<T, TEnumerator>>(ref enumerator);
    }
}
