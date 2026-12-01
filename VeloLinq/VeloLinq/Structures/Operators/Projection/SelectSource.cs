using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

public readonly struct SelectSource<T, TResult, TSource, TEnumerator, TSelector>
    : IVeloSource<TResult, SelectEnumerator<T, TResult, TEnumerator, TSelector>>
    where TSource : struct, IVeloSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
    where TSelector : ISelector<T, TResult>
{
    private readonly TSource _source;
    private readonly TSelector _selector;

    public SequenceInfo Info => _source.Info.AfterSelect();

    internal SelectSource(TSource source, TSelector selector)
    {
        _source = source;
        _selector = selector;
    }

    public SelectEnumerator<T, TResult, TEnumerator, TSelector> GetEnumerator()
        => new(_source.GetEnumerator(), _selector);

    public int Count()
        => _source.Count();
}
