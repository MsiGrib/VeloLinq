using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

/// <summary>
/// Enumerates an inner sequence, or yields a single default value if the inner sequence is empty.
/// </summary>
/// <typeparam name="T">The type of elements in the sequence.</typeparam>
/// <typeparam name="TEnumerator">The underlying enumerator type.</typeparam>
public struct DefaultIfEmptyEnumerator<T, TEnumerator> : IVeloEnumerator<T>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private TEnumerator _inner;
    private readonly T _defaultValue;
    private bool _hasAny;
    private bool _emittedDefault;
    private bool _started;

    /// <inheritdoc />
    public T Current { get; private set; }

    internal DefaultIfEmptyEnumerator(TEnumerator inner, T defaultValue)
    {
        _inner = inner;
        _defaultValue = defaultValue;
        _hasAny = false;
        _emittedDefault = false;
        _started = false;
        Current = default!;
    }

    /// <inheritdoc />
    public bool MoveNext()
    {
        if (_inner.MoveNext())
        {
            _hasAny = true;
            _started = true;
            Current = _inner.Current;
            return true;
        }

        if (!_started)
        {
            _started = true;
            if (!_hasAny && !_emittedDefault)
            {
                _emittedDefault = true;
                Current = _defaultValue;
                return true;
            }
        }

        return false;
    }

    /// <inheritdoc />
    public void Dispose() => _inner.Dispose();
}
