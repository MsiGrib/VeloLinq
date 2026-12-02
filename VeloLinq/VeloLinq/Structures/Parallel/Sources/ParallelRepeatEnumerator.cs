using System.Runtime.CompilerServices;
using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Parallel.Sources;

public struct ParallelRepeatEnumerator<T> : IVeloEnumerator<T>
{
    private readonly T _element;
    private int _remaining;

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

    public readonly void Dispose() { }
}
