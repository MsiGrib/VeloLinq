using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Parallel.Operators;

/// <summary>
/// Represents a parallelizable source that filters elements using a value-type predicate.
/// </summary>
/// <typeparam name="T">The type of elements in the sequence.</typeparam>
/// <typeparam name="TSource">The type of the underlying parallel source.</typeparam>
/// <typeparam name="TEnumerator">The enumerator type of the underlying parallel source.</typeparam>
/// <typeparam name="TPredicate">The value-type predicate applied to filter elements.</typeparam>
public readonly struct ParallelWhereSource<T, TSource, TEnumerator, TPredicate>
    : IVeloParallelSource<T, ParallelWhereEnumerator<T, TEnumerator, TPredicate>>
    where TSource : struct, IVeloParallelSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
    where TPredicate : struct, IPredicate<T>
{
    private readonly TSource _source;
    private readonly TPredicate _predicate;

    /// <inheritdoc />
    public SequenceInfo Info => _source.Info.AfterWhere();
    /// <inheritdoc />
    public bool CanSlice => _source.CanSlice;
    /// <inheritdoc />
    public bool PreservesIndices => false;
    /// <inheritdoc />
    public int SliceCount => _source.SliceCount;

    internal ParallelWhereSource(TSource source, TPredicate predicate)
    {
        _source = source;
        _predicate = predicate;
    }

    /// <inheritdoc />
    public ParallelWhereEnumerator<T, TEnumerator, TPredicate> GetEnumerator()
        => new(_source.GetEnumerator(), _predicate);

    /// <inheritdoc />
    public ParallelWhereEnumerator<T, TEnumerator, TPredicate> GetSliceEnumerator(int start, int count)
        => new(_source.GetSliceEnumerator(start, count), _predicate);

    /// <inheritdoc />
    public object? CreatePartitionSession(int workerCount, bool ordered)
        => _source.CreatePartitionSession(workerCount, ordered);

    /// <inheritdoc />
    public ParallelWhereEnumerator<T, TEnumerator, TPredicate> GetPartitionEnumerator(int workerId, object? session)
        => new(_source.GetPartitionEnumerator(workerId, session), _predicate);

    /// <inheritdoc />
    public int Count()
    {
        ParallelWhereEnumerator<T, TEnumerator, TPredicate> enumerator = GetEnumerator();
        return VeloTerminals.Count<T, ParallelWhereEnumerator<T, TEnumerator, TPredicate>>(ref enumerator);
    }
}
