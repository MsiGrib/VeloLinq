using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Operators;

/// <summary>
/// Enumerates up to a specified number of leading elements from an inner sequence.
/// </summary>
/// <typeparam name="T">The type of elements in the sequence.</typeparam>
/// <typeparam name="TEnumerator">The underlying enumerator type.</typeparam>
public struct TakeEnumerator<T, TEnumerator> : IVeloEnumerator<T>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private TEnumerator _inner;
    private int _remaining;
    private bool _finished;

    /// <inheritdoc />
    public T Current => _inner.Current;

    internal TakeEnumerator(TEnumerator inner, int count)
    {
        _inner = inner;
        _remaining = count;
        _finished = count == 0;
    }

    /// <inheritdoc />
    public bool MoveNext()
    {
        if (_finished || _remaining == 0)
            return false;

        if (!_inner.MoveNext())
        {
            _finished = true;
            return false;
        }

        _remaining--;
        return true;
    }

    /// <inheritdoc />
    public void Dispose() => _inner.Dispose();
}
