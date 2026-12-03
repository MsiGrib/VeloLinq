using System.Xml.Linq;
using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Xml.Operators;

/// <summary>
/// Represents a sequence source that yields <see cref="XNode"/> elements sorted in XML document order.
/// </summary>
/// <typeparam name="T">The <see cref="XNode"/> subtype of elements in the sequence.</typeparam>
/// <typeparam name="TSource">The underlying source type.</typeparam>
/// <typeparam name="TEnumerator">The underlying enumerator type.</typeparam>
public readonly struct XmlInDocumentOrderSource<T, TSource, TEnumerator>
    : IVeloSource<T, XmlInDocumentOrderEnumerator<T, TEnumerator>>
    where T : XNode
    where TSource : struct, IVeloSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;

    /// <inheritdoc />
    public SequenceInfo Info
    {
        get
        {
            SequenceInfo info = _source.Info;
            return new SequenceInfo(info.ExactCount, info.UpperBound, false, info.IsKnownEmpty, false);
        }
    }

    internal XmlInDocumentOrderSource(TSource source)
        => _source = source;

    /// <inheritdoc />
    public XmlInDocumentOrderEnumerator<T, TEnumerator> GetEnumerator()
    {
        SequenceInfo info = _source.Info;
        int capacity = info.ExactCount ?? info.UpperBound ?? 16;
        return new XmlInDocumentOrderEnumerator<T, TEnumerator>(_source.GetEnumerator(), capacity);
    }

    /// <inheritdoc />
    public int Count() => _source.Count();
}
