using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Sources;

/// <summary>
/// Enumerates elements by wrapping a standard <see cref="IEnumerator{T}"/>.
/// </summary>
/// <typeparam name="T">The type of elements yielded by the enumerator.</typeparam>
public struct EnumerableEnumerator<T> : IVeloEnumerator<T>
{
    private IEnumerator<T>? _inner;

    /// <inheritdoc />
    public readonly T Current => _inner!.Current;

    internal EnumerableEnumerator(IEnumerator<T> inner)
        => _inner = inner;

    /// <inheritdoc />
    public readonly bool MoveNext()
        => _inner!.MoveNext();

    /// <inheritdoc />
    public void Dispose()
    {
        _inner?.Dispose();
        _inner = null;
    }
}
