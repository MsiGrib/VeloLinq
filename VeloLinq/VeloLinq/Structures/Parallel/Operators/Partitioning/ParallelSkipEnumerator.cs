using System.Runtime.CompilerServices;
using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Parallel.Operators;

public struct ParallelSkipEnumerator<T, TEnumerator> : IVeloEnumerator<T>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private TEnumerator _inner;
    private int _remainingToSkip;
    private readonly T[]? _items;
    private int _index;
    private readonly int _end;
    private T _current;

    public readonly T Current
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _current;
    }

    internal ParallelSkipEnumerator(TEnumerator inner, int remainingToSkip)
    {
        _inner = inner;
        _remainingToSkip = remainingToSkip;
        _items = null;
        _index = 0;
        _end = 0;
        _current = default!;
    }

    internal ParallelSkipEnumerator(T[] items, int start, int end)
    {
        _inner = default;
        _remainingToSkip = 0;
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

        while (_remainingToSkip > 0)
        {
            if (!_inner.MoveNext())
            {
                _remainingToSkip = 0;
                return false;
            }

            _remainingToSkip--;
        }

        if (_inner.MoveNext())
        {
            _current = _inner.Current;
            return true;
        }

        return false;
    }

    public void Dispose()
    {
        if (_items is null)
            _inner.Dispose();
    }
}
