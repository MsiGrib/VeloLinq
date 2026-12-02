using VeloLinq.Interfaces;
using VeloLinq.Structures.Parallel.Operators;

namespace VeloLinq.Structures.Parallel.Abstractions;

public readonly partial struct VeloParallelSequence<T, TSource, TEnumerator>
    where TSource : struct, IVeloParallelSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    public VeloParallelSequence<TResult,
        ParallelCastSource<T, TResult, TSource, TEnumerator>,
        ParallelCastEnumerator<T, TResult, TEnumerator>> Cast<TResult>()
        => new(new ParallelCastSource<T, TResult, TSource, TEnumerator>(_source), _options);

    public VeloParallelSequence<TResult,
        ParallelOfTypeSource<T, TResult, TSource, TEnumerator>,
        ParallelOfTypeEnumerator<T, TResult, TEnumerator>> OfType<TResult>()
        => new(new ParallelOfTypeSource<T, TResult, TSource, TEnumerator>(_source), _options);
}
