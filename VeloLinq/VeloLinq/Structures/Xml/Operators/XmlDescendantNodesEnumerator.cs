using System.Xml.Linq;
using VeloLinq.Interfaces;
using VeloLinq.Structures.Xml.Sources;

namespace VeloLinq.Structures.Xml.Operators;

/// <summary>
/// Value-type enumerator that flattens descendant <see cref="XNode"/> instances (optionally including self) across a sequence of <see cref="XContainer"/> items.
/// </summary>
/// <typeparam name="T">The <see cref="XContainer"/> subtype yielded by the outer sequence.</typeparam>
/// <typeparam name="TEnumerator">The enumerator type of the outer sequence.</typeparam>
public struct XmlDescendantNodesEnumerator<T, TEnumerator> : IVeloEnumerator<XNode>
    where T : XContainer
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private TEnumerator _outer;
    private readonly bool _includeSelf;
    private XContainerDescendantNodesEnumerator _inner;
    private bool _hasInner;

    internal XmlDescendantNodesEnumerator(TEnumerator outer, bool includeSelf)
    {
        _outer = outer;
        _includeSelf = includeSelf;
        _inner = default;
        _hasInner = false;
    }

    /// <inheritdoc />
    public readonly XNode Current => _inner.Current;

    /// <inheritdoc />
    public bool MoveNext()
    {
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

            _inner = new XContainerDescendantNodesEnumerator(container, _includeSelf);
            _hasInner = true;
        }
    }

    /// <inheritdoc />
    public void Dispose() => _outer.Dispose();
}
