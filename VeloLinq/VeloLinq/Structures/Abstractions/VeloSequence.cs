using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Abstractions;

/// <summary>
/// Represents a deferred, value-type-backed VeloLinq query pipeline over elements of type <typeparamref name="T"/>.
/// </summary>
/// <typeparam name="T">The type of elements yielded by the sequence.</typeparam>
/// <typeparam name="TSource">The concrete value-type source producing elements and metadata.</typeparam>
/// <typeparam name="TEnumerator">The concrete value-type enumerator used to iterate the sequence.</typeparam>
/// <example>
/// <code>
/// int[] result = numbers.AsVelo()
///     .Where(static x =&gt; x &gt; 0)
///     .Select(static x =&gt; x * 2)
///     .ToArray();
/// </code>
/// </example>
public readonly partial struct VeloSequence<T, TSource, TEnumerator>
    where TSource : struct, IVeloSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;

    internal TSource Source => _source;

    /// <summary>
    /// Gets the structural metadata (<see cref="SequenceInfo"/>) for this sequence.
    /// </summary>
    public SequenceInfo Info => _source.Info;

    internal VeloSequence(TSource source)
        => _source = source;

    /// <summary>
    /// Returns a value-type enumerator that iterates through the sequence.
    /// </summary>
    /// <returns>An enumerator of type <typeparamref name="TEnumerator"/>.</returns>
    public TEnumerator GetEnumerator()
        => _source.GetEnumerator();
}
