using System.Runtime.CompilerServices;
using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Parallel.Operators;

/// <summary>
/// Represents a parallelizable source that projects each element using a value-type selector.
/// </summary>
/// <typeparam name="T">The type of elements in the underlying source.</typeparam>
/// <typeparam name="TResult">The type of elements in the projected sequence.</typeparam>
/// <typeparam name="TSource">The type of the underlying parallel source.</typeparam>
/// <typeparam name="TEnumerator">The enumerator type of the underlying parallel source.</typeparam>
/// <typeparam name="TSelector">The selector type applied to each element.</typeparam>
public readonly struct ParallelSelectSource<T, TResult, TSource, TEnumerator, TSelector>
    : IVeloParallelSource<TResult, ParallelSelectEnumerator<T, TResult, TEnumerator, TSelector>>
    where TSource : struct, IVeloParallelSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
    where TSelector : ISelector<T, TResult>
{
    private readonly TSource _source;
    private readonly TSelector _selector;

    /// <inheritdoc />
    public SequenceInfo Info => _source.Info.AfterSelect();
    /// <inheritdoc />
    public bool CanSlice => _source.CanSlice;
    /// <inheritdoc />
    public bool PreservesIndices => _source.PreservesIndices;
    /// <inheritdoc />
    public int SliceCount => _source.SliceCount;

    internal ParallelSelectSource(TSource source, TSelector selector)
    {
        _source = source;
        _selector = selector;
    }

    /// <inheritdoc />
    public ParallelSelectEnumerator<T, TResult, TEnumerator, TSelector> GetEnumerator()
        => new(_source.GetEnumerator(), _selector);

    /// <inheritdoc />
    public ParallelSelectEnumerator<T, TResult, TEnumerator, TSelector> GetSliceEnumerator(int start, int count)
        => new(_source.GetSliceEnumerator(start, count), _selector);

    /// <inheritdoc />
    public object? CreatePartitionSession(int workerCount, bool ordered)
        => _source.CreatePartitionSession(workerCount, ordered);

    /// <inheritdoc />
    public ParallelSelectEnumerator<T, TResult, TEnumerator, TSelector> GetPartitionEnumerator(int workerId, object? session)
        => new(_source.GetPartitionEnumerator(workerId, session), _selector);

    /// <inheritdoc />
    public int Count()
    {
        if (Info.ExactCount is int exact)
            return exact;

        if (Info.IsKnownEmpty)
            return 0;

        ParallelSelectEnumerator<T, TResult, TEnumerator, TSelector> enumerator = GetEnumerator();
        return VeloTerminals.Count<TResult, ParallelSelectEnumerator<T, TResult, TEnumerator, TSelector>>(ref enumerator);
    }
}
