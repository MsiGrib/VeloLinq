using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Sources;

/// <summary>
/// Enumerates the elements of a one-dimensional array.
/// </summary>
/// <typeparam name="T">The type of elements in the array.</typeparam>
public struct ArrayEnumerator<T> : IVeloEnumerator<T>
{
    private readonly T[] _items;
    private int _index;

    /// <inheritdoc />
    public readonly T Current => _items[_index];

    internal ArrayEnumerator(T[] items)
    {
        _items = items;
        _index = -1;
    }

    /// <inheritdoc />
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

    /// <inheritdoc />
    public readonly void Dispose() { }
}
