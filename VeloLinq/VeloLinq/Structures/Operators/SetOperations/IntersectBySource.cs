using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

/// <summary>
/// Represents a sequence source that produces the set intersection of an inner source and a key sequence.
/// </summary>
/// <typeparam name="T">The type of elements in the sequence.</typeparam>
/// <typeparam name="TKey">The type of the key used to compare elements.</typeparam>
/// <typeparam name="TSource">The underlying source type.</typeparam>
/// <typeparam name="TEnumerator">The underlying enumerator type.</typeparam>
public readonly struct IntersectBySource<T, TKey, TSource, TEnumerator>
    : IVeloSource<T, IntersectByEnumerator<T, TKey, TEnumerator>>
    where TSource : struct, IVeloSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;
    private readonly IEnumerable<TKey> _second;
    private readonly Func<T, TKey> _keySelector;
    private readonly IEqualityComparer<TKey>? _comparer;

    /// <inheritdoc />
    public SequenceInfo Info => _source.Info.AfterWhere();

    internal IntersectBySource(
        TSource source,
        IEnumerable<TKey> second,
        Func<T, TKey> keySelector,
        IEqualityComparer<TKey>? comparer)
    {
        ArgumentNullException.ThrowIfNull(second);
        ArgumentNullException.ThrowIfNull(keySelector);
        _source = source;
        _second = second;
        _keySelector = keySelector;
        _comparer = comparer;
    }

    /// <inheritdoc />
    public IntersectByEnumerator<T, TKey, TEnumerator> GetEnumerator()
        => new(_source.GetEnumerator(), _second, _keySelector, _comparer);

    /// <inheritdoc />
    public int Count()
    {
        IntersectByEnumerator<T, TKey, TEnumerator> enumerator = GetEnumerator();
        return VeloTerminals.Count<T, IntersectByEnumerator<T, TKey, TEnumerator>>(ref enumerator);
    }
}
