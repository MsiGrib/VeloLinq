using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Sources;

public struct EnumerableEnumerator<T> : IVeloEnumerator<T>
{
    private IEnumerator<T>? _inner;

    public readonly T Current => _inner!.Current;

    internal EnumerableEnumerator(IEnumerator<T> inner)
        => _inner = inner;

    public readonly bool MoveNext()
        => _inner!.MoveNext();

    public void Dispose()
    {
        _inner?.Dispose();
        _inner = null;
    }
}
