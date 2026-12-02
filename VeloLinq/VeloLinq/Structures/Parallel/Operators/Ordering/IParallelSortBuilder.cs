using VeloLinq.Structures.Parallel.Abstractions;

namespace VeloLinq.Structures.Parallel.Operators;

public interface IParallelSortBuilder<T>
{
    internal IParallelIndexComparer CreateComparer(T[] items, int count, ParallelQueryOptions options);
}
