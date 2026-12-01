using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

public readonly ref struct SpanSelectSource<T, TResult, TSource, TEnumerator, TSelector>
    : IVeloSource<TResult, SpanSelectEnumerator<T, TResult, TEnumerator, TSelector>>
    where TSource : IVeloSource<T, TEnumerator>, allows ref struct
    where TEnumerator : IVeloEnumerator<T>, allows ref struct
    where TSelector : ISelector<T, TResult>
{
    private readonly TSource _source;
    private readonly TSelector _selector;

    public SequenceInfo Info => _source.Info.AfterSelect();

    internal SpanSelectSource(TSource source, TSelector selector)
    {
        _source = source;
        _selector = selector;
    }

    public SpanSelectEnumerator<T, TResult, TEnumerator, TSelector> GetEnumerator()
        => new(_source.GetEnumerator(), _selector);

    public int Count()
        => _source.Count();
}
