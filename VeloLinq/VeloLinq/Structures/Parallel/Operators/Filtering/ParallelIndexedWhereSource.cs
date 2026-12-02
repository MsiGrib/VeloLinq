using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Parallel.Abstractions;

namespace VeloLinq.Structures.Parallel.Operators;

public readonly struct ParallelIndexedWhereSource<T, TSource, TEnumerator>
    : IVeloParallelSource<T, ParallelIndexedWhereEnumerator<T, TEnumerator>>
    where TSource : struct, IVeloParallelSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;
    private readonly Func<T, int, bool> _predicate;
    private readonly ParallelQueryOptions _options;

    public SequenceInfo Info => _source.Info.AfterWhere();
    public bool CanSlice => _source.CanSlice && _source.PreservesIndices;
    public bool PreservesIndices => false;
    public int SliceCount => CanSlice ? _source.SliceCount : 0;

    internal ParallelIndexedWhereSource(TSource source, Func<T, int, bool> predicate, ParallelQueryOptions options)
    {
        ArgumentNullException.ThrowIfNull(predicate);
        _source = source;
        _predicate = predicate;
        _options = options;
    }

    public ParallelIndexedWhereEnumerator<T, TEnumerator> GetEnumerator()
        => new(_source.GetEnumerator(), _predicate, 0);

    public ParallelIndexedWhereEnumerator<T, TEnumerator> GetSliceEnumerator(int start, int count)
        => new(_source.GetSliceEnumerator(start, count), _predicate, start);

    public object? CreatePartitionSession(int workerCount, bool ordered)
    {
        T[] items = ParallelSourceHelpers.ToArray<T, TSource, TEnumerator>(_source, _options, forceOrdered: true);
        return new MaterializedSliceSession<T>(items, items.Length, workerCount);
    }

    public ParallelIndexedWhereEnumerator<T, TEnumerator> GetPartitionEnumerator(int workerId, object? session)
    {
        MaterializedSliceSession<T> sliceSession = (MaterializedSliceSession<T>)session!;
        sliceSession.GetSliceRange(workerId, out int start, out int count);
        return new(sliceSession.Items, start, start + count, _predicate);
    }

    public int Count()
    {
        ParallelIndexedWhereEnumerator<T, TEnumerator> enumerator = GetEnumerator();
        return VeloTerminals.Count<T, ParallelIndexedWhereEnumerator<T, TEnumerator>>(ref enumerator);
    }
}
