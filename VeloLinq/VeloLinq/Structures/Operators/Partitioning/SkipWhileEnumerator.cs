using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

public struct SkipWhileEnumerator<T, TEnumerator, TPredicate> : IVeloEnumerator<T>
    where TEnumerator : struct, IVeloEnumerator<T>
    where TPredicate : struct, IPredicate<T>
{
    private TEnumerator _inner;
    private TPredicate _predicate;
    private bool _skipping;

    public T Current { get; private set; }

    internal SkipWhileEnumerator(TEnumerator inner, TPredicate predicate)
    {
        _inner = inner;
        _predicate = predicate;
        _skipping = true;
        Current = default!;
    }

    public bool MoveNext()
    {
        while (_inner.MoveNext())
        {
            T candidate = _inner.Current;
            if (_skipping && _predicate.Invoke(candidate))
                continue;

            _skipping = false;
            Current = candidate;
            return true;
        }

        return false;
    }

    public void Dispose() => _inner.Dispose();
}
