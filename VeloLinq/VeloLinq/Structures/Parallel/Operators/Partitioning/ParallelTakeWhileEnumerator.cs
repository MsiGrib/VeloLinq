using System.Runtime.CompilerServices;
using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Parallel.Operators;

public struct ParallelTakeWhileEnumerator<T, TEnumerator, TPredicate> : IVeloEnumerator<T>
    where TEnumerator : struct, IVeloEnumerator<T>
    where TPredicate : struct, IPredicate<T>
{
    private TEnumerator _inner;
    private TPredicate _predicate;
    private bool _stopped;
    private readonly T[]? _items;
    private int _index;
    private readonly int _end;
    private T _current;

    public readonly T Current
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _current;
    }

    internal ParallelTakeWhileEnumerator(TEnumerator inner, TPredicate predicate)
    {
        _inner = inner;
        _predicate = predicate;
        _stopped = false;
        _items = null;
        _index = 0;
        _end = 0;
        _current = default!;
    }

    internal ParallelTakeWhileEnumerator(T[] items, int start, int end)
    {
        _inner = default;
        _predicate = default;
        _stopped = false;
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

        if (_stopped || !_inner.MoveNext())
            return false;

        T candidate = _inner.Current;
        if (_predicate.Invoke(candidate))
        {
            _current = candidate;
            return true;
        }

        _stopped = true;
        return false;
    }

    public void Dispose()
    {
        if (_items is null)
            _inner.Dispose();
    }
}
