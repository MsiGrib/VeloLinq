using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Parallel.Abstractions;
using VeloLinq.Structures.Parallel.Sources;

namespace VeloLinq.Structures.Parallel.Operators;

public readonly struct ParallelIntersectSource<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>
    : IVeloParallelSource<T, ParallelArrayEnumerator<T>>
    where TFirstSource : struct, IVeloParallelSource<T, TFirstEnumerator>
    where TFirstEnumerator : struct, IVeloEnumerator<T>
    where TSecondSource : struct, IVeloParallelSource<T, TSecondEnumerator>
    where TSecondEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TFirstSource _first;
    private readonly TSecondSource _second;
    private readonly IEqualityComparer<T>? _comparer;
    private readonly ParallelQueryOptions _options;

    public SequenceInfo Info
    {
        get
        {
            SequenceInfo f = _first.Info;
            SequenceInfo s = _second.Info;
            bool empty = f.IsKnownEmpty || f.ExactCount == 0 || s.IsKnownEmpty || s.ExactCount == 0;
            return new(empty ? 0 : null, empty ? 0 : (f.UpperBound ?? f.ExactCount), false, empty, f.IsSortedAscending);
        }
    }

    public bool CanSlice => false;
    public bool PreservesIndices => false;
    public int SliceCount => 0;

    internal ParallelIntersectSource(
        TFirstSource first,
        TSecondSource second,
        IEqualityComparer<T>? comparer,
        ParallelQueryOptions options)
    {
        _first = first;
        _second = second;
        _comparer = comparer;
        _options = options;
    }

    public ParallelArrayEnumerator<T> GetEnumerator()
    {
        T[] items = ParallelSetEngine.Intersect<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>(
            _first, _second, _comparer, _options);
        return new(items, 0, items.Length);
    }

    public ParallelArrayEnumerator<T> GetSliceEnumerator(int start, int count)
        => throw new InvalidOperationException("Intersect does not support direct slicing.");

    public object? CreatePartitionSession(int workerCount, bool ordered)
    {
        T[] items = ParallelSetEngine.Intersect<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>(
            _first, _second, _comparer, _options);
        return new MaterializedSliceSession<T>(items, items.Length, workerCount);
    }

    public ParallelArrayEnumerator<T> GetPartitionEnumerator(int workerId, object? session)
    {
        MaterializedSliceSession<T> slice = (MaterializedSliceSession<T>)session!;
        slice.GetSliceRange(workerId, out int start, out int count);
        return new(slice.Items, start, start + count);
    }

    public int Count()
        => ParallelSetEngine.Intersect<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>(
            _first, _second, _comparer, _options).Length;
}
