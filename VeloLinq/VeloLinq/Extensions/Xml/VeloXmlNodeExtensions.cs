using System.Xml.Linq;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Xml.Sources;

namespace VeloLinq.Extensions;

/// <summary>
/// Provides zero-allocation, value-type axis entry points directly on <see cref="XContainer"/>, <see cref="XElement"/>, and <see cref="XNode"/>.
/// </summary>
/// <example>
/// <code>
/// XDocument doc = XDocument.Parse("&lt;catalog&gt;&lt;book price='10'/&gt;&lt;book price='25'/&gt;&lt;/catalog&gt;");
///
/// int total = doc.Root!
///     .VeloDescendants("book")
///     .Attributes("price")
///     .Select(static a =&gt; int.Parse(a.Value))
///     .Sum(); // 35
/// </code>
/// </example>
public static class VeloXmlNodeExtensions
{
    /// <summary>
    /// Returns a zero-allocation sequence of the child <see cref="XNode"/> instances of <paramref name="container"/>.
    /// </summary>
    /// <param name="container">The <see cref="XContainer"/> whose child nodes to enumerate.</param>
    /// <returns>A <see cref="VeloSequence{T, TSource, TEnumerator}"/> of child nodes.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="container"/> is <see langword="null"/>.</exception>
    public static VeloSequence<XNode, XContainerNodesSource, XContainerNodesEnumerator>
        VeloNodes(this XContainer container)
    {
        ArgumentNullException.ThrowIfNull(container);
        return new(new XContainerNodesSource(container));
    }

    /// <summary>
    /// Returns a zero-allocation sequence of the descendant <see cref="XNode"/> instances of <paramref name="container"/>.
    /// </summary>
    /// <param name="container">The <see cref="XContainer"/> whose descendant nodes to enumerate.</param>
    /// <returns>A <see cref="VeloSequence{T, TSource, TEnumerator}"/> of descendant nodes.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="container"/> is <see langword="null"/>.</exception>
    public static VeloSequence<XNode, XContainerDescendantNodesSource, XContainerDescendantNodesEnumerator>
        VeloDescendantNodes(this XContainer container)
    {
        ArgumentNullException.ThrowIfNull(container);
        return new(new XContainerDescendantNodesSource(container, includeSelf: false));
    }

    /// <summary>
    /// Returns a zero-allocation sequence of the child <see cref="XElement"/> elements of <paramref name="container"/>.
    /// </summary>
    /// <param name="container">The <see cref="XContainer"/> whose child elements to enumerate.</param>
    /// <returns>A <see cref="VeloSequence{T, TSource, TEnumerator}"/> of child elements.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="container"/> is <see langword="null"/>.</exception>
    public static VeloSequence<XElement, XContainerElementsSource, XContainerElementsEnumerator>
        VeloElements(this XContainer container)
    {
        ArgumentNullException.ThrowIfNull(container);
        return new(new XContainerElementsSource(container, null, hasNameFilter: false));
    }

    /// <summary>
    /// Returns a zero-allocation sequence of the child <see cref="XElement"/> elements of <paramref name="container"/> matching <paramref name="name"/>.
    /// </summary>
    /// <param name="container">The <see cref="XContainer"/> whose child elements to enumerate.</param>
    /// <param name="name">The <see cref="XName"/> to match, or <see langword="null"/> to yield an empty sequence.</param>
    /// <returns>A <see cref="VeloSequence{T, TSource, TEnumerator}"/> of matching child elements.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="container"/> is <see langword="null"/>.</exception>
    public static VeloSequence<XElement, XContainerElementsSource, XContainerElementsEnumerator>
        VeloElements(this XContainer container, XName? name)
    {
        ArgumentNullException.ThrowIfNull(container);
        return new(new XContainerElementsSource(container, name, hasNameFilter: true));
    }

    /// <summary>
    /// Returns a zero-allocation sequence of the descendant <see cref="XElement"/> elements of <paramref name="container"/>.
    /// </summary>
    /// <param name="container">The <see cref="XContainer"/> whose descendant elements to enumerate.</param>
    /// <returns>A <see cref="VeloSequence{T, TSource, TEnumerator}"/> of descendant elements.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="container"/> is <see langword="null"/>.</exception>
    public static VeloSequence<XElement, XContainerDescendantsSource, XContainerDescendantsEnumerator>
        VeloDescendants(this XContainer container)
    {
        ArgumentNullException.ThrowIfNull(container);
        return new(new XContainerDescendantsSource(container, null, hasNameFilter: false, includeSelf: false));
    }

    /// <summary>
    /// Returns a zero-allocation sequence of the descendant <see cref="XElement"/> elements of <paramref name="container"/> matching <paramref name="name"/>.
    /// </summary>
    /// <param name="container">The <see cref="XContainer"/> whose descendant elements to enumerate.</param>
    /// <param name="name">The <see cref="XName"/> to match, or <see langword="null"/> to yield an empty sequence.</param>
    /// <returns>A <see cref="VeloSequence{T, TSource, TEnumerator}"/> of matching descendant elements.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="container"/> is <see langword="null"/>.</exception>
    public static VeloSequence<XElement, XContainerDescendantsSource, XContainerDescendantsEnumerator>
        VeloDescendants(this XContainer container, XName? name)
    {
        ArgumentNullException.ThrowIfNull(container);
        return new(new XContainerDescendantsSource(container, name, hasNameFilter: true, includeSelf: false));
    }

    /// <summary>
    /// Returns a zero-allocation sequence containing <paramref name="element"/> and its ancestor <see cref="XElement"/> elements.
    /// </summary>
    /// <param name="element">The starting <see cref="XElement"/>.</param>
    /// <returns>A <see cref="VeloSequence{T, TSource, TEnumerator}"/> containing <paramref name="element"/> and its ancestors.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="element"/> is <see langword="null"/>.</exception>
    public static VeloSequence<XElement, XNodeAncestorsSource, XNodeAncestorsEnumerator>
        VeloAncestorsAndSelf(this XElement element)
    {
        ArgumentNullException.ThrowIfNull(element);
        return new(new XNodeAncestorsSource(element, null, hasNameFilter: false, includeSelf: true));
    }

    /// <summary>
    /// Returns a zero-allocation sequence matching <paramref name="name"/> containing <paramref name="element"/> and its matching ancestors.
    /// </summary>
    /// <param name="element">The starting <see cref="XElement"/>.</param>
    /// <param name="name">The <see cref="XName"/> to match, or <see langword="null"/> to yield an empty sequence.</param>
    /// <returns>A <see cref="VeloSequence{T, TSource, TEnumerator}"/> containing matching elements.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="element"/> is <see langword="null"/>.</exception>
    public static VeloSequence<XElement, XNodeAncestorsSource, XNodeAncestorsEnumerator>
        VeloAncestorsAndSelf(this XElement element, XName? name)
    {
        ArgumentNullException.ThrowIfNull(element);
        return new(new XNodeAncestorsSource(element, name, hasNameFilter: true, includeSelf: true));
    }

    /// <summary>
    /// Returns a zero-allocation sequence of the <see cref="XAttribute"/> attributes of <paramref name="element"/>.
    /// </summary>
    /// <param name="element">The <see cref="XElement"/> whose attributes to enumerate.</param>
    /// <returns>A <see cref="VeloSequence{T, TSource, TEnumerator}"/> of attributes.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="element"/> is <see langword="null"/>.</exception>
    public static VeloSequence<XAttribute, XElementAttributesSource, XElementAttributesEnumerator>
        VeloAttributes(this XElement element)
    {
        ArgumentNullException.ThrowIfNull(element);
        return new(new XElementAttributesSource(element, null, hasNameFilter: false));
    }

    /// <summary>
    /// Returns a zero-allocation sequence of the <see cref="XAttribute"/> attributes of <paramref name="element"/> matching <paramref name="name"/>.
    /// </summary>
    /// <param name="element">The <see cref="XElement"/> whose attributes to enumerate.</param>
    /// <param name="name">The <see cref="XName"/> to match, or <see langword="null"/> to yield an empty sequence.</param>
    /// <returns>A <see cref="VeloSequence{T, TSource, TEnumerator}"/> of matching attributes.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="element"/> is <see langword="null"/>.</exception>
    public static VeloSequence<XAttribute, XElementAttributesSource, XElementAttributesEnumerator>
        VeloAttributes(this XElement element, XName? name)
    {
        ArgumentNullException.ThrowIfNull(element);
        return new(new XElementAttributesSource(element, name, hasNameFilter: true));
    }

    /// <summary>
    /// Returns a zero-allocation sequence containing <paramref name="element"/> and all of its descendant <see cref="XNode"/> instances.
    /// </summary>
    /// <param name="element">The starting <see cref="XElement"/>.</param>
    /// <returns>A <see cref="VeloSequence{T, TSource, TEnumerator}"/> containing <paramref name="element"/> and its descendant nodes.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="element"/> is <see langword="null"/>.</exception>
    public static VeloSequence<XNode, XContainerDescendantNodesSource, XContainerDescendantNodesEnumerator>
        VeloDescendantNodesAndSelf(this XElement element)
    {
        ArgumentNullException.ThrowIfNull(element);
        return new(new XContainerDescendantNodesSource(element, includeSelf: true));
    }

    /// <summary>
    /// Returns a zero-allocation sequence containing <paramref name="element"/> and all of its descendant <see cref="XElement"/> instances.
    /// </summary>
    /// <param name="element">The starting <see cref="XElement"/>.</param>
    /// <returns>A <see cref="VeloSequence{T, TSource, TEnumerator}"/> containing <paramref name="element"/> and its descendant elements.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="element"/> is <see langword="null"/>.</exception>
    public static VeloSequence<XElement, XContainerDescendantsSource, XContainerDescendantsEnumerator>
        VeloDescendantsAndSelf(this XElement element)
    {
        ArgumentNullException.ThrowIfNull(element);
        return new(new XContainerDescendantsSource(element, null, hasNameFilter: false, includeSelf: true));
    }

    /// <summary>
    /// Returns a zero-allocation sequence matching <paramref name="name"/> containing <paramref name="element"/> and its matching descendant elements.
    /// </summary>
    /// <param name="element">The starting <see cref="XElement"/>.</param>
    /// <param name="name">The <see cref="XName"/> to match, or <see langword="null"/> to yield an empty sequence.</param>
    /// <returns>A <see cref="VeloSequence{T, TSource, TEnumerator}"/> containing matching elements.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="element"/> is <see langword="null"/>.</exception>
    public static VeloSequence<XElement, XContainerDescendantsSource, XContainerDescendantsEnumerator>
        VeloDescendantsAndSelf(this XElement element, XName? name)
    {
        ArgumentNullException.ThrowIfNull(element);
        return new(new XContainerDescendantsSource(element, name, hasNameFilter: true, includeSelf: true));
    }

    /// <summary>
    /// Returns a zero-allocation sequence of ancestor <see cref="XElement"/> elements of <paramref name="node"/>.
    /// </summary>
    /// <param name="node">The <see cref="XNode"/> whose ancestors to enumerate.</param>
    /// <returns>A <see cref="VeloSequence{T, TSource, TEnumerator}"/> of ancestor elements.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="node"/> is <see langword="null"/>.</exception>
    public static VeloSequence<XElement, XNodeAncestorsSource, XNodeAncestorsEnumerator>
        VeloAncestors(this XNode node)
    {
        ArgumentNullException.ThrowIfNull(node);
        return new(new XNodeAncestorsSource(node, null, hasNameFilter: false, includeSelf: false));
    }

    /// <summary>
    /// Returns a zero-allocation sequence of ancestor <see cref="XElement"/> elements of <paramref name="node"/> matching <paramref name="name"/>.
    /// </summary>
    /// <param name="node">The <see cref="XNode"/> whose ancestors to enumerate.</param>
    /// <param name="name">The <see cref="XName"/> to match, or <see langword="null"/> to yield an empty sequence.</param>
    /// <returns>A <see cref="VeloSequence{T, TSource, TEnumerator}"/> of matching ancestor elements.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="node"/> is <see langword="null"/>.</exception>
    public static VeloSequence<XElement, XNodeAncestorsSource, XNodeAncestorsEnumerator>
        VeloAncestors(this XNode node, XName? name)
    {
        ArgumentNullException.ThrowIfNull(node);
        return new(new XNodeAncestorsSource(node, name, hasNameFilter: true, includeSelf: false));
    }

    /// <summary>
    /// Returns a zero-allocation sequence of sibling <see cref="XNode"/> instances after <paramref name="node"/> in document order.
    /// </summary>
    /// <param name="node">The reference <see cref="XNode"/>.</param>
    /// <returns>A <see cref="VeloSequence{T, TSource, TEnumerator}"/> of sibling nodes after <paramref name="node"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="node"/> is <see langword="null"/>.</exception>
    public static VeloSequence<XNode, XNodeSiblingNodesSource, XNodeSiblingNodesEnumerator>
        VeloNodesAfterSelf(this XNode node)
    {
        ArgumentNullException.ThrowIfNull(node);
        return new(new XNodeSiblingNodesSource(node, beforeSelf: false));
    }

    /// <summary>
    /// Returns a zero-allocation sequence of sibling <see cref="XNode"/> instances before <paramref name="node"/> in document order.
    /// </summary>
    /// <param name="node">The reference <see cref="XNode"/>.</param>
    /// <returns>A <see cref="VeloSequence{T, TSource, TEnumerator}"/> of sibling nodes before <paramref name="node"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="node"/> is <see langword="null"/>.</exception>
    public static VeloSequence<XNode, XNodeSiblingNodesSource, XNodeSiblingNodesEnumerator>
        VeloNodesBeforeSelf(this XNode node)
    {
        ArgumentNullException.ThrowIfNull(node);
        return new(new XNodeSiblingNodesSource(node, beforeSelf: true));
    }

    /// <summary>
    /// Returns a zero-allocation sequence of sibling <see cref="XElement"/> elements after <paramref name="node"/> in document order.
    /// </summary>
    /// <param name="node">The reference <see cref="XNode"/>.</param>
    /// <returns>A <see cref="VeloSequence{T, TSource, TEnumerator}"/> of sibling elements after <paramref name="node"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="node"/> is <see langword="null"/>.</exception>
    public static VeloSequence<XElement, XNodeSiblingElementsSource, XNodeSiblingElementsEnumerator>
        VeloElementsAfterSelf(this XNode node)
    {
        ArgumentNullException.ThrowIfNull(node);
        return new(new XNodeSiblingElementsSource(node, null, hasNameFilter: false, beforeSelf: false));
    }

    /// <summary>
    /// Returns a zero-allocation sequence of sibling <see cref="XElement"/> elements after <paramref name="node"/> matching <paramref name="name"/>.
    /// </summary>
    /// <param name="node">The reference <see cref="XNode"/>.</param>
    /// <param name="name">The <see cref="XName"/> to match, or <see langword="null"/> to yield an empty sequence.</param>
    /// <returns>A <see cref="VeloSequence{T, TSource, TEnumerator}"/> of matching sibling elements after <paramref name="node"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="node"/> is <see langword="null"/>.</exception>
    public static VeloSequence<XElement, XNodeSiblingElementsSource, XNodeSiblingElementsEnumerator>
        VeloElementsAfterSelf(this XNode node, XName? name)
    {
        ArgumentNullException.ThrowIfNull(node);
        return new(new XNodeSiblingElementsSource(node, name, hasNameFilter: true, beforeSelf: false));
    }

    /// <summary>
    /// Returns a zero-allocation sequence of sibling <see cref="XElement"/> elements before <paramref name="node"/> in document order.
    /// </summary>
    /// <param name="node">The reference <see cref="XNode"/>.</param>
    /// <returns>A <see cref="VeloSequence{T, TSource, TEnumerator}"/> of sibling elements before <paramref name="node"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="node"/> is <see langword="null"/>.</exception>
    public static VeloSequence<XElement, XNodeSiblingElementsSource, XNodeSiblingElementsEnumerator>
        VeloElementsBeforeSelf(this XNode node)
    {
        ArgumentNullException.ThrowIfNull(node);
        return new(new XNodeSiblingElementsSource(node, null, hasNameFilter: false, beforeSelf: true));
    }

    /// <summary>
    /// Returns a zero-allocation sequence of sibling <see cref="XElement"/> elements before <paramref name="node"/> matching <paramref name="name"/>.
    /// </summary>
    /// <param name="node">The reference <see cref="XNode"/>.</param>
    /// <param name="name">The <see cref="XName"/> to match, or <see langword="null"/> to yield an empty sequence.</param>
    /// <returns>A <see cref="VeloSequence{T, TSource, TEnumerator}"/> of matching sibling elements before <paramref name="node"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="node"/> is <see langword="null"/>.</exception>
    public static VeloSequence<XElement, XNodeSiblingElementsSource, XNodeSiblingElementsEnumerator>
        VeloElementsBeforeSelf(this XNode node, XName? name)
    {
        ArgumentNullException.ThrowIfNull(node);
        return new(new XNodeSiblingElementsSource(node, name, hasNameFilter: true, beforeSelf: true));
    }
}
