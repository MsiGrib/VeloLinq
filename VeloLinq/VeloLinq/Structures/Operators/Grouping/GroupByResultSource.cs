using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

/// <summary>
/// Represents a sequence source that groups elements by key and projects a result per group.
/// </summary>
/// <typeparam name="T">The element type of the source sequence.</typeparam>
/// <typeparam name="TKey">The type of the grouping key.</typeparam>
/// <typeparam name="TElement">The type of elements in each grouping.</typeparam>
/// <typeparam name="TResult">The type of the projected result for each group.</typeparam>
/// <typeparam name="TSource">The underlying source type.</typeparam>
/// <typeparam name="TEnumerator">The underlying enumerator type.</typeparam>
public readonly struct GroupByResultSource<T, TKey, TElement, TResult, TSource, TEnumerator>
    : IVeloSource<TResult, GroupByResultEnumerator<T, TKey, TElement, TResult, TEnumerator>>
    where TSource : struct, IVeloSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;
    private readonly Func<T, TKey> _keySelector;
    private readonly Func<T, TElement> _elementSelector;
    private readonly Func<TKey, IEnumerable<TElement>, TResult> _resultSelector;
    private readonly IEqualityComparer<TKey>? _comparer;

    /// <inheritdoc />
    public SequenceInfo Info
    {
        get
        {
            SequenceInfo info = _source.Info;
            return new SequenceInfo((info.IsKnownEmpty || info.ExactCount == 0) ? 0 : null, info.UpperBound ?? info.ExactCount, false, info.IsKnownEmpty || info.ExactCount == 0, false);
        }
    }

    internal GroupByResultSource(
        TSource source,
        Func<T, TKey> keySelector,
        Func<T, TElement> elementSelector,
        Func<TKey, IEnumerable<TElement>, TResult> resultSelector,
        IEqualityComparer<TKey>? comparer)
    {
        ArgumentNullException.ThrowIfNull(keySelector);
        ArgumentNullException.ThrowIfNull(elementSelector);
        ArgumentNullException.ThrowIfNull(resultSelector);
        _source = source;
        _keySelector = keySelector;
        _elementSelector = elementSelector;
        _resultSelector = resultSelector;
        _comparer = comparer;
    }

    /// <inheritdoc />
    public GroupByResultEnumerator<T, TKey, TElement, TResult, TEnumerator> GetEnumerator()
        => new(_source.GetEnumerator(), _keySelector, _elementSelector, _resultSelector, _comparer);

    /// <inheritdoc />
    public int Count()
    {
        LookupCache<TKey, TElement> lookup = new(_comparer);
        TEnumerator enumerator = _source.GetEnumerator();
        try
        {
            while (enumerator.MoveNext())
            {
                T item = enumerator.Current;
                lookup.Add(_keySelector(item), _elementSelector(item));
            }
        }
        finally
        {
            enumerator.Dispose();
        }
        return lookup.Groups.Count;
    }
}
