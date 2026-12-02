using System.Runtime.CompilerServices;
using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Parallel.Operators;

public struct ParallelSelectEnumerator<T, TResult, TEnumerator, TSelector> : IVeloEnumerator<TResult>
    where TEnumerator : struct, IVeloEnumerator<T>
    where TSelector : ISelector<T, TResult>
{
    private TEnumerator _inner;
    private TSelector _selector;
    private TResult _current;

    public readonly TResult Current
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _current;
    }

    internal ParallelSelectEnumerator(TEnumerator inner, TSelector selector)
    {
        _inner = inner;
        _selector = selector;
        _current = default!;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool MoveNext()
    {
        if (_inner.MoveNext())
        {
            _current = _selector.Invoke(_inner.Current);
            return true;
        }

        return false;
    }

    public void Dispose()
        => _inner.Dispose();
}
