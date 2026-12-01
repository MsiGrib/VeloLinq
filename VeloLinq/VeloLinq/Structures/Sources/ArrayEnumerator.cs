using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Sources;

public struct ArrayEnumerator<T> : IVeloEnumerator<T>
{
    private readonly T[] _items;
    private int _index;

    public readonly T Current => _items[_index];

    internal ArrayEnumerator(T[] items)
    {
        _items = items;
        _index = -1;
    }

    public bool MoveNext()
    {
        int next = _index + 1;

        if (next < _items.Length)
        {
            _index = next;

            return true;
        }

        _index = _items.Length;

        return false;
    }

    public readonly void Dispose() { }
}
