using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Sources;

public readonly struct ListSource<T> : IVeloSource<T, ListEnumerator<T>>
{
    private readonly List<T> _items;

    internal List<T> Items => _items;

    public SequenceInfo Info => new(
        _items.Count,
        _items.Count,
        true,
        _items.Count == 0,
        false);

    internal ListSource(List<T> items)
        => _items = items;

    public ListEnumerator<T> GetEnumerator()
        => new(_items.GetEnumerator());

    public int Count()
        => _items.Count;
}
