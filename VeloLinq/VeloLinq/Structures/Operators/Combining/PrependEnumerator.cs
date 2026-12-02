using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

/// <summary>
/// Enumerates a single prepended element followed by the elements of an inner sequence.
/// </summary>
/// <typeparam name="T">The type of elements in the sequence.</typeparam>
/// <typeparam name="TEnumerator">The underlying enumerator type.</typeparam>
public struct PrependEnumerator<T, TEnumerator> : IVeloEnumerator<T>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private TEnumerator _inner;
    private readonly T _value;
    private bool _prepended;

    /// <inheritdoc />
    public T Current { get; private set; }

    internal PrependEnumerator(TEnumerator inner, T value)
    {
        _inner = inner;
        _value = value;
        _prepended = false;
        Current = default!;
    }

    /// <inheritdoc />
    public bool MoveNext()
    {
        if (!_prepended)
        {
            _prepended = true;
            Current = _value;
            return true;
        }

        if (!_inner.MoveNext())
            return false;

        Current = _inner.Current;
        return true;
    }

    /// <inheritdoc />
    public void Dispose() => _inner.Dispose();
}
