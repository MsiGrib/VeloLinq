using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

/// <summary>
/// Enumerates elements of an inner sequence after bypassing leading elements that satisfy a predicate.
/// </summary>
/// <typeparam name="T">The type of elements in the sequence.</typeparam>
/// <typeparam name="TEnumerator">The underlying enumerator type.</typeparam>
/// <typeparam name="TPredicate">The predicate type tested against leading elements.</typeparam>
public struct SkipWhileEnumerator<T, TEnumerator, TPredicate> : IVeloEnumerator<T>
    where TEnumerator : struct, IVeloEnumerator<T>
    where TPredicate : struct, IPredicate<T>
{
    private TEnumerator _inner;
    private TPredicate _predicate;
    private bool _skipping;

    /// <inheritdoc />
    public T Current { get; private set; }

    internal SkipWhileEnumerator(TEnumerator inner, TPredicate predicate)
    {
        _inner = inner;
        _predicate = predicate;
        _skipping = true;
        Current = default!;
    }

    /// <inheritdoc />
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

    /// <inheritdoc />
    public void Dispose() => _inner.Dispose();
}
