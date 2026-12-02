using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Parallel.Abstractions;

namespace VeloLinq.Structures.Parallel.Operators;

/// <summary>
/// Represents a parallelizable source that returns elements from the start of a sequence as long as a specified condition is true.
/// </summary>
/// <typeparam name="T">The type of elements in the sequence.</typeparam>
/// <typeparam name="TSource">The type of the underlying parallel source.</typeparam>
/// <typeparam name="TEnumerator">The enumerator type of the underlying parallel source.</typeparam>
/// <typeparam name="TPredicate">The value-type predicate tested against leading elements.</typeparam>
public readonly struct ParallelTakeWhileSource<T, TSource, TEnumerator, TPredicate>
    : IVeloParallelSource<T, ParallelTakeWhileEnumerator<T, TEnumerator, TPredicate>>
    where TSource : struct, IVeloParallelSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
    where TPredicate : struct, IPredicate<T>
{
    private readonly TSource _source;
    private readonly TPredicate _predicate;
    private readonly ParallelQueryOptions _options;

    /// <inheritdoc />
    public SequenceInfo Info => _source.Info.AfterWhile();
    /// <inheritdoc />
    public bool CanSlice => false;
    /// <inheritdoc />
    public bool PreservesIndices => false;
    /// <inheritdoc />
    public int SliceCount => 0;

    internal ParallelTakeWhileSource(TSource source, TPredicate predicate, ParallelQueryOptions options)
    {
        _source = source;
        _predicate = predicate;
        _options = options;
    }

    /// <inheritdoc />
    public ParallelTakeWhileEnumerator<T, TEnumerator, TPredicate> GetEnumerator()
        => new(_source.GetEnumerator(), _predicate);

    /// <inheritdoc />
    public ParallelTakeWhileEnumerator<T, TEnumerator, TPredicate> GetSliceEnumerator(int start, int count)
        => throw new InvalidOperationException("TakeWhile does not support direct slicing.");

    /// <inheritdoc />
    public object? CreatePartitionSession(int workerCount, bool ordered)
    {
        PooledBuffer<T> buffer = new(64);
        TEnumerator enumerator = _source.GetEnumerator();
        TPredicate pred = _predicate;
        CancellationToken ct = _options.CancellationToken;
        try
        {
            try
            {
                int i = 0;
                while (enumerator.MoveNext())
                {
                    if ((i++ & 255) == 0)
                        ct.ThrowIfCancellationRequested();
                    T item = enumerator.Current;
                    if (!pred.Invoke(item))
                        break;
                    buffer.Add(item);
                }
            }
            finally
            {
                enumerator.Dispose();
            }

            T[] items = buffer.ToArray();
            return new MaterializedSliceSession<T>(items, items.Length, workerCount);
        }
        finally
        {
            buffer.Dispose();
        }
    }

    /// <inheritdoc />
    public ParallelTakeWhileEnumerator<T, TEnumerator, TPredicate> GetPartitionEnumerator(int workerId, object? session)
    {
        MaterializedSliceSession<T> slice = (MaterializedSliceSession<T>)session!;
        slice.GetSliceRange(workerId, out int start, out int count);
        return new(slice.Items, start, start + count);
    }

    /// <inheritdoc />
    public int Count()
    {
        ParallelTakeWhileEnumerator<T, TEnumerator, TPredicate> enumerator = GetEnumerator();
        return VeloTerminals.Count<T, ParallelTakeWhileEnumerator<T, TEnumerator, TPredicate>>(ref enumerator);
    }
}
