using System.Runtime.CompilerServices;
using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Parallel.Operators;

public struct ParallelTakeEnumerator<T, TEnumerator> : IVeloEnumerator<T>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private TEnumerator _inner;
    private int _remaining;
    private readonly T[]? _items;
    private int _index;
    private readonly int _end;
    private T _current;

    public readonly T Current
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _current;
    }

    internal ParallelTakeEnumerator(TEnumerator inner, int remaining)
    {
        _inner = inner;
        _remaining = remaining;
        _items = null;
        _index = 0;
        _end = 0;
        _current = default!;
    }

    internal ParallelTakeEnumerator(T[] items, int start, int end)
    {
        _inner = default;
        _remaining = 0;
        _items = items;
        _index = start;
        _end = end;
        _current = default!;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool MoveNext()
    {
        if (_items is not null)
        {
            if (_index < _end)
            {
                _current = _items[_index++];
                return true;
            }

            return false;
        }

        if (_remaining > 0 && _inner.MoveNext())
        {
            _remaining--;
            _current = _inner.Current;
            return true;
        }

        _remaining = 0;
        return false;
    }

    public void Dispose()
    {
        if (_items is null)
            _inner.Dispose();
    }
}
