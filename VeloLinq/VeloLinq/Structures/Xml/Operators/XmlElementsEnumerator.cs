using System.Xml.Linq;
using VeloLinq.Interfaces;
using VeloLinq.Structures.Xml.Sources;

namespace VeloLinq.Structures.Xml.Operators;

/// <summary>
/// Value-type enumerator that flattens direct child <see cref="XElement"/> instances across a sequence of <see cref="XContainer"/> items.
/// </summary>
/// <typeparam name="T">The <see cref="XContainer"/> subtype yielded by the outer sequence.</typeparam>
/// <typeparam name="TEnumerator">The enumerator type of the outer sequence.</typeparam>
public struct XmlElementsEnumerator<T, TEnumerator> : IVeloEnumerator<XElement>
    where T : XContainer
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private TEnumerator _outer;
    private readonly XName? _name;
    private readonly bool _hasNameFilter;
    private XContainerElementsEnumerator _inner;
    private bool _hasInner;

    internal XmlElementsEnumerator(TEnumerator outer, XName? name, bool hasNameFilter)
    {
        _outer = outer;
        _name = name;
        _hasNameFilter = hasNameFilter;
        _inner = default;
        _hasInner = false;
    }

    /// <inheritdoc />
    public readonly XElement Current => _inner.Current;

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

            T? container = _outer.Current;
            if (container is null)
            {
                _hasInner = false;
                continue;
            }

            _inner = new XContainerElementsEnumerator(container, _name, _hasNameFilter);
            _hasInner = true;
        }
    }

    /// <inheritdoc />
    public void Dispose() => _outer.Dispose();
}
