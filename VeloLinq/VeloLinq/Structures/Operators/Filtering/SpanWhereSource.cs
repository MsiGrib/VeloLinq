using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

/// <summary>
/// Represents a span-compatible sequence source that filters elements using a predicate.
/// </summary>
/// <typeparam name="T">The type of elements in the sequence.</typeparam>
/// <typeparam name="TSource">The underlying source type.</typeparam>
/// <typeparam name="TEnumerator">The underlying enumerator type.</typeparam>
/// <typeparam name="TPredicate">The predicate type used to filter elements.</typeparam>
public readonly ref struct SpanWhereSource<T, TSource, TEnumerator, TPredicate>
    : IVeloSource<T, SpanWhereEnumerator<T, TEnumerator, TPredicate>>
    where TSource : IVeloSource<T, TEnumerator>, allows ref struct
    where TEnumerator : IVeloEnumerator<T>, allows ref struct
    where TPredicate : struct, IPredicate<T>
{
    private readonly TSource _source;
    private readonly TPredicate _predicate;

    /// <inheritdoc />
    public SequenceInfo Info => _source.Info.AfterWhere();

    internal SpanWhereSource(TSource source, TPredicate predicate)
    {
        _source = source;
        _predicate = predicate;
    }

    /// <inheritdoc />
    public SpanWhereEnumerator<T, TEnumerator, TPredicate> GetEnumerator()
        => new(_source.GetEnumerator(), _predicate);

    /// <inheritdoc />
    public int Count()
    {
        SpanWhereEnumerator<T, TEnumerator, TPredicate> enumerator = GetEnumerator();

        return VeloTerminals.Count<T, SpanWhereEnumerator<T, TEnumerator, TPredicate>>(ref enumerator);
    }
}
