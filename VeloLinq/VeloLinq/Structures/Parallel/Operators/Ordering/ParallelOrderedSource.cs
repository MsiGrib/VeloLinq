using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Parallel.Abstractions;
using VeloLinq.Structures.Parallel.Sources;

namespace VeloLinq.Structures.Parallel.Operators;

public readonly struct ParallelOrderedSource<T, TSource, TEnumerator, TSortBuilder>
    : IVeloParallelSource<T, ParallelArrayEnumerator<T>>
    where TSource : struct, IVeloParallelSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
    where TSortBuilder : struct, IParallelSortBuilder<T>
{
    private readonly TSource _source;
    private readonly TSortBuilder _builder;
    private readonly ParallelQueryOptions _options;

    internal TSource InnerSource => _source;
    internal TSortBuilder Builder => _builder;
    internal ParallelQueryOptions InnerOptions => _options;

    public SequenceInfo Info
    {
        get
        {
            SequenceInfo info = _source.Info;
            return new(info.ExactCount, info.UpperBound, false, info.IsKnownEmpty || info.ExactCount == 0, false);
        }
    }

    public bool CanSlice => false;
    public bool PreservesIndices => false;
    public int SliceCount => 0;

    internal ParallelOrderedSource(TSource source, TSortBuilder builder, ParallelQueryOptions options)
    {
        _source = source;
        _builder = builder;
        _options = options;
    }

    private T[] MaterializeSorted()
    {
        ParallelSourceHelpers.MaterializePooled<T, TSource, TEnumerator>(
            _source, _options, out T[] items, out int count, out bool isRented, forceOrdered: true);

        if (count == 0)
            return [];

        try
        {
            IParallelIndexComparer comparer = _builder.CreateComparer(items, count, _options);
            return ParallelSortEngine.Sort(items, count, comparer, _options);
        }
        finally
        {
            ParallelSourceHelpers.ReturnBuffer(items, isRented);
        }
    }

    public ParallelArrayEnumerator<T> GetEnumerator()
    {
        T[] sorted = MaterializeSorted();
        return new(sorted, 0, sorted.Length);
    }

    public ParallelArrayEnumerator<T> GetSliceEnumerator(int start, int count)
        => throw new InvalidOperationException("Ordered source does not support direct slicing.");

    public object? CreatePartitionSession(int workerCount, bool ordered)
    {
        T[] sorted = MaterializeSorted();
        return new MaterializedSliceSession<T>(sorted, sorted.Length, workerCount);
    }

    public ParallelArrayEnumerator<T> GetPartitionEnumerator(int workerId, object? session)
    {
        MaterializedSliceSession<T> slice = (MaterializedSliceSession<T>)session!;
        slice.GetSliceRange(workerId, out int start, out int count);
        return new(slice.Items, start, start + count);
    }

    public int Count() => _source.Count();
}
