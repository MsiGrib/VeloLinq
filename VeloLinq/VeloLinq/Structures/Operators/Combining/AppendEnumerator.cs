using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

/// <summary>
/// Enumerates an inner sequence followed by a single appended element.
/// </summary>
/// <typeparam name="T">The type of elements in the sequence.</typeparam>
/// <typeparam name="TEnumerator">The underlying enumerator type.</typeparam>
public struct AppendEnumerator<T, TEnumerator> : IVeloEnumerator<T>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private TEnumerator _inner;
    private readonly T _value;
    private bool _appended;

    /// <inheritdoc />
    public T Current { get; private set; }

    internal AppendEnumerator(TEnumerator inner, T value)
    {
        _inner = inner;
        _value = value;
        _appended = false;
        Current = default!;
    }

    /// <inheritdoc />
    public bool MoveNext()
    {
        if (_inner.MoveNext())
        {
            Current = _inner.Current;
            return true;
        }

        if (_appended)
            return false;

        _appended = true;
        Current = _value;
        return true;
    }

    /// <inheritdoc />
    public void Dispose() => _inner.Dispose();
}
