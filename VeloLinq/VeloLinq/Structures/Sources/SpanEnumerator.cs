using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Sources;

/// <summary>
/// Enumerates the elements of a <see cref="ReadOnlySpan{T}"/>.
/// </summary>
/// <typeparam name="T">The type of elements in the span.</typeparam>
public ref struct SpanEnumerator<T> : IVeloEnumerator<T>
{
    private readonly ReadOnlySpan<T> _span;
    private int _index;

    /// <inheritdoc />
    public readonly T Current => _span[_index];

    internal SpanEnumerator(ReadOnlySpan<T> span)
    {
        _span = span;
        _index = -1;
    }

    /// <inheritdoc />
    public bool MoveNext()
    {
        int next = _index + 1;

        if (next < _span.Length)
        {
            _index = next;

            return true;
        }

        _index = _span.Length;

        return false;
    }

    /// <inheritdoc />
    public readonly void Dispose() { }
}
