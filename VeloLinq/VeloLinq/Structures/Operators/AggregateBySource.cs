using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

/// <summary>
/// Deferred, insertion-order-preserving aggregation grouped by key. Only one accumulator
/// is stored per distinct key; unlike GroupBy this does not retain source elements.
/// </summary>
public readonly struct AggregateBySource<TSourceItem, TKey, TAccumulate, TSource, TEnumerator>
    : IVeloSource<KeyValuePair<TKey, TAccumulate>, AggregateByEnumerator<TSourceItem, TKey, TAccumulate, TEnumerator>>
    where TSource : struct, IVeloSource<TSourceItem, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<TSourceItem>
{
    private readonly TSource _source;
    private readonly Func<TSourceItem, TKey> _keySelector;
    private readonly Func<TKey, TAccumulate> _seedSelector;
    private readonly Func<TAccumulate, TSourceItem, TAccumulate> _accumulator;
    private readonly IEqualityComparer<TKey>? _comparer;

    public SequenceInfo Info
    {
        get
        {
            SequenceInfo info = _source.Info;
            bool empty = info.IsKnownEmpty || info.ExactCount == 0;
            return new SequenceInfo(empty ? 0 : null, info.UpperBound ?? info.ExactCount,
                false, empty, false);
        }
    }

    internal AggregateBySource(
        TSource source,
        Func<TSourceItem, TKey> keySelector,
        Func<TKey, TAccumulate> seedSelector,
        Func<TAccumulate, TSourceItem, TAccumulate> accumulator,
        IEqualityComparer<TKey>? comparer)
    {
        ArgumentNullException.ThrowIfNull(keySelector);
        ArgumentNullException.ThrowIfNull(seedSelector);
        ArgumentNullException.ThrowIfNull(accumulator);
        _source = source;
        _keySelector = keySelector;
        _seedSelector = seedSelector;
        _accumulator = accumulator;
        _comparer = comparer;
    }

    public AggregateByEnumerator<TSourceItem, TKey, TAccumulate, TEnumerator> GetEnumerator()
        => new(_source.GetEnumerator(), _keySelector, _seedSelector, _accumulator, _comparer);

    public int Count()
    {
        var enumerator = GetEnumerator();
        return VeloTerminals.Count<KeyValuePair<TKey, TAccumulate>,
            AggregateByEnumerator<TSourceItem, TKey, TAccumulate, TEnumerator>>(ref enumerator);
    }
}

public struct AggregateByEnumerator<TSourceItem, TKey, TAccumulate, TEnumerator>
    : IVeloEnumerator<KeyValuePair<TKey, TAccumulate>>
    where TEnumerator : struct, IVeloEnumerator<TSourceItem>
{
    private TEnumerator _source;
    private readonly Func<TSourceItem, TKey> _keySelector;
    private readonly Func<TKey, TAccumulate> _seedSelector;
    private readonly Func<TAccumulate, TSourceItem, TAccumulate> _accumulator;
    private readonly IEqualityComparer<TKey>? _comparer;
    private List<KeyValuePair<TKey, TAccumulate>>? _results;
    private int _index;
    private bool _initialized;
    private bool _sourceDisposed;

    public KeyValuePair<TKey, TAccumulate> Current { get; private set; }

    internal AggregateByEnumerator(
        TEnumerator source,
        Func<TSourceItem, TKey> keySelector,
        Func<TKey, TAccumulate> seedSelector,
        Func<TAccumulate, TSourceItem, TAccumulate> accumulator,
        IEqualityComparer<TKey>? comparer)
    {
        _source = source;
        _keySelector = keySelector;
        _seedSelector = seedSelector;
        _accumulator = accumulator;
        _comparer = comparer;
        _results = null;
        _index = 0;
        _initialized = false;
        _sourceDisposed = false;
        Current = default;
    }

    public bool MoveNext()
    {
        EnsureInitialized();
        if (_index >= _results!.Count)
            return false;

        Current = _results[_index++];
        return true;
    }

    private void EnsureInitialized()
    {
        if (_initialized)
            return;

        _initialized = true;
        Dictionary<KeyWrapper<TKey>, int> indexes = new(new KeyWrapperComparer<TKey>(_comparer));
        List<KeyValuePair<TKey, TAccumulate>> results = new();
        try
        {
            while (_source.MoveNext())
            {
                TSourceItem item = _source.Current;
                TKey key = _keySelector(item);
                KeyWrapper<TKey> wrapped = new(key);
                if (indexes.TryGetValue(wrapped, out int index))
                {
                    KeyValuePair<TKey, TAccumulate> current = results[index];
                    results[index] = new KeyValuePair<TKey, TAccumulate>(
                        current.Key, _accumulator(current.Value, item));
                }
                else
                {
                    TAccumulate seed = _seedSelector(key);
                    TAccumulate value = _accumulator(seed, item);
                    indexes.Add(wrapped, results.Count);
                    results.Add(new KeyValuePair<TKey, TAccumulate>(key, value));
                }
            }
        }
        finally
        {
            DisposeSource();
        }

        _results = results;
    }

    private void DisposeSource()
    {
        if (_sourceDisposed)
            return;
        _sourceDisposed = true;
        _source.Dispose();
    }

    public void Dispose()
    {
        DisposeSource();
        _results = null;
    }
}
