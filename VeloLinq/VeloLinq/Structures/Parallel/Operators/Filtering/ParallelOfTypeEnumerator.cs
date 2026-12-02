using System.Runtime.CompilerServices;
using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Parallel.Operators;

/// <summary>
/// Enumerates elements of an inner enumerator that are assignable to <typeparamref name="TResult"/>.
/// </summary>
/// <typeparam name="T">The type of elements in the inner enumerator.</typeparam>
/// <typeparam name="TResult">The target type to filter elements by.</typeparam>
/// <typeparam name="TEnumerator">The type of the underlying enumerator.</typeparam>
public struct ParallelOfTypeEnumerator<T, TResult, TEnumerator> : IVeloEnumerator<TResult>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private TEnumerator _inner;
    private TResult _current;

    /// <inheritdoc />
    public readonly TResult Current
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _current;
    }

    internal ParallelOfTypeEnumerator(TEnumerator inner)
    {
        _inner = inner;
        _current = default!;
    }

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool MoveNext()
    {
        while (_inner.MoveNext())
        {
            if (_inner.Current is TResult match)
            {
                _current = match;
                return true;
            }
        }

        return false;
    }

    /// <inheritdoc />
    public void Dispose()
        => _inner.Dispose();
}
