using System.Runtime.CompilerServices;
using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Parallel.Operators;

/// <summary>
/// Enumerates elements of an inner enumerator or yields a single default value if the inner enumerator is empty.
/// </summary>
/// <typeparam name="T">The type of elements yielded by the enumerator.</typeparam>
/// <typeparam name="TEnumerator">The type of the underlying enumerator.</typeparam>
public struct ParallelDefaultIfEmptyEnumerator<T, TEnumerator> : IVeloEnumerator<T>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private TEnumerator _inner;
    private readonly T _defaultValue;
    private byte _state; // 0 = initial, 1 = yielding inner, 2 = done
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

    internal ParallelDefaultIfEmptyEnumerator(TEnumerator inner, T defaultValue)
    {
        _inner = inner;
        _defaultValue = defaultValue;
        _state = 0;
        _items = null;
        _index = 0;
        _end = 0;
        _current = default!;
    }

    internal ParallelDefaultIfEmptyEnumerator(T[] items, int start, int end)
    {
        _inner = default;
        _defaultValue = default!;
        _state = 2;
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

        if (_state == 2)
            return false;

        if (_inner.MoveNext())
        {
            _state = 1;
            _current = _inner.Current;
            return true;
        }

        if (_state == 0)
        {
            _state = 2;
            _current = _defaultValue;
            return true;
        }

        _state = 2;
        return false;
    }

    /// <inheritdoc />
    public void Dispose()
    {
        if (_items is null)
            _inner.Dispose();
    }
}
