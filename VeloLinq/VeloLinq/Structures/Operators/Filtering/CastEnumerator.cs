using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

/// <summary>
/// Enumerates elements of an inner sequence after casting each element to <typeparamref name="TResult"/>.
/// </summary>
/// <typeparam name="TSourceItem">The element type of the source sequence.</typeparam>
/// <typeparam name="TResult">The target element type to cast to.</typeparam>
/// <typeparam name="TEnumerator">The underlying enumerator type.</typeparam>
public struct CastEnumerator<TSourceItem, TResult, TEnumerator> : IVeloEnumerator<TResult>
    where TEnumerator : struct, IVeloEnumerator<TSourceItem>
{
    private TEnumerator _inner;
    /// <inheritdoc />
    public TResult Current { get; private set; }
    internal CastEnumerator(TEnumerator inner) { _inner = inner; Current = default!; }
    /// <inheritdoc />
    public bool MoveNext()
    {
        if (!_inner.MoveNext())
            return false;
        Current = (TResult)(object?)_inner.Current!;
        return true;
    }
    /// <inheritdoc />
    public void Dispose() => _inner.Dispose();
}
