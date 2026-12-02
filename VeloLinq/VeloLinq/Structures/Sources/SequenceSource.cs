using System.Numerics;
using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Sources;

/// <summary>
/// Represents a VeloLinq sequence source generating a bounded numeric progression.
/// </summary>
/// <typeparam name="T">The numeric element type.</typeparam>
public readonly struct SequenceSource<T> : IVeloSource<T, SequenceEnumerator<T>>
    where T : INumber<T>
{
    private readonly T _start;
    private readonly T _endInclusive;
    private readonly T _step;
    private readonly bool _ascending;

    /// <inheritdoc />
    public SequenceInfo Info => new(null, null, false, false, false);

    internal SequenceSource(T start, T endInclusive, T step, bool ascending)
    {
        _start = start;
        _endInclusive = endInclusive;
        _step = step;
        _ascending = ascending;
    }

    /// <inheritdoc />
    public SequenceEnumerator<T> GetEnumerator() => new(_start, _endInclusive, _step, _ascending);

    /// <inheritdoc />
    public int Count()
    {
        SequenceEnumerator<T> enumerator = GetEnumerator();
        return VeloTerminals.Count<T, SequenceEnumerator<T>>(ref enumerator);
    }
}
