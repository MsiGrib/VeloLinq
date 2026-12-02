using System.Numerics;
using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Sources;

/// <summary>
/// Represents an infinite VeloLinq sequence source generating an arithmetic progression.
/// </summary>
/// <typeparam name="T">The numeric element type supporting addition.</typeparam>
public readonly struct InfiniteSequenceSource<T> : IVeloSource<T, InfiniteSequenceEnumerator<T>>
    where T : IAdditionOperators<T, T, T>
{
    private readonly T _start;
    private readonly T _step;

    /// <inheritdoc />
    public SequenceInfo Info => new(null, null, false, false, false);

    internal InfiniteSequenceSource(T start, T step)
    {
        _start = start;
        _step = step;
    }

    /// <inheritdoc />
    public InfiniteSequenceEnumerator<T> GetEnumerator() => new(_start, _step);

    /// <inheritdoc />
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
