using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

public readonly struct SkipWhileSource<T, TSource, TEnumerator, TPredicate>
    : IVeloSource<T, SkipWhileEnumerator<T, TEnumerator, TPredicate>>
    where TSource : struct, IVeloSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
    where TPredicate : struct, IPredicate<T>
{
    private readonly TSource _source;
    private readonly TPredicate _predicate;

    public SequenceInfo Info => _source.Info.AfterWhile();

    internal SkipWhileSource(TSource source, TPredicate predicate)
    {
        _source = source;
        _predicate = predicate;
    }

    public SkipWhileEnumerator<T, TEnumerator, TPredicate> GetEnumerator()
        => new(_source.GetEnumerator(), _predicate);

    public int Count()
    {
        SkipWhileEnumerator<T, TEnumerator, TPredicate> enumerator = GetEnumerator();
        return VeloTerminals.Count<T, SkipWhileEnumerator<T, TEnumerator, TPredicate>>(ref enumerator);
    }
}
