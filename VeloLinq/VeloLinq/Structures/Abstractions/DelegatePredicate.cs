using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Abstractions;

/// <summary>
/// Wraps a <see cref="Func{T, TResult}"/> delegate as an <see cref="IPredicate{T}"/> struct adapter.
/// </summary>
/// <typeparam name="T">The type of the element to test.</typeparam>
public readonly struct DelegatePredicate<T> : IPredicate<T>
{
    private readonly Func<T, bool> _predicate;

    /// <summary>
    /// Initializes a new instance of the <see cref="DelegatePredicate{T}"/> struct.
    /// </summary>
    /// <param name="predicate">The delegate used to test each element.</param>
    /// <exception cref="ArgumentNullException"><paramref name="predicate"/> is <see langword="null"/>.</exception>
    public DelegatePredicate(Func<T, bool> predicate)
    {
        ArgumentNullException.ThrowIfNull(predicate);

        _predicate = predicate;
    }

    /// <inheritdoc />
    public bool Invoke(T value)
        => _predicate(value);
}
