using System.Xml.Linq;
using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Xml.Sources;

/// <summary>
/// Zero-allocation enumerator over the ancestor <see cref="XElement"/> instances of an <see cref="XNode"/>.
/// </summary>
public struct XNodeAncestorsEnumerator : IVeloEnumerator<XElement>
{
    private readonly XName? _name;
    private readonly bool _hasNameFilter;
    private XElement? _next;
    private XElement? _current;

    internal XNodeAncestorsEnumerator(XNode node, XName? name, bool hasNameFilter, bool includeSelf)
    {
        _name = name;
        _hasNameFilter = hasNameFilter;
        _next = hasNameFilter && name is null
            ? null
            : includeSelf ? node as XElement ?? node.Parent : node.Parent;
        _current = null;
    }

    /// <inheritdoc />
    public readonly XElement Current => _current!;

    /// <inheritdoc />
    public bool MoveNext()
    {
        XElement? element = _next;
        while (element is not null)
        {
            XElement? parent = element.Parent;
            if (!_hasNameFilter || element.Name == _name)
            {
                _current = element;
                _next = parent;
                return true;
            }

            element = parent;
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
