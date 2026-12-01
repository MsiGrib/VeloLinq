using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

public readonly struct ConcatSource<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>
    : IVeloSource<T, ConcatEnumerator<T, TFirstEnumerator, TSecondSource, TSecondEnumerator>>
    where TFirstSource : struct, IVeloSource<T, TFirstEnumerator>
    where TFirstEnumerator : struct, IVeloEnumerator<T>
    where TSecondSource : struct, IVeloSource<T, TSecondEnumerator>
    where TSecondEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TFirstSource _first;
    private readonly TSecondSource _second;

    public SequenceInfo Info => _first.Info.AfterConcat(_second.Info);

    internal ConcatSource(TFirstSource first, TSecondSource second)
    {
        _first = first;
        _second = second;
    }

    public ConcatEnumerator<T, TFirstEnumerator, TSecondSource, TSecondEnumerator> GetEnumerator()
        => new(_first.GetEnumerator(), _second);

    public int Count()
    {
        if (Info.ExactCount is int exact)
            return exact;
        ConcatEnumerator<T, TFirstEnumerator, TSecondSource, TSecondEnumerator> enumerator = GetEnumerator();
        return VeloTerminals.Count<T, ConcatEnumerator<T, TFirstEnumerator, TSecondSource, TSecondEnumerator>>(ref enumerator);
    }
}
