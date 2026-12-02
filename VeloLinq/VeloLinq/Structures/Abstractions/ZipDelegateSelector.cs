using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Abstractions;

/// <summary>
/// Wraps a binary result selector delegate used by <c>Zip</c> into an <see cref="ISelector{T, TResult}"/> over value tuples.
/// </summary>
/// <typeparam name="TFirst">The element type of the first sequence.</typeparam>
/// <typeparam name="TSecond">The element type of the second sequence.</typeparam>
/// <typeparam name="TResult">The type of the combined result.</typeparam>
public readonly struct ZipDelegateSelector<TFirst, TSecond, TResult>
    : ISelector<(TFirst First, TSecond Second), TResult>
{
    private readonly Func<TFirst, TSecond, TResult> _selector;

    /// <summary>
    /// Initializes a new instance of the <see cref="ZipDelegateSelector{TFirst, TSecond, TResult}"/> struct.
    /// </summary>
    /// <param name="selector">The delegate that combines corresponding elements from both sequences.</param>
    /// <exception cref="ArgumentNullException"><paramref name="selector"/> is <see langword="null"/>.</exception>
    public ZipDelegateSelector(Func<TFirst, TSecond, TResult> selector)
    {
        ArgumentNullException.ThrowIfNull(selector);
        _selector = selector;
    }

    /// <inheritdoc />
    public TResult Invoke((TFirst First, TSecond Second) pair)
        => _selector(pair.First, pair.Second);
}
