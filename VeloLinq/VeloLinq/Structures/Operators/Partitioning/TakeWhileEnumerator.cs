using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

/// <summary>
/// Enumerates elements from an inner sequence as long as a predicate remains satisfied.
/// </summary>
/// <typeparam name="T">The type of elements in the sequence.</typeparam>
/// <typeparam name="TEnumerator">The underlying enumerator type.</typeparam>
/// <typeparam name="TPredicate">The predicate type tested against each element.</typeparam>
public struct TakeWhileEnumerator<T, TEnumerator, TPredicate> : IVeloEnumerator<T>
    where TEnumerator : struct, IVeloEnumerator<T>
    where TPredicate : struct, IPredicate<T>
{
    private TEnumerator _inner;
    private TPredicate _predicate;
    private bool _finished;

    /// <inheritdoc />
    public T Current { get; private set; }

    internal TakeWhileEnumerator(TEnumerator inner, TPredicate predicate)
    {
        _inner = inner;
        _predicate = predicate;
        _finished = false;
        Current = default!;
    }

    /// <inheritdoc />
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

    /// <inheritdoc />
    public void Dispose() => _inner.Dispose();
}
