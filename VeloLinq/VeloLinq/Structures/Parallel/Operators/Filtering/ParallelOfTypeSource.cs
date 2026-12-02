using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Parallel.Operators;

public readonly struct ParallelOfTypeSource<T, TResult, TSource, TEnumerator>
    : IVeloParallelSource<TResult, ParallelOfTypeEnumerator<T, TResult, TEnumerator>>
    where TSource : struct, IVeloParallelSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;

    public SequenceInfo Info => _source.Info.AfterWhere();
    public bool CanSlice => _source.CanSlice;
    public bool PreservesIndices => false;
    public int SliceCount => _source.SliceCount;

    internal ParallelOfTypeSource(TSource source)
        => _source = source;

    public ParallelOfTypeEnumerator<T, TResult, TEnumerator> GetEnumerator()
        => new(_source.GetEnumerator());

    public ParallelOfTypeEnumerator<T, TResult, TEnumerator> GetSliceEnumerator(int start, int count)
        => new(_source.GetSliceEnumerator(start, count));

    public object? CreatePartitionSession(int workerCount, bool ordered)
        => _source.CreatePartitionSession(workerCount, ordered);

    public ParallelOfTypeEnumerator<T, TResult, TEnumerator> GetPartitionEnumerator(int workerId, object? session)
        => new(_source.GetPartitionEnumerator(workerId, session));

    public int Count()
    {
        ParallelOfTypeEnumerator<T, TResult, TEnumerator> enumerator = GetEnumerator();
        return VeloTerminals.Count<TResult, ParallelOfTypeEnumerator<T, TResult, TEnumerator>>(ref enumerator);
    }
}
