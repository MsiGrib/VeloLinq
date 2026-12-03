using System.Xml.Linq;
using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Xml.Sources;

/// <summary>
/// Zero-allocation pre-order depth-first enumerator over descendant <see cref="XElement"/> instances of an <see cref="XContainer"/>.
/// </summary>
public struct XContainerDescendantsEnumerator : IVeloEnumerator<XElement>
{
    private XContainerDescendantNodesEnumerator _nodes;
    private readonly XName? _name;
    private readonly bool _hasNameFilter;
    private XElement? _current;

    internal XContainerDescendantsEnumerator(XContainer root, XName? name, bool hasNameFilter, bool includeSelf)
    {
        _nodes = new XContainerDescendantNodesEnumerator(root, includeSelf);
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
