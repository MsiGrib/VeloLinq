namespace VeloLinq.Interfaces;

/// <summary>
/// Defines a high-performance, value-type-compatible enumerator used across VeloLinq pipelines.
/// </summary>
/// <typeparam name="T">The type of elements yielded by the enumerator.</typeparam>
public interface IVeloEnumerator<T> : IDisposable
{
    /// <summary>
    /// Gets the element at the current position of the enumerator.
    /// </summary>
    T Current { get; }

    /// <summary>
    /// Advances the enumerator to the next element in the sequence.
    /// </summary>
    /// <returns><see langword="true"/> if the enumerator successfully advanced; <see langword="false"/> if the end of the sequence was reached.</returns>
    bool MoveNext();
}
