using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

/// <summary>
/// Represents a sequence source that bypasses leading elements of an inner source while a predicate holds.
/// </summary>
/// <typeparam name="T">The type of elements in the sequence.</typeparam>
/// <typeparam name="TSource">The underlying source type.</typeparam>
/// <typeparam name="TEnumerator">The underlying enumerator type.</typeparam>
/// <typeparam name="TPredicate">The predicate type tested against leading elements.</typeparam>
public readonly struct SkipWhileSource<T, TSource, TEnumerator, TPredicate>
    : IVeloSource<T, SkipWhileEnumerator<T, TEnumerator, TPredicate>>
    where TSource : struct, IVeloSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
    where TPredicate : struct, IPredicate<T>
{
    private readonly TSource _source;
    private readonly TPredicate _predicate;

    /// <inheritdoc />
    public SequenceInfo Info => _source.Info.AfterWhile();

    internal SkipWhileSource(TSource source, TPredicate predicate)
    {
        _source = source;
        _predicate = predicate;
    }

    /// <inheritdoc />
    public SkipWhileEnumerator<T, TEnumerator, TPredicate> GetEnumerator()
        => new(_source.GetEnumerator(), _predicate);

    /// <inheritdoc />
    public int Count()
    {
        SkipWhileEnumerator<T, TEnumerator, TPredicate> enumerator = GetEnumerator();
        return VeloTerminals.Count<T, SkipWhileEnumerator<T, TEnumerator, TPredicate>>(ref enumerator);
    }
}
