using System.Xml.Linq;
using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Xml.Sources;

/// <summary>
/// Value-type enumerator over the <see cref="XAttribute"/> attributes of an <see cref="XElement"/>, optionally filtered by <see cref="XName"/>.
/// </summary>
public struct XElementAttributesEnumerator : IVeloEnumerator<XAttribute>
{
    private readonly XName? _name;
    private readonly bool _hasNameFilter;
    private XAttribute? _next;
    private XAttribute? _current;

    internal XElementAttributesEnumerator(XElement element, XName? name, bool hasNameFilter)
    {
        _name = name;
        _hasNameFilter = hasNameFilter;
        _next = hasNameFilter && name is null ? null : element.FirstAttribute;
        _current = null;
    }

    /// <inheritdoc />
    public readonly XAttribute Current => _current!;

    /// <inheritdoc />
    public bool MoveNext()
    {
        XAttribute? attr = _next;
        while (attr is not null)
        {
            XAttribute? next = attr.NextAttribute;
            if (!_hasNameFilter || attr.Name == _name)
            {
                _current = attr;
                _next = next;
                return true;
            }

            attr = next;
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
