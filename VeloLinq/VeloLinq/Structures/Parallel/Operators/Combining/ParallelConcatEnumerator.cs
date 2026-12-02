using System.Runtime.CompilerServices;
using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Parallel.Operators;

/// <summary>
/// Enumerates elements from two concatenated enumerators or a materialized slice.
/// </summary>
/// <typeparam name="T">The type of elements yielded by the enumerator.</typeparam>
/// <typeparam name="TFirstEnumerator">The enumerator type of the first source.</typeparam>
/// <typeparam name="TSecondEnumerator">The enumerator type of the second source.</typeparam>
public struct ParallelConcatEnumerator<T, TFirstEnumerator, TSecondEnumerator> : IVeloEnumerator<T>
    where TFirstEnumerator : struct, IVeloEnumerator<T>
    where TSecondEnumerator : struct, IVeloEnumerator<T>
{
    private TFirstEnumerator _first;
    private TSecondEnumerator _second;
    private bool _hasFirst;
    private readonly bool _hasSecond;
    private readonly T[]? _items;
    private int _index;
    private readonly int _end;
    private T _current;

    /// <inheritdoc />
    public readonly T Current
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _current;
    }

    internal ParallelConcatEnumerator(
        TFirstEnumerator first,
        bool hasFirst,
        TSecondEnumerator second,
        bool hasSecond)
    {
        _first = first;
        _second = second;
        _hasFirst = hasFirst;
        _hasSecond = hasSecond;
        _items = null;
        _index = 0;
        _end = 0;
        _current = default!;
    }

    internal ParallelConcatEnumerator(T[] items, int start, int end)
    {
        _first = default;
        _second = default;
        _hasFirst = false;
        _hasSecond = false;
        _items = items;
        _index = start;
        _end = end;
        _current = default!;
    }

    /// <inheritdoc />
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

        if (_hasFirst)
        {
            if (_first.MoveNext())
            {
                _current = _first.Current;
                return true;
            }

            _hasFirst = false;
            _first.Dispose();
        }

        if (_hasSecond && _second.MoveNext())
        {
            _current = _second.Current;
            return true;
        }

        return false;
    }

    /// <inheritdoc />
    public void Dispose()
    {
        if (_items is not null)
            return;

        if (_hasFirst)
            _first.Dispose();
        if (_hasSecond)
            _second.Dispose();
    }
}
