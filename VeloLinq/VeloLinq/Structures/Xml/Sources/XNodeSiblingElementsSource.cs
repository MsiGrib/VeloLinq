using System.Xml.Linq;
using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Xml.Sources;

/// <summary>
/// Represents a zero-allocation sequence source over sibling <see cref="XElement"/> instances before or after a given <see cref="XNode"/>.
/// </summary>
public readonly struct XNodeSiblingElementsSource : IVeloSource<XElement, XNodeSiblingElementsEnumerator>
{
    private readonly XNode _anchor;
    private readonly XName? _name;
    private readonly bool _hasNameFilter;
    private readonly bool _beforeSelf;

    /// <inheritdoc />
    public SequenceInfo Info => new(null, null, false, _hasNameFilter && _name is null, false);

    internal XNodeSiblingElementsSource(XNode anchor, XName? name, bool hasNameFilter, bool beforeSelf)
    {
        _anchor = anchor;
        _name = name;
        _hasNameFilter = hasNameFilter;
        _beforeSelf = beforeSelf;
    }

    /// <inheritdoc />
    public XNodeSiblingElementsEnumerator GetEnumerator()
        => new(_anchor, _name, _hasNameFilter, _beforeSelf);

    /// <inheritdoc />
    public int Count()
    {
        if (_hasNameFilter && _name is null)
            return 0;

        XNodeSiblingElementsEnumerator enumerator = GetEnumerator();
        return VeloTerminals.Count<XElement, XNodeSiblingElementsEnumerator>(ref enumerator);
    }
}
