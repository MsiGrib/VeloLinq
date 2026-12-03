using System.Xml.Linq;
using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Xml.Operators;

/// <summary>
/// Represents a sequence source that yields descendant <see cref="XNode"/> instances (optionally including self) for each <see cref="XContainer"/> in an inner sequence.
/// </summary>
/// <typeparam name="T">The <see cref="XContainer"/> subtype of elements in the outer sequence.</typeparam>
/// <typeparam name="TSource">The underlying source type.</typeparam>
/// <typeparam name="TEnumerator">The underlying enumerator type.</typeparam>
public readonly struct XmlDescendantNodesSource<T, TSource, TEnumerator>
    : IVeloSource<XNode, XmlDescendantNodesEnumerator<T, TEnumerator>>
    where T : XContainer
    where TSource : struct, IVeloSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;
    private readonly bool _includeSelf;

    /// <inheritdoc />
    public SequenceInfo Info => new(null, null, false, _source.Info.IsKnownEmpty, false);

    internal XmlDescendantNodesSource(TSource source, bool includeSelf)
    {
        _source = source;
        _includeSelf = includeSelf;
    }

    /// <inheritdoc />
    public XmlDescendantNodesEnumerator<T, TEnumerator> GetEnumerator()
        => new(_source.GetEnumerator(), _includeSelf);

    /// <inheritdoc />
    public int Count()
    {
        if (_source.Info.IsKnownEmpty)
            return 0;

        XmlDescendantNodesEnumerator<T, TEnumerator> enumerator = GetEnumerator();
        return VeloTerminals.Count<XNode, XmlDescendantNodesEnumerator<T, TEnumerator>>(ref enumerator);
    }
}
