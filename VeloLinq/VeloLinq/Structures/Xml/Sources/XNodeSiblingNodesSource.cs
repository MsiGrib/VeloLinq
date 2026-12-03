using System.Xml.Linq;
using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Xml.Sources;

/// <summary>
/// Represents a zero-allocation sequence source over sibling <see cref="XNode"/> instances before or after a given <see cref="XNode"/>.
/// </summary>
public readonly struct XNodeSiblingNodesSource : IVeloSource<XNode, XNodeSiblingNodesEnumerator>
{
    private readonly XNode _anchor;
    private readonly bool _beforeSelf;

    /// <inheritdoc />
    public SequenceInfo Info => new(null, null, false, false, false);

    internal XNodeSiblingNodesSource(XNode anchor, bool beforeSelf)
    {
        _anchor = anchor;
        _beforeSelf = beforeSelf;
    }

    /// <inheritdoc />
    public XNodeSiblingNodesEnumerator GetEnumerator()
        => new(_anchor, _beforeSelf);

    /// <inheritdoc />
    public int Count()
    {
        XNodeSiblingNodesEnumerator enumerator = GetEnumerator();
        return VeloTerminals.Count<XNode, XNodeSiblingNodesEnumerator>(ref enumerator);
    }
}
