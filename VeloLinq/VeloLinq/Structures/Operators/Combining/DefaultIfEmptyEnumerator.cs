using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

public struct DefaultIfEmptyEnumerator<T, TEnumerator> : IVeloEnumerator<T>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private TEnumerator _inner;
    private readonly T _defaultValue;
    private bool _hasAny;
    private bool _emittedDefault;
    private bool _started;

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

    public void Dispose() => _inner.Dispose();
}
