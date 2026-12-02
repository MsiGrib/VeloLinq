using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Abstractions;

/// <summary>
/// Wraps a <see cref="Func{T, TResult}"/> delegate as an <see cref="ISelector{T, TResult}"/> struct adapter.
/// </summary>
/// <typeparam name="T">The type of the input element.</typeparam>
/// <typeparam name="TResult">The type of the projected result.</typeparam>
public readonly struct DelegateSelector<T, TResult> : ISelector<T, TResult>
{
    private readonly Func<T, TResult> _selector;

    /// <summary>
    /// Initializes a new instance of the <see cref="DelegateSelector{T, TResult}"/> struct.
    /// </summary>
    /// <param name="selector">The delegate used to transform each element.</param>
    /// <exception cref="ArgumentNullException"><paramref name="selector"/> is <see langword="null"/>.</exception>
    public DelegateSelector(Func<T, TResult> selector)
    {
        ArgumentNullException.ThrowIfNull(selector);

        _selector = selector;
    }

    /// <inheritdoc />
    public TResult Invoke(T value)
        => _selector(value);
}
