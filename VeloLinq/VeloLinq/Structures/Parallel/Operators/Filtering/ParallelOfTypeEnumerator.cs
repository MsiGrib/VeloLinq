using System.Runtime.CompilerServices;
using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Parallel.Operators;

public struct ParallelOfTypeEnumerator<T, TResult, TEnumerator> : IVeloEnumerator<TResult>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private TEnumerator _inner;
    private TResult _current;

    public readonly TResult Current
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _current;
    }

    internal ParallelOfTypeEnumerator(TEnumerator inner)
    {
        _inner = inner;
        _current = default!;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool MoveNext()
    {
        while (_inner.MoveNext())
        {
            if (_inner.Current is TResult match)
            {
                _current = match;
                return true;
            }
        }

        return false;
    }

    public void Dispose()
        => _inner.Dispose();
}
