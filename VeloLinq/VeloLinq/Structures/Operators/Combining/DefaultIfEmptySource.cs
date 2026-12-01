using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

public readonly struct DefaultIfEmptySource<T, TSource, TEnumerator>
    : IVeloSource<T, DefaultIfEmptyEnumerator<T, TEnumerator>>
    where TSource : struct, IVeloSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;
    private readonly T _defaultValue;

    public SequenceInfo Info => _source.Info.AfterDefaultIfEmpty();

    internal DefaultIfEmptySource(TSource source, T defaultValue)
    {
        _source = source;
        _defaultValue = defaultValue;
    }

    public DefaultIfEmptyEnumerator<T, TEnumerator> GetEnumerator()
        => new(_source.GetEnumerator(), _defaultValue);

    public int Count()
    {
        if (Info.ExactCount is int exact)
            return exact;
        DefaultIfEmptyEnumerator<T, TEnumerator> enumerator = GetEnumerator();
        return VeloTerminals.Count<T, DefaultIfEmptyEnumerator<T, TEnumerator>>(ref enumerator);
    }
}
