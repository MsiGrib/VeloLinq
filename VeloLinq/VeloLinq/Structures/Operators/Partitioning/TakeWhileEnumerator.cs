using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

public struct TakeWhileEnumerator<T, TEnumerator, TPredicate> : IVeloEnumerator<T>
    where TEnumerator : struct, IVeloEnumerator<T>
    where TPredicate : struct, IPredicate<T>
{
    private TEnumerator _inner;
    private TPredicate _predicate;
    private bool _finished;

    public T Current { get; private set; }

    internal TakeWhileEnumerator(TEnumerator inner, TPredicate predicate)
    {
        _inner = inner;
        _predicate = predicate;
        _finished = false;
        Current = default!;
    }

    public bool MoveNext()
    {
        if (_finished || !_inner.MoveNext())
            return false;

        T candidate = _inner.Current;
        if (!_predicate.Invoke(candidate))
        {
            _finished = true;
            return false;
        }

        Current = candidate;
        return true;
    }

    public void Dispose() => _inner.Dispose();
}
