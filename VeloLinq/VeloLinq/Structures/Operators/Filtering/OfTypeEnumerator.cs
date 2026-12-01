using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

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
