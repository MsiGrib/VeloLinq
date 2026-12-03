using System.Xml.Linq;
using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Xml.Operators;

/// <summary>
/// Represents a sequence source that yields all matching <see cref="XAttribute"/> instances from each <see cref="XElement"/> in an inner sequence.
/// </summary>
/// <typeparam name="TSource">The underlying <see cref="XElement"/> source type.</typeparam>
/// <typeparam name="TEnumerator">The underlying <see cref="XElement"/> enumerator type.</typeparam>
public readonly struct XmlAttributesSource<TSource, TEnumerator>
    : IVeloSource<XAttribute, XmlAttributesEnumerator<TEnumerator>>
    where TSource : struct, IVeloSource<XElement, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<XElement>
{
    private readonly TSource _source;
    private readonly XName? _name;
    private readonly bool _hasNameFilter;

    /// <inheritdoc />
    public SequenceInfo Info => new(null, null, false, _source.Info.IsKnownEmpty || (_hasNameFilter && _name is null), false);

    internal XmlAttributesSource(TSource source, XName? name, bool hasNameFilter)
    {
        _source = source;
        _name = name;
        _hasNameFilter = hasNameFilter;
    }

    /// <inheritdoc />
    public XmlAttributesEnumerator<TEnumerator> GetEnumerator()
        => new(_source.GetEnumerator(), _name, _hasNameFilter);

    /// <inheritdoc />
    public int Count()
    {
        if (_source.Info.IsKnownEmpty || (_hasNameFilter && _name is null))
            return 0;

        XmlAttributesEnumerator<TEnumerator> enumerator = GetEnumerator();
        return VeloTerminals.Count<XAttribute, XmlAttributesEnumerator<TEnumerator>>(ref enumerator);
    }
}
