using System.Runtime.CompilerServices;
using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Parallel.Operators;

public struct ParallelIndexedSelectEnumerator<T, TResult, TEnumerator> : IVeloEnumerator<TResult>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private TEnumerator _inner;
    private readonly Func<T, int, TResult> _selector;
    private readonly T[]? _items;
    private readonly int _end;
    private int _index;
    private TResult _current;

    public readonly TResult Current
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _current;
    }

    internal ParallelIndexedSelectEnumerator(TEnumerator inner, Func<T, int, TResult> selector, int startIndex)
    {
        _inner = inner;
        _selector = selector;
        _items = null;
        _end = 0;
        _index = startIndex;
        _current = default!;
    }

    internal ParallelIndexedSelectEnumerator(T[] items, int start, int end, Func<T, int, TResult> selector)
    {
        _inner = default;
        _selector = selector;
        _items = items;
        _end = end;
        _index = start;
        _current = default!;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool MoveNext()
    {
        if (_items is not null)
        {
            if (_index < _end)
            {
                int idx = _index++;
                _current = _selector(_items[idx], idx);
                return true;
            }

            return false;
        }

        if (_inner.MoveNext())
        {
            _current = _selector(_inner.Current, _index++);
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
