using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

public readonly struct DefaultIfEmptySource<T, TSource, TEnumerator>
    : IVeloSource<T, DefaultIfEmptyEnumerator<T, TEnumerator>>
    where TSource : struct, IVeloSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;
    private readonly T _defaultValue;

    public SequenceInfo Info => _source.Info.AfterDefaultIfEmpty();

    internal DefaultIfEmptySource(TSource source, T defaultValue)
    {
        _source = source;
        _defaultValue = defaultValue;
    }

    public DefaultIfEmptyEnumerator<T, TEnumerator> GetEnumerator()
        => new(_source.GetEnumerator(), _defaultValue);

    public int Count()
    {
        if (Info.ExactCount is int exact)
            return exact;
        DefaultIfEmptyEnumerator<T, TEnumerator> enumerator = GetEnumerator();
        return VeloTerminals.Count<T, DefaultIfEmptyEnumerator<T, TEnumerator>>(ref enumerator);
    }
}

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
