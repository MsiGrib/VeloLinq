using System.Runtime.CompilerServices;
using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Parallel.Operators;

/// <summary>
/// Enumerates elements of an inner enumerator or materialized slice that satisfy an index-aware predicate.
/// </summary>
/// <typeparam name="T">The type of elements yielded by the enumerator.</typeparam>
/// <typeparam name="TEnumerator">The type of the underlying enumerator.</typeparam>
public struct ParallelIndexedWhereEnumerator<T, TEnumerator> : IVeloEnumerator<T>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private TEnumerator _inner;
    private readonly Func<T, int, bool> _predicate;
    private readonly T[]? _items;
    private readonly int _end;
    private int _index;
    private T _current;

    /// <inheritdoc />
    public readonly T Current
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _current;
    }

    internal ParallelIndexedWhereEnumerator(TEnumerator inner, Func<T, int, bool> predicate, int startIndex)
    {
        _inner = inner;
        _predicate = predicate;
        _items = null;
        _end = 0;
        _index = startIndex;
        _current = default!;
    }

    internal ParallelIndexedWhereEnumerator(T[] items, int start, int end, Func<T, int, bool> predicate)
    {
        _inner = default;
        _predicate = predicate;
        _items = items;
        _end = end;
        _index = start;
        _current = default!;
    }

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool MoveNext()
    {
        if (_items is not null)
        {
            while (_index < _end)
            {
                int idx = _index++;
                T candidate = _items[idx];
                if (_predicate(candidate, idx))
                {
                    _current = candidate;
                    return true;
                }
            }

            return false;
        }

        while (_inner.MoveNext())
        {
            T candidate = _inner.Current;
            if (_predicate(candidate, _index++))
            {
                _current = candidate;
                return true;
            }
        }

        return false;
    }

    /// <inheritdoc />
    public void Dispose()
    {
        if (_items is null)
            _inner.Dispose();
    }
}
