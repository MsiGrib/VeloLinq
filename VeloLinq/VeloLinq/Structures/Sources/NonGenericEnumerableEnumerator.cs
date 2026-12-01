using System.Collections;
using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Sources;

public struct NonGenericEnumerableEnumerator : IVeloEnumerator<object?>
{
    private IEnumerator? _inner;

    public readonly object? Current => _inner!.Current;

    internal NonGenericEnumerableEnumerator(IEnumerator inner)
        => _inner = inner;

    public readonly bool MoveNext()
        => _inner!.MoveNext();

    public void Dispose()
    {
        (_inner as IDisposable)?.Dispose();
        _inner = null;
    }
}
