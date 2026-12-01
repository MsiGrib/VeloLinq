using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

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
