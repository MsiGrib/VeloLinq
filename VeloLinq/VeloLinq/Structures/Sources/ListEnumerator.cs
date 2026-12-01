using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Sources;

public struct ListEnumerator<T> : IVeloEnumerator<T>
{
    private List<T>.Enumerator _inner;

    public T Current => _inner.Current;

    internal ListEnumerator(List<T>.Enumerator inner)
        => _inner = inner;

    public bool MoveNext()
        => _inner.MoveNext();

    public void Dispose()
        => _inner.Dispose();
}
