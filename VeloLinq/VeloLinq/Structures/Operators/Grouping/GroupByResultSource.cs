using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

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

    public GroupByResultEnumerator<T, TKey, TElement, TResult, TEnumerator> GetEnumerator()
        => new(_source.GetEnumerator(), _keySelector, _elementSelector, _resultSelector, _comparer);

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
