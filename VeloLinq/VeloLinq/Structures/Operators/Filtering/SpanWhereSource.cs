using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

public readonly ref struct SpanWhereSource<T, TSource, TEnumerator, TPredicate>
    : IVeloSource<T, SpanWhereEnumerator<T, TEnumerator, TPredicate>>
    where TSource : IVeloSource<T, TEnumerator>, allows ref struct
    where TEnumerator : IVeloEnumerator<T>, allows ref struct
    where TPredicate : struct, IPredicate<T>
{
    private readonly TSource _source;
    private readonly TPredicate _predicate;

    public SequenceInfo Info => _source.Info.AfterWhere();

    internal SpanWhereSource(TSource source, TPredicate predicate)
    {
        _source = source;
        _predicate = predicate;
    }

    public SpanWhereEnumerator<T, TEnumerator, TPredicate> GetEnumerator()
        => new(_source.GetEnumerator(), _predicate);

    public int Count()
    {
        SpanWhereEnumerator<T, TEnumerator, TPredicate> enumerator = GetEnumerator();

        return VeloTerminals.Count<T, SpanWhereEnumerator<T, TEnumerator, TPredicate>>(ref enumerator);
    }
}
