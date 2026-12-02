using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Sources;

/// <summary>
/// Represents a VeloLinq sequence source that yields one repeated element a specified number of times.
/// </summary>
/// <typeparam name="T">The type of the repeated element.</typeparam>
public readonly struct RepeatSource<T> : IVeloSource<T, RepeatEnumerator<T>>
{
    private readonly T _element;
    private readonly int _count;

    internal T Element => _element;
    internal int ItemCount => _count;

    /// <inheritdoc />
    public SequenceInfo Info => new(_count, _count, false, _count == 0, false);

    internal RepeatSource(T element, int count)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        _element = element;
        _count = count;
    }

    /// <inheritdoc />
    public RepeatEnumerator<T> GetEnumerator() => new(_element, _count);
    /// <inheritdoc />
    public int Count() => _count;
}
