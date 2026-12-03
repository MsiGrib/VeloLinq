using System.Xml.Linq;
using VeloLinq.Interfaces;
using VeloLinq.Structures.Xml.Sources;

namespace VeloLinq.Structures.Xml.Operators;

/// <summary>
/// Value-type enumerator that flattens <see cref="XAttribute"/> instances across a sequence of <see cref="XElement"/> items.
/// </summary>
/// <typeparam name="TEnumerator">The enumerator type of the outer <see cref="XElement"/> sequence.</typeparam>
public struct XmlAttributesEnumerator<TEnumerator> : IVeloEnumerator<XAttribute>
    where TEnumerator : struct, IVeloEnumerator<XElement>
{
    private TEnumerator _outer;
    private readonly XName? _name;
    private readonly bool _hasNameFilter;
    private XElementAttributesEnumerator _inner;
    private bool _hasInner;

    internal XmlAttributesEnumerator(TEnumerator outer, XName? name, bool hasNameFilter)
    {
        _outer = outer;
        _name = name;
        _hasNameFilter = hasNameFilter;
        _inner = default;
        _hasInner = false;
    }

    /// <inheritdoc />
    public readonly XAttribute Current => _inner.Current;

    /// <inheritdoc />
    public bool MoveNext()
    {
        if (_hasNameFilter && _name is null)
            return false;

        while (true)
        {
            if (_hasInner && _inner.MoveNext())
                return true;

            if (!_outer.MoveNext())
            {
                _hasInner = false;
                return false;
            }

            XElement? element = _outer.Current;
            if (element is null)
            {
                _hasInner = false;
                continue;
            }

            _inner = new XElementAttributesEnumerator(element, _name, _hasNameFilter);
            _hasInner = true;
        }
    }

    /// <inheritdoc />
    public void Dispose() => _outer.Dispose();
}
