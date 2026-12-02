using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Operators;

/// <summary>
/// Enumerates elements of an inner sequence after bypassing a specified number of leading elements.
/// </summary>
/// <typeparam name="T">The type of elements in the sequence.</typeparam>
/// <typeparam name="TEnumerator">The underlying enumerator type.</typeparam>
public struct SkipEnumerator<T, TEnumerator> : IVeloEnumerator<T>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private TEnumerator _inner;
    private int _remaining;
    private bool _skipped;

    /// <inheritdoc />
    public T Current => _inner.Current;

    internal SkipEnumerator(TEnumerator inner, int count)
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
