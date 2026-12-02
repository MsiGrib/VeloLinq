using System.Runtime.CompilerServices;
using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Parallel.Operators;

public struct ParallelSkipWhileEnumerator<T, TEnumerator, TPredicate> : IVeloEnumerator<T>
    where TEnumerator : struct, IVeloEnumerator<T>
    where TPredicate : struct, IPredicate<T>
{
    private TEnumerator _inner;
    private TPredicate _predicate;
    private bool _yielding;
    private readonly T[]? _items;
    private int _index;
    private readonly int _end;
    private T _current;

    public readonly T Current
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _current;
    }

    internal ParallelSkipWhileEnumerator(TEnumerator inner, TPredicate predicate)
    {
        _inner = inner;
        _predicate = predicate;
        _yielding = false;
        _items = null;
        _index = 0;
        _end = 0;
        _current = default!;
    }

    internal ParallelSkipWhileEnumerator(T[] items, int start, int end)
    {
        _inner = default;
        _predicate = default;
        _yielding = true;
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

        if (!_yielding)
        {
            while (_inner.MoveNext())
            {
                T candidate = _inner.Current;
                if (!_predicate.Invoke(candidate))
                {
                    _yielding = true;
                    _current = candidate;
                    return true;
                }
            }

            return false;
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
