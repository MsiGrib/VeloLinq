using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Parallel.Operators;

public readonly struct ParallelWhereSource<T, TSource, TEnumerator, TPredicate>
    : IVeloParallelSource<T, ParallelWhereEnumerator<T, TEnumerator, TPredicate>>
    where TSource : struct, IVeloParallelSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
    where TPredicate : struct, IPredicate<T>
{
    private readonly TSource _source;
    private readonly TPredicate _predicate;

    public SequenceInfo Info => _source.Info.AfterWhere();
    public bool CanSlice => _source.CanSlice;
    public bool PreservesIndices => false;
    public int SliceCount => _source.SliceCount;

    internal ParallelWhereSource(TSource source, TPredicate predicate)
    {
        _source = source;
        _predicate = predicate;
    }

    public ParallelWhereEnumerator<T, TEnumerator, TPredicate> GetEnumerator()
        => new(_source.GetEnumerator(), _predicate);

    public ParallelWhereEnumerator<T, TEnumerator, TPredicate> GetSliceEnumerator(int start, int count)
        => new(_source.GetSliceEnumerator(start, count), _predicate);

    public object? CreatePartitionSession(int workerCount, bool ordered)
        => _source.CreatePartitionSession(workerCount, ordered);

    public ParallelWhereEnumerator<T, TEnumerator, TPredicate> GetPartitionEnumerator(int workerId, object? session)
        => new(_source.GetPartitionEnumerator(workerId, session), _predicate);

    public int Count()
    {
        ParallelWhereEnumerator<T, TEnumerator, TPredicate> enumerator = GetEnumerator();
        return VeloTerminals.Count<T, ParallelWhereEnumerator<T, TEnumerator, TPredicate>>(ref enumerator);
    }
}
