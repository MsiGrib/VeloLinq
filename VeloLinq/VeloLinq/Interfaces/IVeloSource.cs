using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Interfaces;

/// <summary>
/// Represents a typed, value-type-backed sequence source with structural metadata in a VeloLinq query pipeline.
/// </summary>
/// <typeparam name="T">The type of elements produced by the source.</typeparam>
/// <typeparam name="TEnumerator">The concrete enumerator type returned by <see cref="GetEnumerator"/>.</typeparam>
public interface IVeloSource<T, TEnumerator>
    where TEnumerator : IVeloEnumerator<T>, allows ref struct
{
    /// <summary>
    /// Gets structural metadata describing exact count, bounds, and contiguity of this source.
    /// </summary>
    SequenceInfo Info { get; }

    /// <summary>
    /// Returns a value-type enumerator that iterates through the sequence.
    /// </summary>
    /// <returns>An enumerator of type <typeparamref name="TEnumerator"/> positioned before the first element.</returns>
    TEnumerator GetEnumerator();

    /// <summary>
    /// Computes the number of elements in the sequence, using <see cref="Info"/> fast paths when available.
    /// </summary>
    /// <returns>The total number of elements in the sequence.</returns>
    int Count();
}
