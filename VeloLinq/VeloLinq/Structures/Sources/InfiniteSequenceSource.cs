using System.Numerics;
using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Sources;

public readonly struct InfiniteSequenceSource<T> : IVeloSource<T, InfiniteSequenceEnumerator<T>>
    where T : IAdditionOperators<T, T, T>
{
    private readonly T _start;
    private readonly T _step;

    public SequenceInfo Info => new(null, null, false, false, false);

    internal InfiniteSequenceSource(T start, T step)
    {
        _start = start;
        _step = step;
    }

    public InfiniteSequenceEnumerator<T> GetEnumerator() => new(_start, _step);

    public int Count()
    {
        // An infinite source has no finite count. Match Enumerable.Count's non-termination
        // semantics rather than returning a misleading sentinel value.
        int count = 0;
        InfiniteSequenceEnumerator<T> enumerator = GetEnumerator();
        try
        {
            while (enumerator.MoveNext())
                count = checked(count + 1);
        }
        finally
        {
            enumerator.Dispose();
        }
        return count;
    }
}
