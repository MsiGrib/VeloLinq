using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

public readonly struct TakeWhileSource<T, TSource, TEnumerator, TPredicate>
    : IVeloSource<T, TakeWhileEnumerator<T, TEnumerator, TPredicate>>
    where TSource : struct, IVeloSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
    where TPredicate : struct, IPredicate<T>
{
    private readonly TSource _source;
    private readonly TPredicate _predicate;

    public SequenceInfo Info => _source.Info.AfterWhile();

    internal TakeWhileSource(TSource source, TPredicate predicate)
    {
        _source = source;
        _predicate = predicate;
    }

    public TakeWhileEnumerator<T, TEnumerator, TPredicate> GetEnumerator()
        => new(_source.GetEnumerator(), _predicate);

    public int Count()
    {
        TakeWhileEnumerator<T, TEnumerator, TPredicate> enumerator = GetEnumerator();
        return VeloTerminals.Count<T, TakeWhileEnumerator<T, TEnumerator, TPredicate>>(ref enumerator);
    }
}
