using System.Xml.Linq;
using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Xml.Sources;

/// <summary>
/// Represents a zero-allocation sequence source over the ancestor <see cref="XElement"/> instances of an <see cref="XNode"/>.
/// </summary>
public readonly struct XNodeAncestorsSource : IVeloSource<XElement, XNodeAncestorsEnumerator>
{
    private readonly XNode _node;
    private readonly XName? _name;
    private readonly bool _hasNameFilter;
    private readonly bool _includeSelf;

    /// <inheritdoc />
    public SequenceInfo Info => new(null, null, false, _hasNameFilter && _name is null, false);

    internal XNodeAncestorsSource(XNode node, XName? name, bool hasNameFilter, bool includeSelf)
    {
        _node = node;
        _name = name;
        _hasNameFilter = hasNameFilter;
        _includeSelf = includeSelf;
    }

    /// <inheritdoc />
    public XNodeAncestorsEnumerator GetEnumerator()
        => new(_node, _name, _hasNameFilter, _includeSelf);

    /// <inheritdoc />
    public int Count()
    {
        if (_hasNameFilter && _name is null)
            return 0;

        XNodeAncestorsEnumerator enumerator = GetEnumerator();
        return VeloTerminals.Count<XElement, XNodeAncestorsEnumerator>(ref enumerator);
    }
}
