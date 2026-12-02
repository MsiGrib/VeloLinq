using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Sources;

/// <summary>
/// Represents a VeloLinq sequence source backed by a <see cref="List{T}"/>.
/// </summary>
/// <typeparam name="T">The type of elements in the list.</typeparam>
public readonly struct ListSource<T> : IVeloSource<T, ListEnumerator<T>>
{
    private readonly List<T> _items;

    internal List<T> Items => _items;

    /// <inheritdoc />
    public SequenceInfo Info => new(
        _items.Count,
        _items.Count,
        true,
        _items.Count == 0,
        false);

    internal ListSource(List<T> items)
        => _items = items;

    /// <inheritdoc />
    public ListEnumerator<T> GetEnumerator()
        => new(_items.GetEnumerator());

    /// <inheritdoc />
    public int Count()
        => _items.Count;
}
