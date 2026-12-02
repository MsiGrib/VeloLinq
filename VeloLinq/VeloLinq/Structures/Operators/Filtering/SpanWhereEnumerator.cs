using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Operators;

/// <summary>
/// Enumerates elements of a span-compatible sequence that satisfy a predicate.
/// </summary>
/// <typeparam name="T">The type of elements in the sequence.</typeparam>
/// <typeparam name="TEnumerator">The underlying enumerator type.</typeparam>
/// <typeparam name="TPredicate">The predicate type used to filter elements.</typeparam>
public ref struct SpanWhereEnumerator<T, TEnumerator, TPredicate>
    : IVeloEnumerator<T>
    where TEnumerator : IVeloEnumerator<T>, allows ref struct
    where TPredicate : struct, IPredicate<T>
{
    private TEnumerator _inner;
    private TPredicate _predicate;
    private T _current;

    /// <inheritdoc />
    public readonly T Current => _current;

    internal SpanWhereEnumerator(TEnumerator inner, TPredicate predicate)
    {
        _inner = inner;
        _predicate = predicate;
        _current = default!;
    }

    /// <inheritdoc />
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

    /// <inheritdoc />
    public void Dispose()
        => _inner.Dispose();
}
