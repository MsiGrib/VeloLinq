using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Operators;

/// <summary>
/// Enumerates elements of a span-compatible sequence after projecting each element using a selector.
/// </summary>
/// <typeparam name="T">The element type of the source sequence.</typeparam>
/// <typeparam name="TResult">The type of the projected result elements.</typeparam>
/// <typeparam name="TEnumerator">The underlying enumerator type.</typeparam>
/// <typeparam name="TSelector">The selector type applied to each element.</typeparam>
public ref struct SpanSelectEnumerator<T, TResult, TEnumerator, TSelector>
    : IVeloEnumerator<TResult>
    where TEnumerator : IVeloEnumerator<T>, allows ref struct
    where TSelector : ISelector<T, TResult>
{
    private TEnumerator _inner;
    private TSelector _selector;
    private TResult _current;

    /// <inheritdoc />
    public readonly TResult Current => _current;

    internal SpanSelectEnumerator(TEnumerator inner, TSelector selector)
    {
        _inner = inner;
        _selector = selector;
        _current = default!;
    }

    /// <inheritdoc />
    public bool MoveNext()
    {
        if (!_inner.MoveNext())
            return false;

        _current = _selector.Invoke(_inner.Current);
        return true;
    }

    /// <inheritdoc />
    public void Dispose()
        => _inner.Dispose();
}
