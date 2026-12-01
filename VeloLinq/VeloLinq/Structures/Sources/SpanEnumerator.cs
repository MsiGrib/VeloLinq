using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Sources;

public ref struct SpanEnumerator<T> : IVeloEnumerator<T>
{
    private readonly ReadOnlySpan<T> _span;
    private int _index;

    public readonly T Current => _span[_index];

    internal SpanEnumerator(ReadOnlySpan<T> span)
    {
        _span = span;
        _index = -1;
    }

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

    public readonly void Dispose() { }
}
