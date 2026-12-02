using System.Runtime.CompilerServices;
using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Parallel.Operators;

public readonly struct ParallelSelectSource<T, TResult, TSource, TEnumerator, TSelector>
    : IVeloParallelSource<TResult, ParallelSelectEnumerator<T, TResult, TEnumerator, TSelector>>
    where TSource : struct, IVeloParallelSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
    where TSelector : ISelector<T, TResult>
{
    private readonly TSource _source;
    private readonly TSelector _selector;

    public SequenceInfo Info => _source.Info.AfterSelect();
    public bool CanSlice => _source.CanSlice;
    public bool PreservesIndices => _source.PreservesIndices;
    public int SliceCount => _source.SliceCount;

    internal ParallelSelectSource(TSource source, TSelector selector)
    {
        _source = source;
        _selector = selector;
    }

    public ParallelSelectEnumerator<T, TResult, TEnumerator, TSelector> GetEnumerator()
        => new(_source.GetEnumerator(), _selector);

    public ParallelSelectEnumerator<T, TResult, TEnumerator, TSelector> GetSliceEnumerator(int start, int count)
        => new(_source.GetSliceEnumerator(start, count), _selector);

    public object? CreatePartitionSession(int workerCount, bool ordered)
        => _source.CreatePartitionSession(workerCount, ordered);

    public ParallelSelectEnumerator<T, TResult, TEnumerator, TSelector> GetPartitionEnumerator(int workerId, object? session)
        => new(_source.GetPartitionEnumerator(workerId, session), _selector);

    public int Count()
    {
        if (Info.ExactCount is int exact)
            return exact;

        if (Info.IsKnownEmpty)
            return 0;

        ParallelSelectEnumerator<T, TResult, TEnumerator, TSelector> enumerator = GetEnumerator();
        return VeloTerminals.Count<TResult, ParallelSelectEnumerator<T, TResult, TEnumerator, TSelector>>(ref enumerator);
    }
}
