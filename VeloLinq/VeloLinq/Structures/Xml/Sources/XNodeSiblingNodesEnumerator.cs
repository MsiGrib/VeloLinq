using System.Xml.Linq;
using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Xml.Sources;

/// <summary>
/// Zero-allocation enumerator over sibling <see cref="XNode"/> instances before or after a given <see cref="XNode"/> in document order.
/// </summary>
public struct XNodeSiblingNodesEnumerator : IVeloEnumerator<XNode>
{
    private readonly XNode _anchor;
    private readonly bool _beforeSelf;
    private XNode? _next;
    private XNode? _current;

    internal XNodeSiblingNodesEnumerator(XNode anchor, bool beforeSelf)
    {
        _anchor = anchor;
        _beforeSelf = beforeSelf;
        _current = null;

        if (beforeSelf)
        {
            XContainer? parent = (XContainer?)anchor.Parent ?? anchor.Document;
            _next = parent is null ? null : parent.FirstNode;
        }
        else
        {
            _next = anchor.NextNode;
        }
    }

    /// <inheritdoc />
    public readonly XNode Current => _current!;

    /// <inheritdoc />
    public bool MoveNext()
    {
        XNode? node = _next;
        if (node is null || (_beforeSelf && ReferenceEquals(node, _anchor)))
        {
            _next = null;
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
