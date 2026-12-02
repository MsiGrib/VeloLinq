using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

/// <summary>
/// Enumerates elements of an inner sequence that are assignable to <typeparamref name="TResult"/>.
/// </summary>
/// <typeparam name="TSourceItem">The element type of the source sequence.</typeparam>
/// <typeparam name="TResult">The target element type to filter by.</typeparam>
/// <typeparam name="TEnumerator">The underlying enumerator type.</typeparam>
public struct OfTypeEnumerator<TSourceItem, TResult, TEnumerator> : IVeloEnumerator<TResult>
    where TEnumerator : struct, IVeloEnumerator<TSourceItem>
{
    private TEnumerator _inner;
    /// <inheritdoc />
    public TResult Current { get; private set; }
    internal OfTypeEnumerator(TEnumerator inner) { _inner = inner; Current = default!; }
    /// <inheritdoc />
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
    /// <inheritdoc />
    public void Dispose() => _inner.Dispose();
}
