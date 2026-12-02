using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Operators;

/// <summary>
/// Enumerates elements of a span-compatible sequence after bypassing a specified number of leading elements.
/// </summary>
/// <typeparam name="T">The type of elements in the sequence.</typeparam>
/// <typeparam name="TEnumerator">The underlying enumerator type.</typeparam>
public ref struct SpanSkipEnumerator<T, TEnumerator> : IVeloEnumerator<T>
    where TEnumerator : IVeloEnumerator<T>, allows ref struct
{
    private TEnumerator _inner;
    private int _remaining;
    private bool _skipped;

    /// <inheritdoc />
    public T Current => _inner.Current;

    internal SpanSkipEnumerator(TEnumerator inner, int count)
    {
        _inner = inner;
        _remaining = count;
        _skipped = false;
    }

    /// <inheritdoc />
    public bool MoveNext()
    {
        if (!_skipped)
        {
            while (_remaining > 0 && _inner.MoveNext())
                _remaining--;

            _skipped = true;
        }

        return _inner.MoveNext();
    }

    /// <inheritdoc />
    public void Dispose() => _inner.Dispose();
}
