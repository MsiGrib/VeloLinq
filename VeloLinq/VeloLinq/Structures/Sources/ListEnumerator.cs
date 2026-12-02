using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Sources;

/// <summary>
/// Enumerates the elements of a <see cref="List{T}"/> using its value-type enumerator.
/// </summary>
/// <typeparam name="T">The type of elements in the list.</typeparam>
public struct ListEnumerator<T> : IVeloEnumerator<T>
{
    private List<T>.Enumerator _inner;

    /// <inheritdoc />
    public T Current => _inner.Current;

    internal ListEnumerator(List<T>.Enumerator inner)
        => _inner = inner;

    /// <inheritdoc />
    public bool MoveNext()
        => _inner.MoveNext();

    /// <inheritdoc />
    public void Dispose()
        => _inner.Dispose();
}
