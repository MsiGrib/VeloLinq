using System.Xml.Linq;
using VeloLinq.Interfaces;
using VeloLinq.Structures.Xml.Sources;

namespace VeloLinq.Structures.Xml.Operators;

/// <summary>
/// Value-type enumerator that flattens descendant <see cref="XElement"/> instances (optionally including self) across a sequence of <see cref="XContainer"/> items.
/// </summary>
/// <typeparam name="T">The <see cref="XContainer"/> subtype yielded by the outer sequence.</typeparam>
/// <typeparam name="TEnumerator">The enumerator type of the outer sequence.</typeparam>
public struct XmlDescendantsEnumerator<T, TEnumerator> : IVeloEnumerator<XElement>
    where T : XContainer
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private TEnumerator _outer;
    private readonly XName? _name;
    private readonly bool _hasNameFilter;
    private readonly bool _includeSelf;
    private XContainerDescendantsEnumerator _inner;
    private bool _hasInner;

    internal XmlDescendantsEnumerator(TEnumerator outer, XName? name, bool hasNameFilter, bool includeSelf)
    {
        _outer = outer;
        _name = name;
        _hasNameFilter = hasNameFilter;
        _includeSelf = includeSelf;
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

            _inner = new XContainerDescendantsEnumerator(container, _name, _hasNameFilter, _includeSelf);
            _hasInner = true;
        }
    }

    /// <inheritdoc />
    public void Dispose() => _outer.Dispose();
}
