using System.Xml.Linq;
using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Xml.Sources;

/// <summary>
/// Represents a zero-allocation sequence source over the <see cref="XAttribute"/> attributes of an <see cref="XElement"/>.
/// </summary>
public readonly struct XElementAttributesSource : IVeloSource<XAttribute, XElementAttributesEnumerator>
{
    private readonly XElement _element;
    private readonly XName? _name;
    private readonly bool _hasNameFilter;

    /// <inheritdoc />
    public SequenceInfo Info => new(null, null, false, _hasNameFilter && _name is null, false);

    internal XElementAttributesSource(XElement element, XName? name, bool hasNameFilter)
    {
        _element = element;
        _name = name;
        _hasNameFilter = hasNameFilter;
    }

    /// <inheritdoc />
    public XElementAttributesEnumerator GetEnumerator()
        => new(_element, _name, _hasNameFilter);

    /// <inheritdoc />
    public int Count()
    {
        if (_hasNameFilter && _name is null)
            return 0;

        XElementAttributesEnumerator enumerator = GetEnumerator();
        return VeloTerminals.Count<XAttribute, XElementAttributesEnumerator>(ref enumerator);
    }
}
