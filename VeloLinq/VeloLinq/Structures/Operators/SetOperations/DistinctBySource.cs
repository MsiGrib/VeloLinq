using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

/// <summary>
/// Represents a sequence source that yields distinct elements from an inner source according to a key selector.
/// </summary>
/// <typeparam name="T">The type of elements in the sequence.</typeparam>
/// <typeparam name="TKey">The type of the key used to determine uniqueness.</typeparam>
/// <typeparam name="TSource">The underlying source type.</typeparam>
/// <typeparam name="TEnumerator">The underlying enumerator type.</typeparam>
public readonly struct DistinctBySource<T, TKey, TSource, TEnumerator>
    : IVeloSource<T, DistinctByEnumerator<T, TKey, TEnumerator>>
    where TSource : struct, IVeloSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;
    private readonly Func<T, TKey> _keySelector;
    private readonly IEqualityComparer<TKey>? _comparer;
    /// <inheritdoc />
    public SequenceInfo Info => _source.Info.AfterDistinct();
    internal DistinctBySource(TSource source, Func<T, TKey> keySelector, IEqualityComparer<TKey>? comparer)
    {
        ArgumentNullException.ThrowIfNull(keySelector);
        _source = source;
        _keySelector = keySelector;
        _comparer = comparer;
    }
    /// <inheritdoc />
    public DistinctByEnumerator<T, TKey, TEnumerator> GetEnumerator()
        => new(_source.GetEnumerator(), _keySelector, _comparer);
    /// <inheritdoc />
    public int Count()
    {
        DistinctByEnumerator<T, TKey, TEnumerator> enumerator = GetEnumerator();
        return VeloTerminals.Count<T, DistinctByEnumerator<T, TKey, TEnumerator>>(ref enumerator);
    }
}
