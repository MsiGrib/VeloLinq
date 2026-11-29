using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

public readonly struct ExceptBySource<T, TKey, TSource, TEnumerator>
    : IVeloSource<T, ExceptByEnumerator<T, TKey, TEnumerator>>
    where TSource : struct, IVeloSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;
    private readonly IEnumerable<TKey> _second;
    private readonly Func<T, TKey> _keySelector;
    private readonly IEqualityComparer<TKey>? _comparer;

    public SequenceInfo Info => _source.Info.AfterWhere();

    internal ExceptBySource(
        TSource source,
        IEnumerable<TKey> second,
        Func<T, TKey> keySelector,
        IEqualityComparer<TKey>? comparer)
    {
        ArgumentNullException.ThrowIfNull(second);
        ArgumentNullException.ThrowIfNull(keySelector);
        _source = source;
        _second = second;
        _keySelector = keySelector;
        _comparer = comparer;
    }

    public ExceptByEnumerator<T, TKey, TEnumerator> GetEnumerator()
        => new(_source.GetEnumerator(), _second, _keySelector, _comparer);

    public int Count()
    {
        var enumerator = GetEnumerator();
        return VeloTerminals.Count<T, ExceptByEnumerator<T, TKey, TEnumerator>>(ref enumerator);
    }
}

public struct ExceptByEnumerator<T, TKey, TEnumerator> : IVeloEnumerator<T>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private TEnumerator _inner;
    private readonly IEnumerable<TKey> _second;
    private readonly Func<T, TKey> _keySelector;
    private readonly IEqualityComparer<TKey>? _comparer;
    private HashSet<TKey>? _seen;

    public T Current { get; private set; }

    internal ExceptByEnumerator(
        TEnumerator inner,
        IEnumerable<TKey> second,
        Func<T, TKey> keySelector,
        IEqualityComparer<TKey>? comparer)
    {
        _inner = inner;
        _second = second;
        _keySelector = keySelector;
        _comparer = comparer;
        _seen = null;
        Current = default!;
    }

    public bool MoveNext()
    {
        _seen ??= new HashSet<TKey>(_second, _comparer);
        while (_inner.MoveNext())
        {
            T item = _inner.Current;
            if (_seen.Add(_keySelector(item)))
            {
                Current = item;
                return true;
            }
        }
        return false;
    }

    public void Dispose() => _inner.Dispose();
}

public readonly struct IntersectBySource<T, TKey, TSource, TEnumerator>
    : IVeloSource<T, IntersectByEnumerator<T, TKey, TEnumerator>>
    where TSource : struct, IVeloSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;
    private readonly IEnumerable<TKey> _second;
    private readonly Func<T, TKey> _keySelector;
    private readonly IEqualityComparer<TKey>? _comparer;

    public SequenceInfo Info => _source.Info.AfterWhere();

    internal IntersectBySource(
        TSource source,
        IEnumerable<TKey> second,
        Func<T, TKey> keySelector,
        IEqualityComparer<TKey>? comparer)
    {
        ArgumentNullException.ThrowIfNull(second);
        ArgumentNullException.ThrowIfNull(keySelector);
        _source = source;
        _second = second;
        _keySelector = keySelector;
        _comparer = comparer;
    }

    public IntersectByEnumerator<T, TKey, TEnumerator> GetEnumerator()
        => new(_source.GetEnumerator(), _second, _keySelector, _comparer);

    public int Count()
    {
        var enumerator = GetEnumerator();
        return VeloTerminals.Count<T, IntersectByEnumerator<T, TKey, TEnumerator>>(ref enumerator);
    }
}

public struct IntersectByEnumerator<T, TKey, TEnumerator> : IVeloEnumerator<T>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private TEnumerator _inner;
    private readonly IEnumerable<TKey> _second;
    private readonly Func<T, TKey> _keySelector;
    private readonly IEqualityComparer<TKey>? _comparer;
    private HashSet<TKey>? _remaining;

    public T Current { get; private set; }

    internal IntersectByEnumerator(
        TEnumerator inner,
        IEnumerable<TKey> second,
        Func<T, TKey> keySelector,
        IEqualityComparer<TKey>? comparer)
    {
        _inner = inner;
        _second = second;
        _keySelector = keySelector;
        _comparer = comparer;
        _remaining = null;
        Current = default!;
    }

    public bool MoveNext()
    {
        _remaining ??= new HashSet<TKey>(_second, _comparer);
        while (_inner.MoveNext())
        {
            T item = _inner.Current;
            if (_remaining.Remove(_keySelector(item)))
            {
                Current = item;
                return true;
            }
        }
        return false;
    }

    public void Dispose() => _inner.Dispose();
}
