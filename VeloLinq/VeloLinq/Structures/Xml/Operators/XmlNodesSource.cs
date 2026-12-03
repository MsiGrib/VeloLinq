using System.Xml.Linq;
using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Xml.Operators;

/// <summary>
/// Represents a sequence source that yields direct child <see cref="XNode"/> instances for each <see cref="XContainer"/> in an inner sequence.
/// </summary>
/// <typeparam name="T">The <see cref="XContainer"/> subtype of elements in the outer sequence.</typeparam>
/// <typeparam name="TSource">The underlying source type.</typeparam>
/// <typeparam name="TEnumerator">The underlying enumerator type.</typeparam>
public readonly struct XmlNodesSource<T, TSource, TEnumerator>
    : IVeloSource<XNode, XmlNodesEnumerator<T, TEnumerator>>
    where T : XContainer
    where TSource : struct, IVeloSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;

    /// <inheritdoc />
    public SequenceInfo Info => new(null, null, false, _source.Info.IsKnownEmpty, false);

    internal XmlNodesSource(TSource source)
        => _source = source;

    /// <inheritdoc />
    public XmlNodesEnumerator<T, TEnumerator> GetEnumerator()
        => new(_source.GetEnumerator());

    /// <inheritdoc />
    public int Count()
    {
        if (_source.Info.IsKnownEmpty)
            return 0;

        XmlNodesEnumerator<T, TEnumerator> enumerator = GetEnumerator();
        return VeloTerminals.Count<XNode, XmlNodesEnumerator<T, TEnumerator>>(ref enumerator);
    }
}
