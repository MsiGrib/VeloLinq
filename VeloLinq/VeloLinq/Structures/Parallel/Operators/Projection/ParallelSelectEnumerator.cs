using System.Runtime.CompilerServices;
using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Parallel.Operators;

/// <summary>
/// Enumerates elements of an inner enumerator, transforming each element using a selector.
/// </summary>
/// <typeparam name="T">The type of elements in the inner enumerator.</typeparam>
/// <typeparam name="TResult">The type of elements yielded by the enumerator.</typeparam>
/// <typeparam name="TEnumerator">The type of the underlying enumerator.</typeparam>
/// <typeparam name="TSelector">The selector type applied to each element.</typeparam>
public struct ParallelSelectEnumerator<T, TResult, TEnumerator, TSelector> : IVeloEnumerator<TResult>
    where TEnumerator : struct, IVeloEnumerator<T>
    where TSelector : ISelector<T, TResult>
{
    private TEnumerator _inner;
    private TSelector _selector;
    private TResult _current;

    /// <inheritdoc />
    public readonly TResult Current
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _current;
    }

    internal ParallelSelectEnumerator(TEnumerator inner, TSelector selector)
    {
        _inner = inner;
        _selector = selector;
        _current = default!;
    }

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool MoveNext()
    {
        if (_inner.MoveNext())
        {
            _current = _selector.Invoke(_inner.Current);
            return true;
        }

        return false;
    }

    /// <inheritdoc />
    public void Dispose()
        => _inner.Dispose();
}
