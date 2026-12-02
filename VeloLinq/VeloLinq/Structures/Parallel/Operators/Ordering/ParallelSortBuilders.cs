using VeloLinq.Structures.Parallel.Abstractions;

namespace VeloLinq.Structures.Parallel.Operators;

/// <summary>
/// Builds a primary sort key comparer for parallel <c>OrderBy</c> and <c>OrderByDescending</c> operations.
/// </summary>
/// <typeparam name="T">The type of elements being sorted.</typeparam>
/// <typeparam name="TKey">The type of the sort key.</typeparam>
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

/// <summary>
/// Builds a secondary sort key comparer chained after a previous sort builder for parallel <c>ThenBy</c> and <c>ThenByDescending</c> operations.
/// </summary>
/// <typeparam name="T">The type of elements being sorted.</typeparam>
/// <typeparam name="TKey">The type of the secondary sort key.</typeparam>
/// <typeparam name="TPreviousBuilder">The type of the preceding sort builder.</typeparam>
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
