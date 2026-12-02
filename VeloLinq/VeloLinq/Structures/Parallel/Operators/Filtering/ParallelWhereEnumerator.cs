using System.Runtime.CompilerServices;
using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Parallel.Operators;

/// <summary>
/// Enumerates elements of an inner enumerator that satisfy a value-type predicate.
/// </summary>
/// <typeparam name="T">The type of elements yielded by the enumerator.</typeparam>
/// <typeparam name="TEnumerator">The type of the underlying enumerator.</typeparam>
/// <typeparam name="TPredicate">The value-type predicate applied to filter elements.</typeparam>
public struct ParallelWhereEnumerator<T, TEnumerator, TPredicate> : IVeloEnumerator<T>
    where TEnumerator : struct, IVeloEnumerator<T>
    where TPredicate : struct, IPredicate<T>
{
    private TEnumerator _inner;
    private TPredicate _predicate;
    private T _current;

    /// <inheritdoc />
    public readonly T Current
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _current;
    }

    internal ParallelWhereEnumerator(TEnumerator inner, TPredicate predicate)
    {
        _inner = inner;
        _predicate = predicate;
        _current = default!;
    }

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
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
