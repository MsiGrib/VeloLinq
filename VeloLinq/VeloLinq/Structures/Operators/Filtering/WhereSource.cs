using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

/// <summary>
/// Represents a sequence source that filters elements of an inner source using a predicate.
/// </summary>
/// <typeparam name="T">The type of elements in the sequence.</typeparam>
/// <typeparam name="TSource">The underlying source type.</typeparam>
/// <typeparam name="TEnumerator">The underlying enumerator type.</typeparam>
/// <typeparam name="TPredicate">The predicate type used to filter elements.</typeparam>
public readonly struct WhereSource<T, TSource, TEnumerator, TPredicate>
    : IVeloSource<T, WhereEnumerator<T, TEnumerator, TPredicate>>
    where TSource : struct, IVeloSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
    where TPredicate : struct, IPredicate<T>
{
    private readonly TSource _source;
    private readonly TPredicate _predicate;

    /// <inheritdoc />
    public SequenceInfo Info => _source.Info.AfterWhere();

    internal WhereSource(TSource source, TPredicate predicate)
    {
        _source = source;
        _predicate = predicate;
    }

    /// <inheritdoc />
    public WhereEnumerator<T, TEnumerator, TPredicate> GetEnumerator()
        => new(_source.GetEnumerator(), _predicate);

    /// <inheritdoc />
    public int Count()
    {
        WhereEnumerator<T, TEnumerator, TPredicate> enumerator = GetEnumerator();

        return VeloTerminals.Count<T, WhereEnumerator<T, TEnumerator, TPredicate>>(ref enumerator);
    }
}
