using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Parallel.Abstractions;
using VeloLinq.Structures.Parallel.Sources;

namespace VeloLinq.Structures.Parallel.Operators;

public readonly struct ParallelDistinctSource<T, TSource, TEnumerator>
    : IVeloParallelSource<T, ParallelArrayEnumerator<T>>
    where TSource : struct, IVeloParallelSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;
    private readonly IEqualityComparer<T>? _comparer;
    private readonly ParallelQueryOptions _options;

    public SequenceInfo Info => _source.Info.AfterDistinct();
    public bool CanSlice => false;
    public bool PreservesIndices => false;
    public int SliceCount => 0;

    internal ParallelDistinctSource(TSource source, IEqualityComparer<T>? comparer, ParallelQueryOptions options)
    {
        _source = source;
        _comparer = comparer;
        _options = options;
    }

    public ParallelArrayEnumerator<T> GetEnumerator()
    {
        T[] items = ParallelSetEngine.Distinct<T, TSource, TEnumerator>(_source, _comparer, _options);
        return new(items, 0, items.Length);
    }

    public ParallelArrayEnumerator<T> GetSliceEnumerator(int start, int count)
        => throw new InvalidOperationException("Distinct does not support direct slicing.");

    public object? CreatePartitionSession(int workerCount, bool ordered)
    {
        T[] items = ParallelSetEngine.Distinct<T, TSource, TEnumerator>(_source, _comparer, _options);
        return new MaterializedSliceSession<T>(items, items.Length, workerCount);
    }

    public ParallelArrayEnumerator<T> GetPartitionEnumerator(int workerId, object? session)
    {
        MaterializedSliceSession<T> slice = (MaterializedSliceSession<T>)session!;
        slice.GetSliceRange(workerId, out int start, out int count);
        return new(slice.Items, start, start + count);
    }

    public int Count()
        => ParallelSetEngine.Distinct<T, TSource, TEnumerator>(_source, _comparer, _options).Length;
}
