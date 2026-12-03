using System.Xml.Linq;
using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Xml.Operators;

namespace VeloLinq.Extensions;

/// <summary>
/// Provides zero-allocation, value-type LINQ to XML sequence operators over <see cref="VeloSequence{T, TSource, TEnumerator}"/>,
/// matching all extension methods of <see cref="System.Xml.Linq.Extensions"/>.
/// </summary>
/// <example>
/// <code>
/// XDocument doc = XDocument.Parse("&lt;root&gt;&lt;item id='1'/&gt;&lt;item id='2'/&gt;&lt;/root&gt;");
///
/// string[] ids = doc.Root!
///     .VeloElements("item")
///     .Attributes("id")
///     .Select(static a =&gt; a.Value)
///     .ToArray(); // ["1", "2"]
/// </code>
/// </example>
public static partial class VeloXmlExtensions
{
    /// <summary>
    /// Returns a filtered collection of <see cref="XAttribute"/> attributes for every <see cref="XElement"/> in the source sequence.
    /// </summary>
    /// <typeparam name="TSource">The underlying source type.</typeparam>
    /// <typeparam name="TEnumerator">The underlying enumerator type.</typeparam>
    /// <param name="source">A sequence of <see cref="XElement"/> instances.</param>
    /// <returns>A <see cref="VeloSequence{T, TSource, TEnumerator}"/> containing the attributes of every element in <paramref name="source"/>.</returns>
    public static VeloSequence<XAttribute,
        XmlAttributesSource<TSource, TEnumerator>,
        XmlAttributesEnumerator<TEnumerator>>
        Attributes<TSource, TEnumerator>(this VeloSequence<XElement, TSource, TEnumerator> source)
        where TSource : struct, IVeloSource<XElement, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<XElement>
        => new(new XmlAttributesSource<TSource, TEnumerator>(source.Source, null, hasNameFilter: false));

    /// <summary>
    /// Returns a filtered collection of <see cref="XAttribute"/> attributes matching <paramref name="name"/> for every <see cref="XElement"/> in the source sequence.
    /// </summary>
    /// <typeparam name="TSource">The underlying source type.</typeparam>
    /// <typeparam name="TEnumerator">The underlying enumerator type.</typeparam>
    /// <param name="source">A sequence of <see cref="XElement"/> instances.</param>
    /// <param name="name">The <see cref="XName"/> to match, or <see langword="null"/> to yield an empty sequence.</param>
    /// <returns>A <see cref="VeloSequence{T, TSource, TEnumerator}"/> containing the matching attributes.</returns>
    public static VeloSequence<XAttribute,
        XmlAttributesSource<TSource, TEnumerator>,
        XmlAttributesEnumerator<TEnumerator>>
        Attributes<TSource, TEnumerator>(this VeloSequence<XElement, TSource, TEnumerator> source, XName? name)
        where TSource : struct, IVeloSource<XElement, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<XElement>
        => new(new XmlAttributesSource<TSource, TEnumerator>(source.Source, name, hasNameFilter: true));

    /// <summary>
    /// Returns a collection of ancestor <see cref="XElement"/> elements for every <see cref="XNode"/> in the source sequence.
    /// </summary>
    /// <typeparam name="T">The <see cref="XNode"/> subtype in the source sequence.</typeparam>
    /// <typeparam name="TSource">The underlying source type.</typeparam>
    /// <typeparam name="TEnumerator">The underlying enumerator type.</typeparam>
    /// <param name="source">A sequence of <see cref="XNode"/> instances.</param>
    /// <returns>A <see cref="VeloSequence{T, TSource, TEnumerator}"/> containing the ancestor elements of each node in <paramref name="source"/>.</returns>
    public static VeloSequence<XElement,
        XmlAncestorsSource<T, TSource, TEnumerator>,
        XmlAncestorsEnumerator<T, TEnumerator>>
        Ancestors<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source)
        where T : XNode
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => new(new XmlAncestorsSource<T, TSource, TEnumerator>(source.Source, null, hasNameFilter: false, includeSelf: false));

    /// <summary>
    /// Returns a collection of ancestor <see cref="XElement"/> elements matching <paramref name="name"/> for every <see cref="XNode"/> in the source sequence.
    /// </summary>
    /// <typeparam name="T">The <see cref="XNode"/> subtype in the source sequence.</typeparam>
    /// <typeparam name="TSource">The underlying source type.</typeparam>
    /// <typeparam name="TEnumerator">The underlying enumerator type.</typeparam>
    /// <param name="source">A sequence of <see cref="XNode"/> instances.</param>
    /// <param name="name">The <see cref="XName"/> to match, or <see langword="null"/> to yield an empty sequence.</param>
    /// <returns>A <see cref="VeloSequence{T, TSource, TEnumerator}"/> containing the matching ancestor elements.</returns>
    public static VeloSequence<XElement,
        XmlAncestorsSource<T, TSource, TEnumerator>,
        XmlAncestorsEnumerator<T, TEnumerator>>
        Ancestors<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, XName? name)
        where T : XNode
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => new(new XmlAncestorsSource<T, TSource, TEnumerator>(source.Source, name, hasNameFilter: true, includeSelf: false));

    /// <summary>
    /// Returns a collection of elements containing every <see cref="XElement"/> in <paramref name="source"/> and its ancestors.
    /// </summary>
    /// <typeparam name="TSource">The underlying source type.</typeparam>
    /// <typeparam name="TEnumerator">The underlying enumerator type.</typeparam>
    /// <param name="source">A sequence of <see cref="XElement"/> instances.</param>
    /// <returns>A <see cref="VeloSequence{T, TSource, TEnumerator}"/> containing each element and its ancestors.</returns>
    public static VeloSequence<XElement,
        XmlAncestorsSource<XElement, TSource, TEnumerator>,
        XmlAncestorsEnumerator<XElement, TEnumerator>>
        AncestorsAndSelf<TSource, TEnumerator>(this VeloSequence<XElement, TSource, TEnumerator> source)
        where TSource : struct, IVeloSource<XElement, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<XElement>
        => new(new XmlAncestorsSource<XElement, TSource, TEnumerator>(source.Source, null, hasNameFilter: false, includeSelf: true));

    /// <summary>
    /// Returns a collection of elements matching <paramref name="name"/> containing every matching <see cref="XElement"/> in <paramref name="source"/> and its matching ancestors.
    /// </summary>
    /// <typeparam name="TSource">The underlying source type.</typeparam>
    /// <typeparam name="TEnumerator">The underlying enumerator type.</typeparam>
    /// <param name="source">A sequence of <see cref="XElement"/> instances.</param>
    /// <param name="name">The <see cref="XName"/> to match, or <see langword="null"/> to yield an empty sequence.</param>
    /// <returns>A <see cref="VeloSequence{T, TSource, TEnumerator}"/> containing matching elements and ancestors.</returns>
    public static VeloSequence<XElement,
        XmlAncestorsSource<XElement, TSource, TEnumerator>,
        XmlAncestorsEnumerator<XElement, TEnumerator>>
        AncestorsAndSelf<TSource, TEnumerator>(this VeloSequence<XElement, TSource, TEnumerator> source, XName? name)
        where TSource : struct, IVeloSource<XElement, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<XElement>
        => new(new XmlAncestorsSource<XElement, TSource, TEnumerator>(source.Source, name, hasNameFilter: true, includeSelf: true));

    /// <summary>
    /// Returns a collection of child <see cref="XNode"/> instances for every <see cref="XContainer"/> in <paramref name="source"/>.
    /// </summary>
    /// <typeparam name="T">The <see cref="XContainer"/> subtype in the source sequence.</typeparam>
    /// <typeparam name="TSource">The underlying source type.</typeparam>
    /// <typeparam name="TEnumerator">The underlying enumerator type.</typeparam>
    /// <param name="source">A sequence of <see cref="XContainer"/> instances.</param>
    /// <returns>A <see cref="VeloSequence{T, TSource, TEnumerator}"/> containing the child nodes of each container in <paramref name="source"/>.</returns>
    public static VeloSequence<XNode,
        XmlNodesSource<T, TSource, TEnumerator>,
        XmlNodesEnumerator<T, TEnumerator>>
        Nodes<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source)
        where T : XContainer
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => new(new XmlNodesSource<T, TSource, TEnumerator>(source.Source));

    /// <summary>
    /// Returns a collection of descendant <see cref="XNode"/> instances for every <see cref="XContainer"/> in <paramref name="source"/>.
    /// </summary>
    /// <typeparam name="T">The <see cref="XContainer"/> subtype in the source sequence.</typeparam>
    /// <typeparam name="TSource">The underlying source type.</typeparam>
    /// <typeparam name="TEnumerator">The underlying enumerator type.</typeparam>
    /// <param name="source">A sequence of <see cref="XContainer"/> instances.</param>
    /// <returns>A <see cref="VeloSequence{T, TSource, TEnumerator}"/> containing the descendant nodes of each container in <paramref name="source"/>.</returns>
    public static VeloSequence<XNode,
        XmlDescendantNodesSource<T, TSource, TEnumerator>,
        XmlDescendantNodesEnumerator<T, TEnumerator>>
        DescendantNodes<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source)
        where T : XContainer
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => new(new XmlDescendantNodesSource<T, TSource, TEnumerator>(source.Source, includeSelf: false));

    /// <summary>
    /// Returns a collection of descendant <see cref="XElement"/> elements for every <see cref="XContainer"/> in <paramref name="source"/>.
    /// </summary>
    /// <typeparam name="T">The <see cref="XContainer"/> subtype in the source sequence.</typeparam>
    /// <typeparam name="TSource">The underlying source type.</typeparam>
    /// <typeparam name="TEnumerator">The underlying enumerator type.</typeparam>
    /// <param name="source">A sequence of <see cref="XContainer"/> instances.</param>
    /// <returns>A <see cref="VeloSequence{T, TSource, TEnumerator}"/> containing the descendant elements of each container in <paramref name="source"/>.</returns>
    public static VeloSequence<XElement,
        XmlDescendantsSource<T, TSource, TEnumerator>,
        XmlDescendantsEnumerator<T, TEnumerator>>
        Descendants<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source)
        where T : XContainer
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => new(new XmlDescendantsSource<T, TSource, TEnumerator>(source.Source, null, hasNameFilter: false, includeSelf: false));

    /// <summary>
    /// Returns a collection of descendant <see cref="XElement"/> elements matching <paramref name="name"/> for every <see cref="XContainer"/> in <paramref name="source"/>.
    /// </summary>
    /// <typeparam name="T">The <see cref="XContainer"/> subtype in the source sequence.</typeparam>
    /// <typeparam name="TSource">The underlying source type.</typeparam>
    /// <typeparam name="TEnumerator">The underlying enumerator type.</typeparam>
    /// <param name="source">A sequence of <see cref="XContainer"/> instances.</param>
    /// <param name="name">The <see cref="XName"/> to match, or <see langword="null"/> to yield an empty sequence.</param>
    /// <returns>A <see cref="VeloSequence{T, TSource, TEnumerator}"/> containing matching descendant elements.</returns>
    public static VeloSequence<XElement,
        XmlDescendantsSource<T, TSource, TEnumerator>,
        XmlDescendantsEnumerator<T, TEnumerator>>
        Descendants<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, XName? name)
        where T : XContainer
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => new(new XmlDescendantsSource<T, TSource, TEnumerator>(source.Source, name, hasNameFilter: true, includeSelf: false));

    /// <summary>
    /// Returns a collection containing every <see cref="XElement"/> in <paramref name="source"/> and all of its descendant nodes.
    /// </summary>
    /// <typeparam name="TSource">The underlying source type.</typeparam>
    /// <typeparam name="TEnumerator">The underlying enumerator type.</typeparam>
    /// <param name="source">A sequence of <see cref="XElement"/> instances.</param>
    /// <returns>A <see cref="VeloSequence{T, TSource, TEnumerator}"/> containing each element and its descendant nodes.</returns>
    public static VeloSequence<XNode,
        XmlDescendantNodesSource<XElement, TSource, TEnumerator>,
        XmlDescendantNodesEnumerator<XElement, TEnumerator>>
        DescendantNodesAndSelf<TSource, TEnumerator>(this VeloSequence<XElement, TSource, TEnumerator> source)
        where TSource : struct, IVeloSource<XElement, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<XElement>
        => new(new XmlDescendantNodesSource<XElement, TSource, TEnumerator>(source.Source, includeSelf: true));

    /// <summary>
    /// Returns a collection containing every <see cref="XElement"/> in <paramref name="source"/> and all of its descendant elements.
    /// </summary>
    /// <typeparam name="TSource">The underlying source type.</typeparam>
    /// <typeparam name="TEnumerator">The underlying enumerator type.</typeparam>
    /// <param name="source">A sequence of <see cref="XElement"/> instances.</param>
    /// <returns>A <see cref="VeloSequence{T, TSource, TEnumerator}"/> containing each element and its descendant elements.</returns>
    public static VeloSequence<XElement,
        XmlDescendantsSource<XElement, TSource, TEnumerator>,
        XmlDescendantsEnumerator<XElement, TEnumerator>>
        DescendantsAndSelf<TSource, TEnumerator>(this VeloSequence<XElement, TSource, TEnumerator> source)
        where TSource : struct, IVeloSource<XElement, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<XElement>
        => new(new XmlDescendantsSource<XElement, TSource, TEnumerator>(source.Source, null, hasNameFilter: false, includeSelf: true));

    /// <summary>
    /// Returns a collection matching <paramref name="name"/> containing every matching <see cref="XElement"/> in <paramref name="source"/> and its matching descendants.
    /// </summary>
    /// <typeparam name="TSource">The underlying source type.</typeparam>
    /// <typeparam name="TEnumerator">The underlying enumerator type.</typeparam>
    /// <param name="source">A sequence of <see cref="XElement"/> instances.</param>
    /// <param name="name">The <see cref="XName"/> to match, or <see langword="null"/> to yield an empty sequence.</param>
    /// <returns>A <see cref="VeloSequence{T, TSource, TEnumerator}"/> containing matching elements and descendant elements.</returns>
    public static VeloSequence<XElement,
        XmlDescendantsSource<XElement, TSource, TEnumerator>,
        XmlDescendantsEnumerator<XElement, TEnumerator>>
        DescendantsAndSelf<TSource, TEnumerator>(this VeloSequence<XElement, TSource, TEnumerator> source, XName? name)
        where TSource : struct, IVeloSource<XElement, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<XElement>
        => new(new XmlDescendantsSource<XElement, TSource, TEnumerator>(source.Source, name, hasNameFilter: true, includeSelf: true));

    /// <summary>
    /// Returns a collection of direct child <see cref="XElement"/> elements for every <see cref="XContainer"/> in <paramref name="source"/>.
    /// </summary>
    /// <typeparam name="T">The <see cref="XContainer"/> subtype in the source sequence.</typeparam>
    /// <typeparam name="TSource">The underlying source type.</typeparam>
    /// <typeparam name="TEnumerator">The underlying enumerator type.</typeparam>
    /// <param name="source">A sequence of <see cref="XContainer"/> instances.</param>
    /// <returns>A <see cref="VeloSequence{T, TSource, TEnumerator}"/> containing the child elements of each container in <paramref name="source"/>.</returns>
    public static VeloSequence<XElement,
        XmlElementsSource<T, TSource, TEnumerator>,
        XmlElementsEnumerator<T, TEnumerator>>
        Elements<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source)
        where T : XContainer
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => new(new XmlElementsSource<T, TSource, TEnumerator>(source.Source, null, hasNameFilter: false));

    /// <summary>
    /// Returns a collection of direct child <see cref="XElement"/> elements matching <paramref name="name"/> for every <see cref="XContainer"/> in <paramref name="source"/>.
    /// </summary>
    /// <typeparam name="T">The <see cref="XContainer"/> subtype in the source sequence.</typeparam>
    /// <typeparam name="TSource">The underlying source type.</typeparam>
    /// <typeparam name="TEnumerator">The underlying enumerator type.</typeparam>
    /// <param name="source">A sequence of <see cref="XContainer"/> instances.</param>
    /// <param name="name">The <see cref="XName"/> to match, or <see langword="null"/> to yield an empty sequence.</param>
    /// <returns>A <see cref="VeloSequence{T, TSource, TEnumerator}"/> containing matching child elements.</returns>
    public static VeloSequence<XElement,
        XmlElementsSource<T, TSource, TEnumerator>,
        XmlElementsEnumerator<T, TEnumerator>>
        Elements<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, XName? name)
        where T : XContainer
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => new(new XmlElementsSource<T, TSource, TEnumerator>(source.Source, name, hasNameFilter: true));

    /// <summary>
    /// Returns a collection of <see cref="XNode"/> instances sorted in XML document order using pooled buffers.
    /// </summary>
    /// <typeparam name="T">The <see cref="XNode"/> subtype in the source sequence.</typeparam>
    /// <typeparam name="TSource">The underlying source type.</typeparam>
    /// <typeparam name="TEnumerator">The underlying enumerator type.</typeparam>
    /// <param name="source">A sequence of <see cref="XNode"/> instances to sort in document order.</param>
    /// <returns>A <see cref="VeloSequence{T, TSource, TEnumerator}"/> yielding the nodes in document order.</returns>
    public static VeloSequence<T,
        XmlInDocumentOrderSource<T, TSource, TEnumerator>,
        XmlInDocumentOrderEnumerator<T, TEnumerator>>
        InDocumentOrder<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source)
        where T : XNode
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => new(new XmlInDocumentOrderSource<T, TSource, TEnumerator>(source.Source));

    /// <summary>
    /// Removes every <see cref="XAttribute"/> in <paramref name="source"/> from its parent <see cref="XElement"/> using snapshot semantics.
    /// </summary>
    /// <typeparam name="TSource">The underlying source type.</typeparam>
    /// <typeparam name="TEnumerator">The underlying enumerator type.</typeparam>
    /// <param name="source">A sequence of <see cref="XAttribute"/> instances to remove.</param>
    public static void Remove<TSource, TEnumerator>(this VeloSequence<XAttribute, TSource, TEnumerator> source)
        where TSource : struct, IVeloSource<XAttribute, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<XAttribute>
        => VeloXmlTerminals.RemoveAttributes(source);

    /// <summary>
    /// Removes every <see cref="XNode"/> in <paramref name="source"/> from its parent <see cref="XContainer"/> using snapshot semantics.
    /// </summary>
    /// <typeparam name="T">The <see cref="XNode"/> subtype in the source sequence.</typeparam>
    /// <typeparam name="TSource">The underlying source type.</typeparam>
    /// <typeparam name="TEnumerator">The underlying enumerator type.</typeparam>
    /// <param name="source">A sequence of <see cref="XNode"/> instances to remove.</param>
    public static void Remove<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source)
        where T : XNode
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => VeloXmlTerminals.RemoveNodes(source);
}
