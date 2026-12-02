using System.Runtime.CompilerServices;
using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Parallel.Sources;

public struct ParallelRangeEnumerator : IVeloEnumerator<int>
{
    private int _current;
    private int _remaining;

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

    public readonly void Dispose() { }
}
