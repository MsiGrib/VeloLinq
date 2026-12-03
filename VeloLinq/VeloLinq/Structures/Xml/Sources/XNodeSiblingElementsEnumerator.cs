using System.Xml.Linq;
using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Xml.Sources;

/// <summary>
/// Zero-allocation enumerator over sibling <see cref="XElement"/> instances before or after a given <see cref="XNode"/> in document order.
/// </summary>
public struct XNodeSiblingElementsEnumerator : IVeloEnumerator<XElement>
{
    private XNodeSiblingNodesEnumerator _nodes;
    private readonly XName? _name;
    private readonly bool _hasNameFilter;
    private XElement? _current;

    internal XNodeSiblingElementsEnumerator(XNode anchor, XName? name, bool hasNameFilter, bool beforeSelf)
    {
        _nodes = new XNodeSiblingNodesEnumerator(anchor, beforeSelf);
        _name = name;
        _hasNameFilter = hasNameFilter;
        _current = null;
    }

    /// <inheritdoc />
    public readonly XElement Current => _current!;

    /// <inheritdoc />
    public bool MoveNext()
    {
        if (_hasNameFilter && _name is null)
        {
            _current = null;
            return false;
        }

        while (_nodes.MoveNext())
        {
            if (_nodes.Current is XElement element && (!_hasNameFilter || element.Name == _name))
            {
                _current = element;
                return true;
            }
        }

        _current = null;
        return false;
    }

    /// <inheritdoc />
    public readonly void Dispose()
    {
    }
}
