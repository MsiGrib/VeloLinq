using System.Collections;
using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Sources;

/// <summary>
/// Enumerates elements by wrapping a non-generic <see cref="IEnumerator"/>.
/// </summary>
public struct NonGenericEnumerableEnumerator : IVeloEnumerator<object?>
{
    private IEnumerator? _inner;

    /// <inheritdoc />
    public readonly object? Current => _inner!.Current;

    internal NonGenericEnumerableEnumerator(IEnumerator inner)
        => _inner = inner;

    /// <inheritdoc />
    public readonly bool MoveNext()
        => _inner!.MoveNext();

    /// <inheritdoc />
    public void Dispose()
    {
        (_inner as IDisposable)?.Dispose();
        _inner = null;
    }
}
