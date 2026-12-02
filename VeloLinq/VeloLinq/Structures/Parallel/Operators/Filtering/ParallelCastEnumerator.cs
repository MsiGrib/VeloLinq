using System.Runtime.CompilerServices;
using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Parallel.Operators;

public struct ParallelCastEnumerator<T, TResult, TEnumerator> : IVeloEnumerator<TResult>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private TEnumerator _inner;
    private TResult _current;

    public readonly TResult Current
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _current;
    }

    internal ParallelCastEnumerator(TEnumerator inner)
    {
        _inner = inner;
        _current = default!;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool MoveNext()
    {
        if (!_inner.MoveNext())
            return false;

        object? boxed = _inner.Current;
        _current = (TResult)boxed!;
        return true;
    }

    public void Dispose()
        => _inner.Dispose();
}
