using System.Xml.Linq;
using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Xml.Sources;

/// <summary>
/// Value-type enumerator over the direct child <see cref="XElement"/> elements of an <see cref="XContainer"/>, optionally filtered by <see cref="XName"/>.
/// </summary>
public struct XContainerElementsEnumerator : IVeloEnumerator<XElement>
{
    private readonly XName? _name;
    private readonly bool _hasNameFilter;
    private XNode? _next;
    private XElement? _current;

    internal XContainerElementsEnumerator(XContainer container, XName? name, bool hasNameFilter)
    {
        _name = name;
        _hasNameFilter = hasNameFilter;
        _next = hasNameFilter && name is null ? null : container.FirstNode;
        _current = null;
    }

    /// <inheritdoc />
    public readonly XElement Current => _current!;

    /// <inheritdoc />
    public bool MoveNext()
    {
        XNode? node = _next;
        while (node is not null)
        {
            XNode? next = node.NextNode;
            if (node is XElement element && (!_hasNameFilter || element.Name == _name))
            {
                _current = element;
                _next = next;
                return true;
            }

            node = next;
        }

        _next = null;
        _current = null;
        return false;
    }

    /// <inheritdoc />
    public readonly void Dispose()
    {
    }
}
