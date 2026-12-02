using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Sources;

/// <summary>
/// Represents a VeloLinq sequence source backed by a one-dimensional array.
/// </summary>
/// <typeparam name="T">The type of elements in the array.</typeparam>
public readonly struct ArraySource<T> : IVeloSource<T, ArrayEnumerator<T>>
{
    private readonly T[] _items;

    internal T[] Items => _items;

    /// <inheritdoc />
    public SequenceInfo Info => new(
        _items.Length,
        _items.Length,
        true,
        _items.Length == 0,
        false);

    internal ArraySource(T[] items)
        => _items = items;

    /// <inheritdoc />
    public ArrayEnumerator<T> GetEnumerator()
        => new(_items);

    /// <inheritdoc />
    public int Count()
        => _items.Length;
}
