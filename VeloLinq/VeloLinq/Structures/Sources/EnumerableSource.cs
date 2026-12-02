using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Sources;

/// <summary>Fallback adapter for enumerable sources without a dedicated VeloLinq source.</summary>
/// <typeparam name="T">The type of elements in the enumerable source.</typeparam>
public readonly struct EnumerableSource<T> : IVeloSource<T, EnumerableEnumerator<T>>
{
    private readonly IEnumerable<T> _source;

    /// <inheritdoc />
    public SequenceInfo Info
    {
        get
        {
            if (System.Linq.Enumerable.TryGetNonEnumeratedCount(_source, out int count))
                return new SequenceInfo(count, count, false, count == 0, false);
            return new SequenceInfo(null, null, false, false, false);
        }
    }

    internal EnumerableSource(IEnumerable<T> source)
        => _source = source;

    /// <inheritdoc />
    public EnumerableEnumerator<T> GetEnumerator()
        => new(_source.GetEnumerator());

    /// <inheritdoc />
    public int Count()
    {
        if (System.Linq.Enumerable.TryGetNonEnumeratedCount(_source, out int count))
            return count;
        return System.Linq.Enumerable.Count(_source);
    }
}
