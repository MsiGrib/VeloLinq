using System.Xml.Linq;
using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Xml.Sources;

/// <summary>
/// Represents a zero-allocation sequence source over the descendant <see cref="XNode"/> instances of an <see cref="XContainer"/>.
/// </summary>
public readonly struct XContainerDescendantNodesSource : IVeloSource<XNode, XContainerDescendantNodesEnumerator>
{
    private readonly XContainer _root;
    private readonly bool _includeSelf;

    /// <inheritdoc />
    public SequenceInfo Info => new(null, null, false, false, false);

    internal XContainerDescendantNodesSource(XContainer root, bool includeSelf)
    {
        _root = root;
        _includeSelf = includeSelf;
    }

    /// <inheritdoc />
    public XContainerDescendantNodesEnumerator GetEnumerator()
        => new(_root, _includeSelf);

    /// <inheritdoc />
    public int Count()
    {
        XContainerDescendantNodesEnumerator enumerator = GetEnumerator();
        return VeloTerminals.Count<XNode, XContainerDescendantNodesEnumerator>(ref enumerator);
    }
}
