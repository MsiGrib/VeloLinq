using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Parallel.Abstractions;

/// <summary>
/// Represents a deferred, value-type-backed Parallel LINQ (PLINQ) query pipeline over elements of type <typeparamref name="T"/>.
/// </summary>
/// <typeparam name="T">The type of elements yielded by the parallel sequence.</typeparam>
/// <typeparam name="TSource">The concrete parallel source producing partitions, slices, and metadata.</typeparam>
/// <typeparam name="TEnumerator">The concrete value-type enumerator used to iterate elements.</typeparam>
/// <example>
/// <code>
/// long sum = numbers.AsVeloParallel()
///     .Where(static x =&gt; (x &amp; 1) == 0)
///     .Select(static x =&gt; (long)x * 2)
///     .Sum();
/// </code>
/// </example>
public readonly partial struct VeloParallelSequence<T, TSource, TEnumerator>
    where TSource : struct, IVeloParallelSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;
    private readonly ParallelQueryOptions _options;

    internal TSource Source => _source;

    /// <summary>
    /// Gets the <see cref="ParallelQueryOptions"/> configured for this parallel query.
    /// </summary>
    public ParallelQueryOptions Options => _options;

    /// <summary>
    /// Gets the structural metadata (<see cref="Structures.Abstractions.SequenceInfo"/>) for this parallel sequence.
    /// </summary>
    public Structures.Abstractions.SequenceInfo Info => _source.Info;

    internal VeloParallelSequence(TSource source, ParallelQueryOptions options)
    {
        _source = source;
        _options = options;
    }

    /// <summary>
    /// Returns a value-type enumerator that iterates through the parallel sequence.
    /// </summary>
    /// <returns>An enumerator of type <typeparamref name="TEnumerator"/>.</returns>
    /// <exception cref="OperationCanceledException">The configured <see cref="ParallelQueryOptions.CancellationToken"/> has been canceled.</exception>
    public TEnumerator GetEnumerator()
    {
        _options.CancellationToken.ThrowIfCancellationRequested();
        return _source.GetEnumerator();
    }
}
