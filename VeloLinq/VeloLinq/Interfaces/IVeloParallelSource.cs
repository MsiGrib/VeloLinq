using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Parallel.Abstractions;

namespace VeloLinq.Interfaces;

public interface IVeloParallelSource<T, TEnumerator> : IVeloSource<T, TEnumerator>
    where TEnumerator : IVeloEnumerator<T>, allows ref struct
{
    bool CanSlice { get; }
    bool PreservesIndices { get; }
    int SliceCount { get; }
    TEnumerator GetSliceEnumerator(int start, int count);
    object? CreatePartitionSession(int workerCount, bool ordered);
    TEnumerator GetPartitionEnumerator(int workerId, object? session);
}
