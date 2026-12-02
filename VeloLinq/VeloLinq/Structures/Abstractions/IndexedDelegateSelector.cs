using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Abstractions;

/// <summary>
/// Wraps an indexed selector delegate (<see cref="Func{T1, T2, TResult}"/>) as an <see cref="ISelector{T, TResult}"/> struct adapter.
/// </summary>
/// <typeparam name="T">The type of the input element.</typeparam>
/// <typeparam name="TResult">The type of the projected result.</typeparam>
public struct IndexedDelegateSelector<T, TResult> : ISelector<T, TResult>
{
    private readonly Func<T, int, TResult> _selector;
    private int _index;

    /// <summary>
    /// Initializes a new instance of the <see cref="IndexedDelegateSelector{T, TResult}"/> struct.
    /// </summary>
    /// <param name="selector">The indexed transform delegate receiving each element and its zero-based index.</param>
    /// <exception cref="ArgumentNullException"><paramref name="selector"/> is <see langword="null"/>.</exception>
    public IndexedDelegateSelector(Func<T, int, TResult> selector)
    {
        ArgumentNullException.ThrowIfNull(selector);
        _selector = selector;
        _index = 0;
    }

    /// <inheritdoc />
    public TResult Invoke(T value)
    {
        int index = _index;
        _index = checked(_index + 1);

        return _selector(value, index);
    }
}
