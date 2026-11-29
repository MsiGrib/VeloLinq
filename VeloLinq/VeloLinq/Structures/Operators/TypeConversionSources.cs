using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

public readonly struct OfTypeSource<TSourceItem, TResult, TSource, TEnumerator>
    : IVeloSource<TResult, OfTypeEnumerator<TSourceItem, TResult, TEnumerator>>
    where TSource : struct, IVeloSource<TSourceItem, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<TSourceItem>
{
    private readonly TSource _source;
    public SequenceInfo Info => _source.Info.AfterWhere();
    internal OfTypeSource(TSource source) => _source = source;
    public OfTypeEnumerator<TSourceItem, TResult, TEnumerator> GetEnumerator() => new(_source.GetEnumerator());
    public int Count()
    {
        var enumerator = GetEnumerator();
        return VeloTerminals.Count<TResult, OfTypeEnumerator<TSourceItem, TResult, TEnumerator>>(ref enumerator);
    }
}

public struct OfTypeEnumerator<TSourceItem, TResult, TEnumerator> : IVeloEnumerator<TResult>
    where TEnumerator : struct, IVeloEnumerator<TSourceItem>
{
    private TEnumerator _inner;
    public TResult Current { get; private set; }
    internal OfTypeEnumerator(TEnumerator inner) { _inner = inner; Current = default!; }
    public bool MoveNext()
    {
        while (_inner.MoveNext())
        {
            if (_inner.Current is TResult value)
            {
                Current = value;
                return true;
            }
        }
        return false;
    }
    public void Dispose() => _inner.Dispose();
}

public readonly struct CastSource<TSourceItem, TResult, TSource, TEnumerator>
    : IVeloSource<TResult, CastEnumerator<TSourceItem, TResult, TEnumerator>>
    where TSource : struct, IVeloSource<TSourceItem, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<TSourceItem>
{
    private readonly TSource _source;
    public SequenceInfo Info => _source.Info.AfterSelect();
    internal CastSource(TSource source) => _source = source;
    public CastEnumerator<TSourceItem, TResult, TEnumerator> GetEnumerator() => new(_source.GetEnumerator());
    public int Count() => _source.Count();
}

public struct CastEnumerator<TSourceItem, TResult, TEnumerator> : IVeloEnumerator<TResult>
    where TEnumerator : struct, IVeloEnumerator<TSourceItem>
{
    private TEnumerator _inner;
    public TResult Current { get; private set; }
    internal CastEnumerator(TEnumerator inner) { _inner = inner; Current = default!; }
    public bool MoveNext()
    {
        if (!_inner.MoveNext())
            return false;
        Current = (TResult)(object?)_inner.Current!;
        return true;
    }
    public void Dispose() => _inner.Dispose();
}
