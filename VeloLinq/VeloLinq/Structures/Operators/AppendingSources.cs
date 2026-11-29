using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

public readonly struct AppendSource<T, TSource, TEnumerator> : IVeloSource<T, AppendEnumerator<T, TEnumerator>>
    where TSource : struct, IVeloSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;
    private readonly T _value;

    public SequenceInfo Info => _source.Info.AfterAppend();

    internal AppendSource(TSource source, T value)
    {
        _source = source;
        _value = value;
    }

    public AppendEnumerator<T, TEnumerator> GetEnumerator() => new(_source.GetEnumerator(), _value);

    public int Count()
    {
        if (Info.ExactCount is int exact)
            return exact;
        AppendEnumerator<T, TEnumerator> enumerator = GetEnumerator();
        return VeloTerminals.Count<T, AppendEnumerator<T, TEnumerator>>(ref enumerator);
    }
}

public struct AppendEnumerator<T, TEnumerator> : IVeloEnumerator<T>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private TEnumerator _inner;
    private readonly T _value;
    private bool _appended;

    public T Current { get; private set; }

    internal AppendEnumerator(TEnumerator inner, T value)
    {
        _inner = inner;
        _value = value;
        _appended = false;
        Current = default!;
    }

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

    public void Dispose() => _inner.Dispose();
}

public readonly struct PrependSource<T, TSource, TEnumerator> : IVeloSource<T, PrependEnumerator<T, TEnumerator>>
    where TSource : struct, IVeloSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;
    private readonly T _value;

    public SequenceInfo Info => _source.Info.AfterAppend();

    internal PrependSource(TSource source, T value)
    {
        _source = source;
        _value = value;
    }

    public PrependEnumerator<T, TEnumerator> GetEnumerator() => new(_source.GetEnumerator(), _value);

    public int Count()
    {
        if (Info.ExactCount is int exact)
            return exact;
        PrependEnumerator<T, TEnumerator> enumerator = GetEnumerator();
        return VeloTerminals.Count<T, PrependEnumerator<T, TEnumerator>>(ref enumerator);
    }
}

public struct PrependEnumerator<T, TEnumerator> : IVeloEnumerator<T>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private TEnumerator _inner;
    private readonly T _value;
    private bool _prepended;

    public T Current { get; private set; }

    internal PrependEnumerator(TEnumerator inner, T value)
    {
        _inner = inner;
        _value = value;
        _prepended = false;
        Current = default!;
    }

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

    public void Dispose() => _inner.Dispose();
}
