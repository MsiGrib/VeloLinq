using System.Runtime.CompilerServices;
using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Parallel.Sources;

/// <summary>
/// Enumerates a range of integral numbers for parallel execution.
/// </summary>
public struct ParallelRangeEnumerator : IVeloEnumerator<int>
{
    private int _current;
    private int _remaining;

    /// <inheritdoc />
    public readonly int Current
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _current;
    }

    internal ParallelRangeEnumerator(int start, int count)
    {
        _current = start - 1;
        _remaining = count;
    }

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool MoveNext()
    {
        if (_remaining > 0)
        {
            _current++;
            _remaining--;
            return true;
        }

        return false;
    }

    /// <inheritdoc />
    public readonly void Dispose() { }
}
