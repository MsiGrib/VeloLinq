using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

/// <summary>
/// Represents a sequence source that produces the set difference of an inner source and a second sequence.
/// </summary>
/// <typeparam name="T">The type of elements in the sequence.</typeparam>
/// <typeparam name="TSource">The underlying source type.</typeparam>
/// <typeparam name="TEnumerator">The underlying enumerator type.</typeparam>
public readonly struct ExceptSource<T, TSource, TEnumerator> : IVeloSource<T, ExceptEnumerator<T, TEnumerator>>
    where TSource : struct, IVeloSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;
    private readonly IEnumerable<T> _second;
    private readonly IEqualityComparer<T> _comparer;
    /// <inheritdoc />
    public SequenceInfo Info => _source.Info.AfterWhere();
    internal ExceptSource(TSource source, IEnumerable<T> second, IEqualityComparer<T>? comparer)
    {
        ArgumentNullException.ThrowIfNull(second);
        _source = source;
        _second = second;
        _comparer = comparer ?? EqualityComparer<T>.Default;
    }
    /// <inheritdoc />
    public ExceptEnumerator<T, TEnumerator> GetEnumerator() => new(_source.GetEnumerator(), _second, _comparer);
    /// <inheritdoc />
    public int Count()
    {
        ExceptEnumerator<T, TEnumerator> enumerator = GetEnumerator();
        return VeloTerminals.Count<T, ExceptEnumerator<T, TEnumerator>>(ref enumerator);
    }
}
