using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

internal sealed class StableIndexComparer<T> : IComparer<IndexedValue<T>>
{
    private readonly IComparer<IndexedValue<T>> _inner;
    internal StableIndexComparer(IComparer<IndexedValue<T>> inner) => _inner = inner;

    public int Compare(IndexedValue<T> x, IndexedValue<T> y)
    {
        int result = _inner.Compare(x, y);
        return result != 0 ? result : x.Index.CompareTo(y.Index);
    }
}
