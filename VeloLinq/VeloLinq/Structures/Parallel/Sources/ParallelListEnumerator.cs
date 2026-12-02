using System.Runtime.CompilerServices;
using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Parallel.Sources;

public struct ParallelListEnumerator<T> : IVeloEnumerator<T>
{
    private readonly List<T> _items;
    private readonly int _end;
    private int _index;

    public readonly T Current
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _items[_index];
    }

    internal ParallelListEnumerator(List<T> items, int start, int end)
    {
        _items = items;
        _index = start - 1;
        _end = end;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool MoveNext()
    {
        int next = _index + 1;
        if (next < _end)
        {
            _index = next;
            return true;
        }

        _index = _end;
        return false;
    }

    public readonly void Dispose() { }
}
