using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Parallel.Abstractions;

namespace VeloLinq.Structures.Parallel.Sources;

public readonly struct ParallelEnumerableSource<T> : IVeloParallelSource<T, ParallelEnumerableEnumerator<T>>
{
    private readonly IEnumerable<T> _source;

    public SequenceInfo Info
    {
        get
        {
            if (_source is T[] array)
                return new(array.Length, array.Length, true, array.Length == 0, false);

            if (_source is List<T> list)
                return new(list.Count, list.Count, true, list.Count == 0, false);

            if (_source is ICollection<T> col)
                return new(col.Count, col.Count, false, col.Count == 0, false);

            if (_source is IReadOnlyCollection<T> roCol)
                return new(roCol.Count, roCol.Count, false, roCol.Count == 0, false);

            return new(null, null, false, false, false);
        }
    }

    public bool CanSlice => _source is T[] or List<T>;
    public bool PreservesIndices => _source is T[] or List<T>;

    public int SliceCount => _source switch
    {
        T[] array => array.Length,
        List<T> list => list.Count,
        _ => 0
    };

    internal ParallelEnumerableSource(IEnumerable<T> source)
    {
        ArgumentNullException.ThrowIfNull(source);
        _source = source;
    }

    public ParallelEnumerableEnumerator<T> GetEnumerator()
    {
        if (_source is T[] array)
            return new(array, 0, array.Length);

        if (_source is List<T> list)
            return new(list, 0, list.Count);

        return new(_source.GetEnumerator());
    }

    public ParallelEnumerableEnumerator<T> GetSliceEnumerator(int start, int count)
    {
        if (_source is T[] array)
            return new(array, start, start + count);

        if (_source is List<T> list)
            return new(list, start, start + count);

        throw new InvalidOperationException("Source does not support slicing.");
    }

    public object? CreatePartitionSession(int workerCount, bool ordered)
        => CanSlice ? null : new ChunkedEnumerableSession<T>(_source, ordered ? workerCount : 0);

    public ParallelEnumerableEnumerator<T> GetPartitionEnumerator(int workerId, object? session)
    {
        if (_source is T[] array)
            return new(array, 0, array.Length);

        if (_source is List<T> list)
            return new(list, 0, list.Count);

        return new((ChunkedEnumerableSession<T>)session!, workerId);
    }

    public int Count()
    {
        if (_source is ICollection<T> col)
            return col.Count;

        if (_source is IReadOnlyCollection<T> roCol)
            return roCol.Count;

        ParallelEnumerableEnumerator<T> enumerator = GetEnumerator();
        return VeloTerminals.Count<T, ParallelEnumerableEnumerator<T>>(ref enumerator);
    }
}
