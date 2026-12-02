using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

/// <summary>
/// Represents a sequence source that omits a specified number of trailing elements from an inner source.
/// </summary>
/// <typeparam name="T">The type of elements in the sequence.</typeparam>
/// <typeparam name="TSource">The underlying source type.</typeparam>
/// <typeparam name="TEnumerator">The underlying enumerator type.</typeparam>
public readonly struct SkipLastSource<T, TSource, TEnumerator> : IVeloSource<T, SkipLastEnumerator<T, TEnumerator>>
    where TSource : struct, IVeloSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;
    private readonly int _count;
    /// <inheritdoc />
    public SequenceInfo Info => _source.Info.AfterSkip(_count);
    internal SkipLastSource(TSource source, int count) { _source = source; _count = Math.Max(0, count); }
    /// <inheritdoc />
    public SkipLastEnumerator<T, TEnumerator> GetEnumerator() => new(_source.GetEnumerator(), _count);
    /// <inheritdoc />
    public int Count() => Math.Max(0, _source.Count() - _count);
}
