using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

/// <summary>
/// Defines a comparer factory used by ordered VeloLinq sequences to build key comparers for stable sorting.
/// </summary>
/// <typeparam name="T">The type of elements being ordered.</typeparam>
public interface IOrderedComparer<T>
{
    /// <summary>
    /// Creates an <see cref="IComparer{T}"/> over <see cref="IndexedValue{T}"/> items using precomputed sort keys.
    /// </summary>
    /// <param name="items">The indexed items to extract keys from.</param>
    /// <returns>A comparer for ordering <paramref name="items"/>.</returns>
    IComparer<IndexedValue<T>> CreateKeyComparer(IndexedValue<T>[] items);
}
