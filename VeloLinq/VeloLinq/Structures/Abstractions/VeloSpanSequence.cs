using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Abstractions;

/// <summary>
/// Represents a stack-only, <see langword="ref struct"/> VeloLinq query pipeline over <see cref="ReadOnlySpan{T}"/> elements.
/// </summary>
/// <typeparam name="T">The type of elements yielded by the span sequence.</typeparam>
/// <typeparam name="TSource">The concrete span-compatible source type.</typeparam>
/// <typeparam name="TEnumerator">The concrete span-compatible enumerator type.</typeparam>
/// <example>
/// <code>
/// ReadOnlySpan&lt;int&gt; span = [1, 2, 3, 4];
/// int sum = span.AsVelo().Where(static x =&gt; (x &amp; 1) == 0).Sum(); // 6
/// </code>
/// </example>
public readonly ref struct VeloSpanSequence<T, TSource, TEnumerator>
    where TSource : IVeloSource<T, TEnumerator>, allows ref struct
    where TEnumerator : IVeloEnumerator<T>, allows ref struct
{
    private readonly TSource _source;

    internal TSource Source => _source;

    /// <summary>
    /// Gets the structural metadata (<see cref="SequenceInfo"/>) for this span sequence.
    /// </summary>
    public SequenceInfo Info => _source.Info;

    internal VeloSpanSequence(TSource source)
        => _source = source;

    /// <summary>
    /// Returns a stack-only enumerator that iterates through the span sequence.
    /// </summary>
    /// <returns>An enumerator of type <typeparamref name="TEnumerator"/>.</returns>
    public TEnumerator GetEnumerator()
        => _source.GetEnumerator();
}
