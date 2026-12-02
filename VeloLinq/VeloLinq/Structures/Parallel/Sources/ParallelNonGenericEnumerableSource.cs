using System.Collections;
using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Parallel.Abstractions;

namespace VeloLinq.Structures.Parallel.Sources;

/// <summary>
/// Represents a parallelizable source backed by a non-generic <see cref="IEnumerable"/>.
/// </summary>
public readonly struct ParallelNonGenericEnumerableSource : IVeloParallelSource<object?, ParallelNonGenericEnumerableEnumerator>
{
    private readonly IEnumerable _source;

    /// <inheritdoc />
    public SequenceInfo Info => _source is ICollection col
        ? new(col.Count, col.Count, false, col.Count == 0, false)
        : new(null, null, false, false, false);

    /// <inheritdoc />
    public bool CanSlice => false;
    /// <inheritdoc />
    public bool PreservesIndices => false;
    /// <inheritdoc />
    public int SliceCount => 0;

    internal ParallelNonGenericEnumerableSource(IEnumerable source)
    {
        ArgumentNullException.ThrowIfNull(source);
        _source = source;
    }

    /// <inheritdoc />
    public ParallelNonGenericEnumerableEnumerator GetEnumerator()
        => new(_source.GetEnumerator());

    /// <inheritdoc />
    public ParallelNonGenericEnumerableEnumerator GetSliceEnumerator(int start, int count)
        => throw new InvalidOperationException("Source does not support slicing.");

    /// <inheritdoc />
    public object? CreatePartitionSession(int workerCount, bool ordered)
        => new ChunkedNonGenericSession(_source, ordered ? workerCount : 0);

    /// <inheritdoc />
    public ParallelNonGenericEnumerableEnumerator GetPartitionEnumerator(int workerId, object? session)
        => new((ChunkedNonGenericSession)session!, workerId);

    /// <inheritdoc />
    public int Count()
    {
        if (_source is ICollection col)
            return col.Count;

        ParallelNonGenericEnumerableEnumerator enumerator = GetEnumerator();
        return VeloTerminals.Count<object?, ParallelNonGenericEnumerableEnumerator>(ref enumerator);
    }
}
