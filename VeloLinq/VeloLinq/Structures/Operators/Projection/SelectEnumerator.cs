using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Operators;

public struct SelectEnumerator<T, TResult, TEnumerator, TSelector> : IVeloEnumerator<TResult>
    where TEnumerator : struct, IVeloEnumerator<T>
    where TSelector : ISelector<T, TResult>
{
    private TEnumerator _inner;
    private TSelector _selector;
    private TResult _current;

    public readonly TResult Current => _current;

    internal SelectEnumerator(TEnumerator inner, TSelector selector)
    {
        _inner = inner;
        _selector = selector;
        _current = default!;
    }

    public bool MoveNext()
    {
        if (!_inner.MoveNext())
            return false;

        _current = _selector.Invoke(_inner.Current);
        return true;
    }

    public void Dispose()
        => _inner.Dispose();
}
