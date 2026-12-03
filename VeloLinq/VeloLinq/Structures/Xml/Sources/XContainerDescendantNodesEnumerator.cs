using System.Xml.Linq;
using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Xml.Sources;

/// <summary>
/// Zero-allocation pre-order depth-first enumerator over descendant <see cref="XNode"/> instances of an <see cref="XContainer"/>.
/// </summary>
public struct XContainerDescendantNodesEnumerator : IVeloEnumerator<XNode>
{
    private readonly XContainer _root;
    private readonly bool _includeSelf;
    private XNode? _current;
    private bool _started;
    private bool _done;

    internal XContainerDescendantNodesEnumerator(XContainer root, bool includeSelf)
    {
        _root = root;
        _includeSelf = includeSelf;
        _current = null;
        _started = false;
        _done = false;
    }

    /// <inheritdoc />
    public readonly XNode Current => _current!;

    /// <inheritdoc />
    public bool MoveNext()
    {
        if (_done)
            return false;

        if (!_started)
        {
            _started = true;
            if (_includeSelf)
            {
                _current = _root;
                return true;
            }

            XNode? first = _root.FirstNode;
            if (first is null)
            {
                _done = true;
                return false;
            }

            _current = first;
            return true;
        }

        XNode? current = _current;
        if (current is null)
        {
            _done = true;
            return false;
        }

        if (ReferenceEquals(current, _root))
        {
            XNode? first = _root.FirstNode;
            if (first is null)
            {
                _current = null;
                _done = true;
                return false;
            }

            _current = first;
            return true;
        }

        if (current is XContainer childContainer && childContainer.FirstNode is XNode firstChild)
        {
            _current = firstChild;
            return true;
        }

        if (current.NextNode is XNode next)
        {
            _current = next;
            return true;
        }

        XElement? parent = current.Parent;
        while (parent is not null && !ReferenceEquals(parent, _root))
        {
            if (parent.NextNode is XNode parentNext)
            {
                _current = parentNext;
                return true;
            }

            parent = parent.Parent;
        }

        _current = null;
        _done = true;
        return false;
    }

    /// <inheritdoc />
    public readonly void Dispose()
    {
    }
}
