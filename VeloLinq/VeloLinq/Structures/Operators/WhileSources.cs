using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

public readonly struct SkipWhileSource<T, TSource, TEnumerator, TPredicate>
    : IVeloSource<T, SkipWhileEnumerator<T, TEnumerator, TPredicate>>
    where TSource : struct, IVeloSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
    where TPredicate : struct, IPredicate<T>
{
    private readonly TSource _source;
    private readonly TPredicate _predicate;

    public SequenceInfo Info => _source.Info.AfterWhile();

    internal SkipWhileSource(TSource source, TPredicate predicate)
    {
        _source = source;
        _predicate = predicate;
    }

    public SkipWhileEnumerator<T, TEnumerator, TPredicate> GetEnumerator()
        => new(_source.GetEnumerator(), _predicate);

    public int Count()
    {
        SkipWhileEnumerator<T, TEnumerator, TPredicate> enumerator = GetEnumerator();
        return VeloTerminals.Count<T, SkipWhileEnumerator<T, TEnumerator, TPredicate>>(ref enumerator);
    }
}

public struct SkipWhileEnumerator<T, TEnumerator, TPredicate> : IVeloEnumerator<T>
    where TEnumerator : struct, IVeloEnumerator<T>
    where TPredicate : struct, IPredicate<T>
{
    private TEnumerator _inner;
    private TPredicate _predicate;
    private bool _skipping;

    public T Current { get; private set; }

    internal SkipWhileEnumerator(TEnumerator inner, TPredicate predicate)
    {
        _inner = inner;
        _predicate = predicate;
        _skipping = true;
        Current = default!;
    }

    public bool MoveNext()
    {
        while (_inner.MoveNext())
        {
            T candidate = _inner.Current;
            if (_skipping && _predicate.Invoke(candidate))
                continue;

            _skipping = false;
            Current = candidate;
            return true;
        }

        return false;
    }

    public void Dispose() => _inner.Dispose();
}

public readonly struct TakeWhileSource<T, TSource, TEnumerator, TPredicate>
    : IVeloSource<T, TakeWhileEnumerator<T, TEnumerator, TPredicate>>
    where TSource : struct, IVeloSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
    where TPredicate : struct, IPredicate<T>
{
    private readonly TSource _source;
    private readonly TPredicate _predicate;

    public SequenceInfo Info => _source.Info.AfterWhile();

    internal TakeWhileSource(TSource source, TPredicate predicate)
    {
        _source = source;
        _predicate = predicate;
    }

    public TakeWhileEnumerator<T, TEnumerator, TPredicate> GetEnumerator()
        => new(_source.GetEnumerator(), _predicate);

    public int Count()
    {
        TakeWhileEnumerator<T, TEnumerator, TPredicate> enumerator = GetEnumerator();
        return VeloTerminals.Count<T, TakeWhileEnumerator<T, TEnumerator, TPredicate>>(ref enumerator);
    }
}

public struct TakeWhileEnumerator<T, TEnumerator, TPredicate> : IVeloEnumerator<T>
    where TEnumerator : struct, IVeloEnumerator<T>
    where TPredicate : struct, IPredicate<T>
{
    private TEnumerator _inner;
    private TPredicate _predicate;
    private bool _finished;

    public T Current { get; private set; }

    internal TakeWhileEnumerator(TEnumerator inner, TPredicate predicate)
    {
        _inner = inner;
        _predicate = predicate;
        _finished = false;
        Current = default!;
    }

    public bool MoveNext()
    {
        if (_finished || !_inner.MoveNext())
            return false;

        T candidate = _inner.Current;
        if (!_predicate.Invoke(candidate))
        {
            _finished = true;
            return false;
        }

        Current = candidate;
        return true;
    }

    public void Dispose() => _inner.Dispose();
}
