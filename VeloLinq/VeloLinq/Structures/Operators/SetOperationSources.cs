using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

public readonly struct ExceptSource<T, TSource, TEnumerator> : IVeloSource<T, ExceptEnumerator<T, TEnumerator>>
    where TSource : struct, IVeloSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;
    private readonly IEnumerable<T> _second;
    private readonly IEqualityComparer<T> _comparer;
    public SequenceInfo Info => _source.Info.AfterWhere();
    internal ExceptSource(TSource source, IEnumerable<T> second, IEqualityComparer<T>? comparer)
    {
        ArgumentNullException.ThrowIfNull(second);
        _source = source;
        _second = second;
        _comparer = comparer ?? EqualityComparer<T>.Default;
    }
    public ExceptEnumerator<T, TEnumerator> GetEnumerator() => new(_source.GetEnumerator(), _second, _comparer);
    public int Count()
    {
        var enumerator = GetEnumerator();
        return VeloTerminals.Count<T, ExceptEnumerator<T, TEnumerator>>(ref enumerator);
    }
}

public struct ExceptEnumerator<T, TEnumerator> : IVeloEnumerator<T>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private TEnumerator _inner;
    private readonly IEnumerable<T> _second;
    private readonly IEqualityComparer<T> _comparer;
    private HashSet<T>? _seen;
    public T Current { get; private set; }
    internal ExceptEnumerator(TEnumerator inner, IEnumerable<T> second, IEqualityComparer<T> comparer)
    {
        _inner = inner;
        _second = second;
        _comparer = comparer;
        _seen = null;
        Current = default!;
    }
    public bool MoveNext()
    {
        _seen ??= new HashSet<T>(_second, _comparer);
        while (_inner.MoveNext())
        {
            T candidate = _inner.Current;
            if (_seen.Add(candidate))
            {
                Current = candidate;
                return true;
            }
        }
        return false;
    }
    public void Dispose() => _inner.Dispose();
}

public readonly struct IntersectSource<T, TSource, TEnumerator> : IVeloSource<T, IntersectEnumerator<T, TEnumerator>>
    where TSource : struct, IVeloSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;
    private readonly IEnumerable<T> _second;
    private readonly IEqualityComparer<T> _comparer;
    public SequenceInfo Info => _source.Info.AfterWhere();
    internal IntersectSource(TSource source, IEnumerable<T> second, IEqualityComparer<T>? comparer)
    {
        ArgumentNullException.ThrowIfNull(second);
        _source = source;
        _second = second;
        _comparer = comparer ?? EqualityComparer<T>.Default;
    }
    public IntersectEnumerator<T, TEnumerator> GetEnumerator() => new(_source.GetEnumerator(), _second, _comparer);
    public int Count()
    {
        var enumerator = GetEnumerator();
        return VeloTerminals.Count<T, IntersectEnumerator<T, TEnumerator>>(ref enumerator);
    }
}

public struct IntersectEnumerator<T, TEnumerator> : IVeloEnumerator<T>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private TEnumerator _inner;
    private readonly IEnumerable<T> _second;
    private readonly IEqualityComparer<T> _comparer;
    private HashSet<T>? _remaining;
    public T Current { get; private set; }
    internal IntersectEnumerator(TEnumerator inner, IEnumerable<T> second, IEqualityComparer<T> comparer)
    {
        _inner = inner;
        _second = second;
        _comparer = comparer;
        _remaining = null;
        Current = default!;
    }
    public bool MoveNext()
    {
        _remaining ??= new HashSet<T>(_second, _comparer);
        while (_inner.MoveNext())
        {
            T candidate = _inner.Current;
            if (_remaining.Remove(candidate))
            {
                Current = candidate;
                return true;
            }
        }
        return false;
    }
    public void Dispose() => _inner.Dispose();
}
