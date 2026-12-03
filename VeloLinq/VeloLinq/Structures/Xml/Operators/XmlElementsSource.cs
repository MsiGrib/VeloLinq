using System.Xml.Linq;
using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Xml.Operators;

/// <summary>
/// Represents a sequence source that yields direct child <see cref="XElement"/> instances for each <see cref="XContainer"/> in an inner sequence.
/// </summary>
/// <typeparam name="T">The <see cref="XContainer"/> subtype of elements in the outer sequence.</typeparam>
/// <typeparam name="TSource">The underlying source type.</typeparam>
/// <typeparam name="TEnumerator">The underlying enumerator type.</typeparam>
public readonly struct XmlElementsSource<T, TSource, TEnumerator>
    : IVeloSource<XElement, XmlElementsEnumerator<T, TEnumerator>>
    where T : XContainer
    where TSource : struct, IVeloSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;
    private readonly XName? _name;
    private readonly bool _hasNameFilter;

    /// <inheritdoc />
    public SequenceInfo Info => new(null, null, false, _source.Info.IsKnownEmpty || (_hasNameFilter && _name is null), false);

    internal XmlElementsSource(TSource source, XName? name, bool hasNameFilter)
    {
        _source = source;
        _name = name;
        _hasNameFilter = hasNameFilter;
    }

    /// <inheritdoc />
    public XmlElementsEnumerator<T, TEnumerator> GetEnumerator()
        => new(_source.GetEnumerator(), _name, _hasNameFilter);

    /// <inheritdoc />
    public int Count()
    {
        if (_source.Info.IsKnownEmpty || (_hasNameFilter && _name is null))
            return 0;

        XmlElementsEnumerator<T, TEnumerator> enumerator = GetEnumerator();
        return VeloTerminals.Count<XElement, XmlElementsEnumerator<T, TEnumerator>>(ref enumerator);
    }
}
