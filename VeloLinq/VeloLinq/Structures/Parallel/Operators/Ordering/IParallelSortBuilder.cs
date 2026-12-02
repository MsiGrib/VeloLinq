using VeloLinq.Structures.Parallel.Abstractions;

namespace VeloLinq.Structures.Parallel.Operators;

/// <summary>
/// Defines a builder that creates an index comparer for parallel sorting.
/// </summary>
/// <typeparam name="T">The type of elements being sorted.</typeparam>
public interface IParallelSortBuilder<T>
{
    internal IParallelIndexComparer CreateComparer(T[] items, int count, ParallelQueryOptions options);
}
