using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Parallel.Abstractions;

namespace VeloLinq.Interfaces;

/// <summary>
/// Extends <see cref="IVeloSource{T, TEnumerator}"/> with range-slicing and worker-partitioning capabilities for VeloLinq parallel execution.
/// </summary>
/// <typeparam name="T">The type of elements produced by the parallel source.</typeparam>
/// <typeparam name="TEnumerator">The concrete enumerator type yielded for slices or partitions.</typeparam>
public interface IVeloParallelSource<T, TEnumerator> : IVeloSource<T, TEnumerator>
    where TEnumerator : IVeloEnumerator<T>, allows ref struct
{
    /// <summary>
    /// Gets a value indicating whether this source can be split into independent index-based slices.
    /// </summary>
    bool CanSlice { get; }

    /// <summary>
    /// Gets a value indicating whether elements within each slice retain a 1:1 correspondence with input indices.
    /// </summary>
    bool PreservesIndices { get; }

    /// <summary>
    /// Gets the total number of sliceable elements when <see cref="CanSlice"/> is <see langword="true"/>.
    /// </summary>
    int SliceCount { get; }

    /// <summary>
    /// Returns an enumerator covering the specified slice range.
    /// </summary>
    /// <param name="start">The zero-based starting index of the slice.</param>
    /// <param name="count">The number of elements in the slice.</param>
    /// <returns>An enumerator of type <typeparamref name="TEnumerator"/> for the requested slice.</returns>
    TEnumerator GetSliceEnumerator(int start, int count);

    /// <summary>
    /// Creates a shared partitioning session across parallel workers when slice-based execution is not used.
    /// </summary>
    /// <param name="workerCount">The number of parallel workers participating in execution.</param>
    /// <param name="ordered"><see langword="true"/> if element ordering must be preserved across partitions; otherwise, <see langword="false"/>.</param>
    /// <returns>An opaque session object passed to <see cref="GetPartitionEnumerator"/>, or <see langword="null"/> if no shared state is needed.</returns>
    object? CreatePartitionSession(int workerCount, bool ordered);

    /// <summary>
    /// Returns an enumerator for the specified worker within an active partitioning session.
    /// </summary>
    /// <param name="workerId">The zero-based identifier of the calling worker.</param>
    /// <param name="session">The session object returned by <see cref="CreatePartitionSession"/>.</param>
    /// <returns>An enumerator of type <typeparamref name="TEnumerator"/> yielding the worker's assigned elements.</returns>
    TEnumerator GetPartitionEnumerator(int workerId, object? session);
}
