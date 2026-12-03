using System.Xml.Linq;
using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Xml.Sources;

/// <summary>
/// Represents a zero-allocation sequence source over the descendant <see cref="XElement"/> instances of an <see cref="XContainer"/>.
/// </summary>
public readonly struct XContainerDescendantsSource : IVeloSource<XElement, XContainerDescendantsEnumerator>
{
    private readonly XContainer _root;
    private readonly XName? _name;
    private readonly bool _hasNameFilter;
    private readonly bool _includeSelf;

    /// <inheritdoc />
    public SequenceInfo Info => new(null, null, false, _hasNameFilter && _name is null, false);

    internal XContainerDescendantsSource(XContainer root, XName? name, bool hasNameFilter, bool includeSelf)
    {
        _root = root;
        _name = name;
        _hasNameFilter = hasNameFilter;
        _includeSelf = includeSelf;
    }

    /// <inheritdoc />
    public XContainerDescendantsEnumerator GetEnumerator()
        => new(_root, _name, _hasNameFilter, _includeSelf);

    /// <inheritdoc />
    public int Count()
    {
        if (_hasNameFilter && _name is null)
            return 0;

        XContainerDescendantsEnumerator enumerator = GetEnumerator();
        return VeloTerminals.Count<XElement, XContainerDescendantsEnumerator>(ref enumerator);
    }
}
