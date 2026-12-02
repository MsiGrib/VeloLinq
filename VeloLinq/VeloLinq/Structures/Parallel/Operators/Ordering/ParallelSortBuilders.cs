using VeloLinq.Structures.Parallel.Abstractions;

namespace VeloLinq.Structures.Parallel.Operators;

public readonly struct ParallelOrderByBuilder<T, TKey> : IParallelSortBuilder<T>
{
    private readonly Func<T, TKey> _keySelector;
    private readonly IComparer<TKey> _comparer;
    private readonly bool _descending;

    internal ParallelOrderByBuilder(Func<T, TKey> keySelector, IComparer<TKey>? comparer, bool descending)
    {
        ArgumentNullException.ThrowIfNull(keySelector);
        _keySelector = keySelector;
        _comparer = comparer ?? Comparer<TKey>.Default;
        _descending = descending;
    }

    IParallelIndexComparer IParallelSortBuilder<T>.CreateComparer(T[] items, int count, ParallelQueryOptions options)
    {
        TKey[] keys = ParallelSortEngine.ExtractKeysParallel(items, count, _keySelector, options);
        return new ParallelCachedOrderByComparer<TKey>(keys, _comparer, _descending);
    }
}

public readonly struct ParallelThenByBuilder<T, TKey, TPreviousBuilder> : IParallelSortBuilder<T>
    where TPreviousBuilder : struct, IParallelSortBuilder<T>
{
    private readonly TPreviousBuilder _previous;
    private readonly Func<T, TKey> _keySelector;
    private readonly IComparer<TKey> _comparer;
    private readonly bool _descending;

    internal ParallelThenByBuilder(
        TPreviousBuilder previous,
        Func<T, TKey> keySelector,
        IComparer<TKey>? comparer,
        bool descending)
    {
        ArgumentNullException.ThrowIfNull(keySelector);
        _previous = previous;
        _keySelector = keySelector;
        _comparer = comparer ?? Comparer<TKey>.Default;
        _descending = descending;
    }

    IParallelIndexComparer IParallelSortBuilder<T>.CreateComparer(T[] items, int count, ParallelQueryOptions options)
    {
        IParallelIndexComparer previous = _previous.CreateComparer(items, count, options);
        try
        {
            TKey[] keys = ParallelSortEngine.ExtractKeysParallel(items, count, _keySelector, options);
            return new ParallelCachedThenByComparer<TKey>(previous, keys, _comparer, _descending);
        }
        catch
        {
            previous.Dispose();
            throw;
        }
    }
}
