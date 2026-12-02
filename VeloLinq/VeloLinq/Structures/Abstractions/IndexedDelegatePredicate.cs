using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Abstractions;

/// <summary>
/// Wraps an indexed predicate delegate (<see cref="Func{T1, T2, TResult}"/>) as an <see cref="IPredicate{T}"/> struct adapter.
/// </summary>
/// <typeparam name="T">The type of the element to test.</typeparam>
public struct IndexedDelegatePredicate<T> : IPredicate<T>
{
    private readonly Func<T, int, bool> _predicate;
    private int _index;

    /// <summary>
    /// Initializes a new instance of the <see cref="IndexedDelegatePredicate{T}"/> struct.
    /// </summary>
    /// <param name="predicate">The indexed predicate delegate receiving each element and its zero-based index.</param>
    /// <exception cref="ArgumentNullException"><paramref name="predicate"/> is <see langword="null"/>.</exception>
    public IndexedDelegatePredicate(Func<T, int, bool> predicate)
    {
        ArgumentNullException.ThrowIfNull(predicate);
        _predicate = predicate;
        _index = 0;
    }

    /// <inheritdoc />
    public bool Invoke(T value)
    {
        int index = _index;
        _index = checked(_index + 1);

        return _predicate(value, index);
    }
}
