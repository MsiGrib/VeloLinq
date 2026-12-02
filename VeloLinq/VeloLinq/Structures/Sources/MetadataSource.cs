using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Sources;

/// <summary>
/// Wraps an existing source to override its structural metadata as sorted ascending.
/// </summary>
/// <typeparam name="T">The type of elements produced by the source.</typeparam>
/// <typeparam name="TSource">The underlying source type.</typeparam>
/// <typeparam name="TEnumerator">The enumerator type of the underlying source.</typeparam>
public readonly struct MetadataSource<T, TSource, TEnumerator> : IVeloSource<T, TEnumerator>
    where TSource : struct, IVeloSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;

    /// <inheritdoc />
    public SequenceInfo Info => _source.Info.WithSortedAscending();

    internal MetadataSource(TSource source)
        => _source = source;

    /// <inheritdoc />
    public TEnumerator GetEnumerator()
        => _source.GetEnumerator();

    /// <inheritdoc />
    public int Count()
        => _source.Count();
}
