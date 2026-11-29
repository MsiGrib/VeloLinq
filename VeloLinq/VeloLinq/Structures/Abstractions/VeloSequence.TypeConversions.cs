using VeloLinq.Interfaces;
using VeloLinq.Structures.Operators;

namespace VeloLinq.Structures.Abstractions;

public readonly partial struct VeloSequence<T, TSource, TEnumerator>
    where TSource : struct, IVeloSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    /// <summary>Filters the sequence to values assignable to <typeparamref name="TResult"/>.</summary>
    public VeloSequence<TResult,
        OfTypeSource<T, TResult, TSource, TEnumerator>,
        OfTypeEnumerator<T, TResult, TEnumerator>> OfType<TResult>()
        => new(new OfTypeSource<T, TResult, TSource, TEnumerator>(_source));

    /// <summary>Casts every element to <typeparamref name="TResult"/> when it is enumerated.</summary>
    public VeloSequence<TResult,
        CastSource<T, TResult, TSource, TEnumerator>,
        CastEnumerator<T, TResult, TEnumerator>> Cast<TResult>()
        => new(new CastSource<T, TResult, TSource, TEnumerator>(_source));
}
