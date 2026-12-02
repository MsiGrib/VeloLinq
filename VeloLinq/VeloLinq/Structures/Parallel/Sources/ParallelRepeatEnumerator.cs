using System.Runtime.CompilerServices;
using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Parallel.Sources;

/// <summary>
/// Enumerates a repeated element a specified number of times for parallel execution.
/// </summary>
/// <typeparam name="T">The type of the repeated element.</typeparam>
public struct ParallelRepeatEnumerator<T> : IVeloEnumerator<T>
{
    private readonly T _element;
    private int _remaining;

    /// <inheritdoc />
    public readonly T Current
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _element;
    }

    internal ParallelRepeatEnumerator(T element, int count)
    {
        _element = element;
        _remaining = count;
    }

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool MoveNext()
    {
        if (_remaining > 0)
        {
            _remaining--;
            return true;
        }

        return false;
    }

    /// <inheritdoc />
    public readonly void Dispose() { }
}
