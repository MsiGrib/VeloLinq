using System.Runtime.CompilerServices;
using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Parallel.Sources;

/// <summary>
/// Enumerates a range of elements in an array for parallel execution.
/// </summary>
/// <typeparam name="T">The type of elements in the array.</typeparam>
public struct ParallelArrayEnumerator<T> : IVeloEnumerator<T>
{
    private readonly T[] _items;
    private readonly int _end;
    private int _index;

    /// <inheritdoc />
    public readonly T Current
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _items[_index];
    }

    internal ParallelArrayEnumerator(T[] items, int start, int end)
    {
        _items = items;
        _index = start - 1;
        _end = end;
    }

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool MoveNext()
    {
        int next = _index + 1;
        if ((uint)next < (uint)_end && (uint)next < (uint)_items.Length)
        {
            _index = next;
            return true;
        }

        _index = _end;
        return false;
    }

    /// <inheritdoc />
    public readonly void Dispose() { }
}
