using System.Runtime.CompilerServices;
using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Parallel.Operators;

/// <summary>
/// Enumerates elements of an inner enumerator, casting each element to <typeparamref name="TResult"/>.
/// </summary>
/// <typeparam name="T">The type of elements in the inner enumerator.</typeparam>
/// <typeparam name="TResult">The target type to cast elements to.</typeparam>
/// <typeparam name="TEnumerator">The type of the underlying enumerator.</typeparam>
public struct ParallelCastEnumerator<T, TResult, TEnumerator> : IVeloEnumerator<TResult>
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

    internal ParallelCastEnumerator(TEnumerator inner)
    {
        _inner = inner;
        _current = default!;
    }

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool MoveNext()
    {
        if (!_inner.MoveNext())
            return false;

        object? boxed = _inner.Current;
        _current = (TResult)boxed!;
        return true;
    }

    /// <inheritdoc />
    public void Dispose()
        => _inner.Dispose();
}
