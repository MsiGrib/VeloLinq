using System.Xml.Linq;
using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Xml.Sources;

/// <summary>
/// Value-type enumerator over the direct child <see cref="XNode"/> elements of an <see cref="XContainer"/>.
/// </summary>
public struct XContainerNodesEnumerator : IVeloEnumerator<XNode>
{
    private XNode? _next;
    private XNode? _current;

    internal XContainerNodesEnumerator(XContainer container)
    {
        _next = container.FirstNode;
        _current = null;
    }

    /// <inheritdoc />
    public readonly XNode Current => _current!;

    /// <inheritdoc />
    public bool MoveNext()
    {
        XNode? node = _next;
        if (node is null)
        {
            _current = null;
            return false;
        }

        _current = node;
        _next = node.NextNode;
        return true;
    }

    /// <inheritdoc />
    public readonly void Dispose()
    {
    }
}
