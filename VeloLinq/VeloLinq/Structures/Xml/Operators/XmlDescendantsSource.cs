using System.Xml.Linq;
using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Xml.Operators;

/// <summary>
/// Represents a sequence source that yields descendant <see cref="XElement"/> instances (optionally including self) for each <see cref="XContainer"/> in an inner sequence.
/// </summary>
/// <typeparam name="T">The <see cref="XContainer"/> subtype of elements in the outer sequence.</typeparam>
/// <typeparam name="TSource">The underlying source type.</typeparam>
/// <typeparam name="TEnumerator">The underlying enumerator type.</typeparam>
public readonly struct XmlDescendantsSource<T, TSource, TEnumerator>
    : IVeloSource<XElement, XmlDescendantsEnumerator<T, TEnumerator>>
    where T : XContainer
    where TSource : struct, IVeloSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;
    private readonly XName? _name;
    private readonly bool _hasNameFilter;
    private readonly bool _includeSelf;

    /// <inheritdoc />
    public SequenceInfo Info => new(null, null, false, _source.Info.IsKnownEmpty || (_hasNameFilter && _name is null), false);

    internal XmlDescendantsSource(TSource source, XName? name, bool hasNameFilter, bool includeSelf)
    {
        _source = source;
        _name = name;
        _hasNameFilter = hasNameFilter;
        _includeSelf = includeSelf;
    }

    /// <inheritdoc />
    public XmlDescendantsEnumerator<T, TEnumerator> GetEnumerator()
        => new(_source.GetEnumerator(), _name, _hasNameFilter, _includeSelf);

    /// <inheritdoc />
    public int Count()
    {
        if (_source.Info.IsKnownEmpty || (_hasNameFilter && _name is null))
            return 0;

        XmlDescendantsEnumerator<T, TEnumerator> enumerator = GetEnumerator();
        return VeloTerminals.Count<XElement, XmlDescendantsEnumerator<T, TEnumerator>>(ref enumerator);
    }
}
