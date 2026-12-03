using System.Xml.Linq;
using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Xml.Sources;

/// <summary>
/// Represents a zero-allocation sequence source over the direct child <see cref="XNode"/> elements of an <see cref="XContainer"/>.
/// </summary>
public readonly struct XContainerNodesSource : IVeloSource<XNode, XContainerNodesEnumerator>
{
    private readonly XContainer _container;

    /// <inheritdoc />
    public SequenceInfo Info => new(null, null, false, false, false);

    internal XContainerNodesSource(XContainer container)
        => _container = container;

    /// <inheritdoc />
    public XContainerNodesEnumerator GetEnumerator()
        => new(_container);

    /// <inheritdoc />
    public int Count()
    {
        XContainerNodesEnumerator enumerator = GetEnumerator();
        return VeloTerminals.Count<XNode, XContainerNodesEnumerator>(ref enumerator);
    }
}
