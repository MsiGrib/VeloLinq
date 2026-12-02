using System.Buffers;
using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Parallel.Abstractions;

namespace VeloLinq.Structures.Parallel.Sources;

/// <summary>
/// Represents a parallelizable source backed by a <see cref="System.Collections.Concurrent.Partitioner{T}"/>.
/// </summary>
/// <typeparam name="T">The type of elements produced by the partitioner.</typeparam>
public readonly struct ParallelPartitionerSource<T> : IVeloParallelSource<T, ParallelPartitionerEnumerator<T>>
{
    private readonly Partitioner<T> _partitioner;

    internal Partitioner<T> Partitioner => _partitioner;

    /// <inheritdoc />
    public SequenceInfo Info => new(null, null, false, false, false);

    /// <inheritdoc />
    public bool CanSlice => false;
    /// <inheritdoc />
    public bool PreservesIndices => false;
    /// <inheritdoc />
    public int SliceCount => 0;

    internal ParallelPartitionerSource(Partitioner<T> partitioner)
    {
        ArgumentNullException.ThrowIfNull(partitioner);
        _partitioner = partitioner;
    }

    /// <inheritdoc />
    public ParallelPartitionerEnumerator<T> GetEnumerator()
        => new(_partitioner.GetPartitions(1)[0]);

    /// <inheritdoc />
    public ParallelPartitionerEnumerator<T> GetSliceEnumerator(int start, int count)
        => throw new InvalidOperationException("Partitioner source does not support slicing.");

    /// <inheritdoc />
    public object? CreatePartitionSession(int workerCount, bool ordered)
    {
        if (ordered && _partitioner is OrderablePartitioner<T> orderable)
        {
            T[] sortedByKey = MaterializeOrderableParallel(orderable, workerCount);
            return new MaterializedSliceSession<T>(sortedByKey, sortedByKey.Length, workerCount);
        }

        return new PartitionerSession<T>(_partitioner, workerCount);
    }

    /// <inheritdoc />
    public ParallelPartitionerEnumerator<T> GetPartitionEnumerator(int workerId, object? session)
    {
        if (session is MaterializedSliceSession<T> slice)
        {
            slice.GetSliceRange(workerId, out int start, out int count);
            return new(slice.Items, start, start + count);
        }

        return new(((PartitionerSession<T>)session!).GetPartition(workerId));
    }

    /// <inheritdoc />
    public int Count()
    {
        ParallelPartitionerEnumerator<T> enumerator = GetEnumerator();
        return VeloTerminals.Count<T, ParallelPartitionerEnumerator<T>>(ref enumerator);
    }

    private static T[] MaterializeOrderableParallel(OrderablePartitioner<T> orderable, int workerCount)
    {
        IList<IEnumerator<KeyValuePair<long, T>>> partitions = orderable.GetOrderablePartitions(workerCount);
        PooledBuffer<(long Key, T Value)>[] workerBuffers = new PooledBuffer<(long, T)>[partitions.Count];
        try
        {
            ParallelExecutionEngine.Run(partitions.Count, CancellationToken.None,
                new CollectOrderablePartitionsAction(partitions, workerBuffers));

            int total = 0;
            for (int i = 0; i < workerBuffers.Length; i++)
                total += workerBuffers[i].Count;

            if (total == 0)
                return [];

            (long Key, T Value)[] flat = ArrayPool<(long, T)>.Shared.Rent(total);
            try
            {
                int offset = 0;
                for (int i = 0; i < workerBuffers.Length; i++)
                {
                    int c = workerBuffers[i].Count;
                    if (c > 0)
                    {
                        workerBuffers[i].CopyTo(flat, offset);
                        offset += c;
                    }
                }

                Array.Sort(flat, 0, total, OrderKeyComparer.Instance);

                T[] result = new T[total];
                for (int i = 0; i < total; i++)
                    result[i] = flat[i].Value;

                return result;
            }
            finally
            {
                ArrayPool<(long, T)>.Shared.Return(flat, clearArray: RuntimeHelpers.IsReferenceOrContainsReferences<T>());
            }
        }
        finally
        {
            for (int i = 0; i < partitions.Count; i++)
                partitions[i].Dispose();
            ParallelSourceHelpers.DisposeBuffers(workerBuffers);
        }
    }

    private sealed class OrderKeyComparer : IComparer<(long Key, T Value)>
    {
        public static readonly OrderKeyComparer Instance = new();
        public int Compare((long Key, T Value) x, (long Key, T Value) y) => x.Key.CompareTo(y.Key);
    }

    private readonly struct CollectOrderablePartitionsAction(
        IList<IEnumerator<KeyValuePair<long, T>>> partitions,
        PooledBuffer<(long Key, T Value)>[] workerBuffers) : IParallelWorkerAction
    {
        public void Execute(int workerId)
        {
            PooledBuffer<(long Key, T Value)> buf = new(64);
            IEnumerator<KeyValuePair<long, T>> enumerator = partitions[workerId];
            try
            {
                while (enumerator.MoveNext())
                {
                    KeyValuePair<long, T> current = enumerator.Current;
                    buf.Add((current.Key, current.Value));
                }

                workerBuffers[workerId] = buf;
            }
            catch
            {
                buf.Dispose();
                throw;
            }
        }
    }
}
