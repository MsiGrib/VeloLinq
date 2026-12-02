using VeloLinq.Interfaces;
using VeloLinq.Structures.Parallel.Operators;

namespace VeloLinq.Structures.Parallel.Abstractions;

public readonly partial struct VeloParallelSequence<T, TSource, TEnumerator>
    where TSource : struct, IVeloParallelSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    /// <summary>
    /// Casts each element of the parallel sequence to the specified type <typeparamref name="TResult"/>.
    /// </summary>
    /// <typeparam name="TResult">The target type to cast each element to.</typeparam>
    /// <returns>A <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> whose elements are cast to <typeparamref name="TResult"/>.</returns>
    /// <exception cref="InvalidCastException">An element in the sequence cannot be cast to <typeparamref name="TResult"/>.</exception>
    /// <example>
    /// <code>
    /// object[] boxed = [1, 2, 3];
    /// int[] ints = boxed.AsVeloParallel().AsOrdered().Cast&lt;int&gt;().ToArray();
    /// </code>
    /// </example>
    public VeloParallelSequence<TResult,
        ParallelCastSource<T, TResult, TSource, TEnumerator>,
        ParallelCastEnumerator<T, TResult, TEnumerator>> Cast<TResult>()
        => new(new ParallelCastSource<T, TResult, TSource, TEnumerator>(_source), _options);

    /// <summary>
    /// Filters the elements of the parallel sequence based on a specified type <typeparamref name="TResult"/>.
    /// </summary>
    /// <typeparam name="TResult">The type to filter the elements of the parallel sequence on.</typeparam>
    /// <returns>A <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> containing only elements of type <typeparamref name="TResult"/>.</returns>
    /// <example>
    /// <code>
    /// object[] mixed = [1, "a", 2, "b"];
    /// int[] ints = mixed.AsVeloParallel().AsOrdered().OfType&lt;int&gt;().ToArray(); // [1, 2]
    /// </code>
    /// </example>
    public VeloParallelSequence<TResult,
        ParallelOfTypeSource<T, TResult, TSource, TEnumerator>,
        ParallelOfTypeEnumerator<T, TResult, TEnumerator>> OfType<TResult>()
        => new(new ParallelOfTypeSource<T, TResult, TSource, TEnumerator>(_source), _options);
}
