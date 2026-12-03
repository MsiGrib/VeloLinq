using System.Xml.Linq;
using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Xml.Sources;

/// <summary>
/// Represents a zero-allocation sequence source over the direct child <see cref="XElement"/> elements of an <see cref="XContainer"/>.
/// </summary>
public readonly struct XContainerElementsSource : IVeloSource<XElement, XContainerElementsEnumerator>
{
    private readonly XContainer _container;
    private readonly XName? _name;
    private readonly bool _hasNameFilter;

    /// <inheritdoc />
    public SequenceInfo Info => new(null, null, false, _hasNameFilter && _name is null, false);

    internal XContainerElementsSource(XContainer container, XName? name, bool hasNameFilter)
    {
        _container = container;
        _name = name;
        _hasNameFilter = hasNameFilter;
    }

    /// <inheritdoc />
    public XContainerElementsEnumerator GetEnumerator()
        => new(_container, _name, _hasNameFilter);

    /// <inheritdoc />
    public int Count()
    {
        if (_hasNameFilter && _name is null)
            return 0;

        XContainerElementsEnumerator enumerator = GetEnumerator();
        return VeloTerminals.Count<XElement, XContainerElementsEnumerator>(ref enumerator);
    }
}
