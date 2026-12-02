using System.Runtime.CompilerServices;
using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Parallel.Sources;

/// <summary>
/// Enumerates elements from a partition of a <see cref="System.Collections.Concurrent.Partitioner{T}"/>.
/// </summary>
/// <typeparam name="T">The type of elements yielded by the enumerator.</typeparam>
public struct ParallelPartitionerEnumerator<T> : IVeloEnumerator<T>
{
    private readonly IEnumerator<T>? _enumerator;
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

    internal ParallelPartitionerEnumerator(IEnumerator<T> enumerator)
    {
        _enumerator = enumerator;
        _items = null;
        _index = 0;
        _end = 0;
        _current = default!;
    }

    internal ParallelPartitionerEnumerator(T[] items, int start, int end)
    {
        _enumerator = null;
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

        if (_enumerator!.MoveNext())
        {
            _current = _enumerator.Current;
            return true;
        }

        return false;
    }

    /// <inheritdoc />
    public readonly void Dispose()
        => _enumerator?.Dispose();
}
