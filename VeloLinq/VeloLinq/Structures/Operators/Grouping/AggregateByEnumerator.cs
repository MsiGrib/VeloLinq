using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

/// <summary>
/// Enumerates key-value pairs produced by aggregating elements of a sequence by key.
/// </summary>
/// <typeparam name="TSourceItem">The element type of the source sequence.</typeparam>
/// <typeparam name="TKey">The type of the grouping key.</typeparam>
/// <typeparam name="TAccumulate">The type of the accumulated value per key.</typeparam>
/// <typeparam name="TEnumerator">The underlying enumerator type.</typeparam>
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

    /// <inheritdoc />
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

    /// <inheritdoc />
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
        Dictionary<KeyWrapper<TKey>, int> indexes = [with(new KeyWrapperComparer<TKey>(_comparer))];
        List<KeyValuePair<TKey, TAccumulate>> results = [];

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

    /// <inheritdoc />
    public void Dispose()
    {
        DisposeSource();
        _results = null;
    }
}
