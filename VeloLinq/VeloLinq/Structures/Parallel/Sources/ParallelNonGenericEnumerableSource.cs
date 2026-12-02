using System.Collections;
using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Parallel.Abstractions;

namespace VeloLinq.Structures.Parallel.Sources;

public readonly struct ParallelNonGenericEnumerableSource : IVeloParallelSource<object?, ParallelNonGenericEnumerableEnumerator>
{
    private readonly IEnumerable _source;

    public SequenceInfo Info => _source is ICollection col
        ? new(col.Count, col.Count, false, col.Count == 0, false)
        : new(null, null, false, false, false);

    public bool CanSlice => false;
    public bool PreservesIndices => false;
    public int SliceCount => 0;

    internal ParallelNonGenericEnumerableSource(IEnumerable source)
    {
        ArgumentNullException.ThrowIfNull(source);
        _source = source;
    }

    public ParallelNonGenericEnumerableEnumerator GetEnumerator()
        => new(_source.GetEnumerator());

    public ParallelNonGenericEnumerableEnumerator GetSliceEnumerator(int start, int count)
        => throw new InvalidOperationException("Source does not support slicing.");

    public object? CreatePartitionSession(int workerCount, bool ordered)
        => new ChunkedNonGenericSession(_source, ordered ? workerCount : 0);

    public ParallelNonGenericEnumerableEnumerator GetPartitionEnumerator(int workerId, object? session)
        => new((ChunkedNonGenericSession)session!, workerId);

    public int Count()
    {
        if (_source is ICollection col)
            return col.Count;

        ParallelNonGenericEnumerableEnumerator enumerator = GetEnumerator();
        return VeloTerminals.Count<object?, ParallelNonGenericEnumerableEnumerator>(ref enumerator);
    }
}
