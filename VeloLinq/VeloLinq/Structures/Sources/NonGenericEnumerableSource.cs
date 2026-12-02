using System.Collections;
using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Sources;

/// <summary>Adapter for non-generic <see cref="IEnumerable"/> sources.</summary>
public readonly struct NonGenericEnumerableSource : IVeloSource<object?, NonGenericEnumerableEnumerator>
{
    private readonly IEnumerable _source;

    /// <inheritdoc />
    public SequenceInfo Info
    {
        get
        {
            if (_source is ICollection collection)
                return new SequenceInfo(collection.Count, collection.Count, false, collection.Count == 0, false);

            return new SequenceInfo(null, null, false, false, false);
        }
    }

    internal NonGenericEnumerableSource(IEnumerable source)
        => _source = source;

    /// <inheritdoc />
    public NonGenericEnumerableEnumerator GetEnumerator()
        => new(_source.GetEnumerator());

    /// <inheritdoc />
    public int Count()
    {
        if (_source is ICollection collection)
            return collection.Count;

        NonGenericEnumerableEnumerator enumerator = GetEnumerator();
        return VeloTerminals.Count<object?, NonGenericEnumerableEnumerator>(ref enumerator);
    }
}
