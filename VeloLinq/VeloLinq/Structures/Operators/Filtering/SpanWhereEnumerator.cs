using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Operators;

public ref struct SpanWhereEnumerator<T, TEnumerator, TPredicate>
    : IVeloEnumerator<T>
    where TEnumerator : IVeloEnumerator<T>, allows ref struct
    where TPredicate : struct, IPredicate<T>
{
    private TEnumerator _inner;
    private TPredicate _predicate;
    private T _current;

    public readonly T Current => _current;

    internal SpanWhereEnumerator(TEnumerator inner, TPredicate predicate)
    {
        _inner = inner;
        _predicate = predicate;
        _current = default!;
    }

    public bool MoveNext()
    {
        while (_inner.MoveNext())
        {
            T candidate = _inner.Current;

            if (_predicate.Invoke(candidate))
            {
                _current = candidate;

                return true;
            }
        }

        return false;
    }

    public void Dispose()
        => _inner.Dispose();
}
