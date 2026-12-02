using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Sources;

public readonly struct ArraySource<T> : IVeloSource<T, ArrayEnumerator<T>>
{
    private readonly T[] _items;

    internal T[] Items => _items;

    public SequenceInfo Info => new(
        _items.Length,
        _items.Length,
        true,
        _items.Length == 0,
        false);

    internal ArraySource(T[] items)
        => _items = items;

    public ArrayEnumerator<T> GetEnumerator()
        => new(_items);

    public int Count()
        => _items.Length;
}
