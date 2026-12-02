using System.Numerics;
using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Sources;

/// <summary>
/// Enumerates an unbounded arithmetic progression starting from a given value with a fixed step.
/// </summary>
/// <typeparam name="T">The numeric element type supporting addition.</typeparam>
public struct InfiniteSequenceEnumerator<T> : IVeloEnumerator<T>
    where T : IAdditionOperators<T, T, T>
{
    private readonly T _step;
    private T _current;
    private bool _started;

    /// <inheritdoc />
    public T Current { get; private set; }

    internal InfiniteSequenceEnumerator(T start, T step)
    {
        _current = start;
        _step = step;
        _started = false;
        Current = default!;
    }

    /// <inheritdoc />
    public bool MoveNext()
    {
        if (_started)
            _current += _step;
        else
            _started = true;
        Current = _current;
        return true;
    }

    /// <inheritdoc />
    public readonly void Dispose() { }
}
