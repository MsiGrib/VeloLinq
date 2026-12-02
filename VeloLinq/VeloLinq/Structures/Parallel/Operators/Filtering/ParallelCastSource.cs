using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Parallel.Operators;

public readonly struct ParallelCastSource<T, TResult, TSource, TEnumerator>
    : IVeloParallelSource<TResult, ParallelCastEnumerator<T, TResult, TEnumerator>>
    where TSource : struct, IVeloParallelSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;

    public SequenceInfo Info => _source.Info.AfterSelect();
    public bool CanSlice => _source.CanSlice;
    public bool PreservesIndices => _source.PreservesIndices;
    public int SliceCount => _source.SliceCount;

    internal ParallelCastSource(TSource source)
        => _source = source;

    public ParallelCastEnumerator<T, TResult, TEnumerator> GetEnumerator()
        => new(_source.GetEnumerator());

    public ParallelCastEnumerator<T, TResult, TEnumerator> GetSliceEnumerator(int start, int count)
        => new(_source.GetSliceEnumerator(start, count));

    public object? CreatePartitionSession(int workerCount, bool ordered)
        => _source.CreatePartitionSession(workerCount, ordered);

    public ParallelCastEnumerator<T, TResult, TEnumerator> GetPartitionEnumerator(int workerId, object? session)
        => new(_source.GetPartitionEnumerator(workerId, session));

    public int Count() => _source.Count();
}
