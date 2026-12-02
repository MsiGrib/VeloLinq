using VeloLinq.Interfaces;
using VeloLinq.Structures.Operators;

namespace VeloLinq.Structures.Abstractions;

public readonly partial struct VeloSequence<T, TSource, TEnumerator>
    where TSource : struct, IVeloSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    /// <summary>
    /// Filters the elements of the sequence based on a specified type <typeparamref name="TResult"/>.
    /// </summary>
    /// <typeparam name="TResult">The type to filter the elements of the sequence on.</typeparam>
    /// <returns>A <see cref="VeloSequence{T, TSource, TEnumerator}"/> containing only elements of type <typeparamref name="TResult"/>.</returns>
    /// <example>
    /// <code>
    /// object[] mixed = [1, "a", 2, "b"];
    /// int[] ints = mixed.AsVelo().OfType&lt;int&gt;().ToArray(); // [1, 2]
    /// </code>
    /// </example>
    public VeloSequence<TResult,
        OfTypeSource<T, TResult, TSource, TEnumerator>,
        OfTypeEnumerator<T, TResult, TEnumerator>> OfType<TResult>()
        => new(new OfTypeSource<T, TResult, TSource, TEnumerator>(_source));

    /// <summary>
    /// Casts each element of the sequence to the specified type <typeparamref name="TResult"/>.
    /// </summary>
    /// <typeparam name="TResult">The target type to cast each element to.</typeparam>
    /// <returns>A <see cref="VeloSequence{T, TSource, TEnumerator}"/> whose elements are cast to <typeparamref name="TResult"/>.</returns>
    /// <exception cref="InvalidCastException">An element in the sequence cannot be cast to <typeparamref name="TResult"/>.</exception>
    /// <example>
    /// <code>
    /// object[] boxed = [1, 2, 3];
    /// int[] ints = boxed.AsVelo().Cast&lt;int&gt;().ToArray();
    /// </code>
    /// </example>
    public VeloSequence<TResult,
        CastSource<T, TResult, TSource, TEnumerator>,
        CastEnumerator<T, TResult, TEnumerator>> Cast<TResult>()
        => new(new CastSource<T, TResult, TSource, TEnumerator>(_source));
}
