using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

/// <summary>
/// Represents a sequence source that yields leading elements of an inner source while a predicate holds.
/// </summary>
/// <typeparam name="T">The type of elements in the sequence.</typeparam>
/// <typeparam name="TSource">The underlying source type.</typeparam>
/// <typeparam name="TEnumerator">The underlying enumerator type.</typeparam>
/// <typeparam name="TPredicate">The predicate type tested against each element.</typeparam>
public readonly struct TakeWhileSource<T, TSource, TEnumerator, TPredicate>
    : IVeloSource<T, TakeWhileEnumerator<T, TEnumerator, TPredicate>>
    where TSource : struct, IVeloSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
    where TPredicate : struct, IPredicate<T>
{
    private readonly TSource _source;
    private readonly TPredicate _predicate;

    /// <inheritdoc />
    public SequenceInfo Info => _source.Info.AfterWhile();

    internal TakeWhileSource(TSource source, TPredicate predicate)
    {
        _source = source;
        _predicate = predicate;
    }

    /// <inheritdoc />
    public TakeWhileEnumerator<T, TEnumerator, TPredicate> GetEnumerator()
        => new(_source.GetEnumerator(), _predicate);

    /// <inheritdoc />
    public int Count()
    {
        TakeWhileEnumerator<T, TEnumerator, TPredicate> enumerator = GetEnumerator();
        return VeloTerminals.Count<T, TakeWhileEnumerator<T, TEnumerator, TPredicate>>(ref enumerator);
    }
}
