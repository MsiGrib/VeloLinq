using System.Xml.Linq;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Sources;
using VeloLinq.Structures.Xml.Operators;

namespace VeloLinq.Extensions;

/// <summary>
/// Provides static entry points for <see cref="System.Xml.Linq.Extensions"/>-compatible queries over <see cref="IEnumerable{T}"/>
/// returning value-type <see cref="VeloSequence{T, TSource, TEnumerator}"/> pipelines without colliding with <see cref="System.Xml.Linq.Extensions"/>.
/// </summary>
/// <example>
/// <code>
/// XElement[] items = VeloXml.Descendants(roots, "item").ToArray();
/// </code>
/// </example>
public static class VeloXml
{
    /// <summary>
    /// Returns a collection of <see cref="XAttribute"/> attributes for every <see cref="XElement"/> in <paramref name="source"/>.
    /// </summary>
    /// <param name="source">An <see cref="IEnumerable{T}"/> of <see cref="XElement"/> instances.</param>
    /// <returns>A <see cref="VeloSequence{T, TSource, TEnumerator}"/> of attributes.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="source"/> is <see langword="null"/>.</exception>
    public static VeloSequence<XAttribute,
        XmlAttributesSource<EnumerableSource<XElement>, EnumerableEnumerator<XElement>>,
        XmlAttributesEnumerator<EnumerableEnumerator<XElement>>>
        Attributes(IEnumerable<XElement> source)
    {
        ArgumentNullException.ThrowIfNull(source);
        return source.AsVelo().Attributes();
    }

    /// <summary>
    /// Returns a collection of <see cref="XAttribute"/> attributes matching <paramref name="name"/> for every <see cref="XElement"/> in <paramref name="source"/>.
    /// </summary>
    /// <param name="source">An <see cref="IEnumerable{T}"/> of <see cref="XElement"/> instances.</param>
    /// <param name="name">The <see cref="XName"/> to match, or <see langword="null"/> to yield an empty sequence.</param>
    /// <returns>A <see cref="VeloSequence{T, TSource, TEnumerator}"/> of matching attributes.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="source"/> is <see langword="null"/>.</exception>
    public static VeloSequence<XAttribute,
        XmlAttributesSource<EnumerableSource<XElement>, EnumerableEnumerator<XElement>>,
        XmlAttributesEnumerator<EnumerableEnumerator<XElement>>>
        Attributes(IEnumerable<XElement> source, XName? name)
    {
        ArgumentNullException.ThrowIfNull(source);
        return source.AsVelo().Attributes(name);
    }

    /// <summary>
    /// Returns a collection of ancestor <see cref="XElement"/> elements for every <see cref="XNode"/> in <paramref name="source"/>.
    /// </summary>
    /// <typeparam name="T">The <see cref="XNode"/> subtype in <paramref name="source"/>.</typeparam>
    /// <param name="source">An <see cref="IEnumerable{T}"/> of <see cref="XNode"/> instances.</param>
    /// <returns>A <see cref="VeloSequence{T, TSource, TEnumerator}"/> of ancestor elements.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="source"/> is <see langword="null"/>.</exception>
    public static VeloSequence<XElement,
        XmlAncestorsSource<T, EnumerableSource<T>, EnumerableEnumerator<T>>,
        XmlAncestorsEnumerator<T, EnumerableEnumerator<T>>>
        Ancestors<T>(IEnumerable<T> source)
        where T : XNode
    {
        ArgumentNullException.ThrowIfNull(source);
        return source.AsVelo().Ancestors();
    }

    /// <summary>
    /// Returns a collection of ancestor <see cref="XElement"/> elements matching <paramref name="name"/> for every <see cref="XNode"/> in <paramref name="source"/>.
    /// </summary>
    /// <typeparam name="T">The <see cref="XNode"/> subtype in <paramref name="source"/>.</typeparam>
    /// <param name="source">An <see cref="IEnumerable{T}"/> of <see cref="XNode"/> instances.</param>
    /// <param name="name">The <see cref="XName"/> to match, or <see langword="null"/> to yield an empty sequence.</param>
    /// <returns>A <see cref="VeloSequence{T, TSource, TEnumerator}"/> of matching ancestor elements.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="source"/> is <see langword="null"/>.</exception>
    public static VeloSequence<XElement,
        XmlAncestorsSource<T, EnumerableSource<T>, EnumerableEnumerator<T>>,
        XmlAncestorsEnumerator<T, EnumerableEnumerator<T>>>
        Ancestors<T>(IEnumerable<T> source, XName? name)
        where T : XNode
    {
        ArgumentNullException.ThrowIfNull(source);
        return source.AsVelo().Ancestors(name);
    }

    /// <summary>
    /// Returns a collection containing every <see cref="XElement"/> in <paramref name="source"/> and its ancestor elements.
    /// </summary>
    /// <param name="source">An <see cref="IEnumerable{T}"/> of <see cref="XElement"/> instances.</param>
    /// <returns>A <see cref="VeloSequence{T, TSource, TEnumerator}"/> containing each element and its ancestors.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="source"/> is <see langword="null"/>.</exception>
    public static VeloSequence<XElement,
        XmlAncestorsSource<XElement, EnumerableSource<XElement>, EnumerableEnumerator<XElement>>,
        XmlAncestorsEnumerator<XElement, EnumerableEnumerator<XElement>>>
        AncestorsAndSelf(IEnumerable<XElement> source)
    {
        ArgumentNullException.ThrowIfNull(source);
        return source.AsVelo().AncestorsAndSelf();
    }

    /// <summary>
    /// Returns a collection matching <paramref name="name"/> containing every matching <see cref="XElement"/> in <paramref name="source"/> and its matching ancestors.
    /// </summary>
    /// <param name="source">An <see cref="IEnumerable{T}"/> of <see cref="XElement"/> instances.</param>
    /// <param name="name">The <see cref="XName"/> to match, or <see langword="null"/> to yield an empty sequence.</param>
    /// <returns>A <see cref="VeloSequence{T, TSource, TEnumerator}"/> of matching elements.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="source"/> is <see langword="null"/>.</exception>
    public static VeloSequence<XElement,
        XmlAncestorsSource<XElement, EnumerableSource<XElement>, EnumerableEnumerator<XElement>>,
        XmlAncestorsEnumerator<XElement, EnumerableEnumerator<XElement>>>
        AncestorsAndSelf(IEnumerable<XElement> source, XName? name)
    {
        ArgumentNullException.ThrowIfNull(source);
        return source.AsVelo().AncestorsAndSelf(name);
    }

    /// <summary>
    /// Returns a collection of child <see cref="XNode"/> instances for every <see cref="XContainer"/> in <paramref name="source"/>.
    /// </summary>
    /// <typeparam name="T">The <see cref="XContainer"/> subtype in <paramref name="source"/>.</typeparam>
    /// <param name="source">An <see cref="IEnumerable{T}"/> of <see cref="XContainer"/> instances.</param>
    /// <returns>A <see cref="VeloSequence{T, TSource, TEnumerator}"/> of child nodes.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="source"/> is <see langword="null"/>.</exception>
    public static VeloSequence<XNode,
        XmlNodesSource<T, EnumerableSource<T>, EnumerableEnumerator<T>>,
        XmlNodesEnumerator<T, EnumerableEnumerator<T>>>
        Nodes<T>(IEnumerable<T> source)
        where T : XContainer
    {
        ArgumentNullException.ThrowIfNull(source);
        return source.AsVelo().Nodes();
    }

    /// <summary>
    /// Returns a collection of descendant <see cref="XNode"/> instances for every <see cref="XContainer"/> in <paramref name="source"/>.
    /// </summary>
    /// <typeparam name="T">The <see cref="XContainer"/> subtype in <paramref name="source"/>.</typeparam>
    /// <param name="source">An <see cref="IEnumerable{T}"/> of <see cref="XContainer"/> instances.</param>
    /// <returns>A <see cref="VeloSequence{T, TSource, TEnumerator}"/> of descendant nodes.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="source"/> is <see langword="null"/>.</exception>
    public static VeloSequence<XNode,
        XmlDescendantNodesSource<T, EnumerableSource<T>, EnumerableEnumerator<T>>,
        XmlDescendantNodesEnumerator<T, EnumerableEnumerator<T>>>
        DescendantNodes<T>(IEnumerable<T> source)
        where T : XContainer
    {
        ArgumentNullException.ThrowIfNull(source);
        return source.AsVelo().DescendantNodes();
    }

    /// <summary>
    /// Returns a collection of descendant <see cref="XElement"/> elements for every <see cref="XContainer"/> in <paramref name="source"/>.
    /// </summary>
    /// <typeparam name="T">The <see cref="XContainer"/> subtype in <paramref name="source"/>.</typeparam>
    /// <param name="source">An <see cref="IEnumerable{T}"/> of <see cref="XContainer"/> instances.</param>
    /// <returns>A <see cref="VeloSequence{T, TSource, TEnumerator}"/> of descendant elements.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="source"/> is <see langword="null"/>.</exception>
    public static VeloSequence<XElement,
        XmlDescendantsSource<T, EnumerableSource<T>, EnumerableEnumerator<T>>,
        XmlDescendantsEnumerator<T, EnumerableEnumerator<T>>>
        Descendants<T>(IEnumerable<T> source)
        where T : XContainer
    {
        ArgumentNullException.ThrowIfNull(source);
        return source.AsVelo().Descendants();
    }

    /// <summary>
    /// Returns a collection of descendant <see cref="XElement"/> elements matching <paramref name="name"/> for every <see cref="XContainer"/> in <paramref name="source"/>.
    /// </summary>
    /// <typeparam name="T">The <see cref="XContainer"/> subtype in <paramref name="source"/>.</typeparam>
    /// <param name="source">An <see cref="IEnumerable{T}"/> of <see cref="XContainer"/> instances.</param>
    /// <param name="name">The <see cref="XName"/> to match, or <see langword="null"/> to yield an empty sequence.</param>
    /// <returns>A <see cref="VeloSequence{T, TSource, TEnumerator}"/> of matching descendant elements.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="source"/> is <see langword="null"/>.</exception>
    public static VeloSequence<XElement,
        XmlDescendantsSource<T, EnumerableSource<T>, EnumerableEnumerator<T>>,
        XmlDescendantsEnumerator<T, EnumerableEnumerator<T>>>
        Descendants<T>(IEnumerable<T> source, XName? name)
        where T : XContainer
    {
        ArgumentNullException.ThrowIfNull(source);
        return source.AsVelo().Descendants(name);
    }

    /// <summary>
    /// Returns a collection containing every <see cref="XElement"/> in <paramref name="source"/> and all of its descendant nodes.
    /// </summary>
    /// <param name="source">An <see cref="IEnumerable{T}"/> of <see cref="XElement"/> instances.</param>
    /// <returns>A <see cref="VeloSequence{T, TSource, TEnumerator}"/> containing each element and its descendant nodes.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="source"/> is <see langword="null"/>.</exception>
    public static VeloSequence<XNode,
        XmlDescendantNodesSource<XElement, EnumerableSource<XElement>, EnumerableEnumerator<XElement>>,
        XmlDescendantNodesEnumerator<XElement, EnumerableEnumerator<XElement>>>
        DescendantNodesAndSelf(IEnumerable<XElement> source)
    {
        ArgumentNullException.ThrowIfNull(source);
        return source.AsVelo().DescendantNodesAndSelf();
    }

    /// <summary>
    /// Returns a collection containing every <see cref="XElement"/> in <paramref name="source"/> and all of its descendant elements.
    /// </summary>
    /// <param name="source">An <see cref="IEnumerable{T}"/> of <see cref="XElement"/> instances.</param>
    /// <returns>A <see cref="VeloSequence{T, TSource, TEnumerator}"/> containing each element and its descendant elements.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="source"/> is <see langword="null"/>.</exception>
    public static VeloSequence<XElement,
        XmlDescendantsSource<XElement, EnumerableSource<XElement>, EnumerableEnumerator<XElement>>,
        XmlDescendantsEnumerator<XElement, EnumerableEnumerator<XElement>>>
        DescendantsAndSelf(IEnumerable<XElement> source)
    {
        ArgumentNullException.ThrowIfNull(source);
        return source.AsVelo().DescendantsAndSelf();
    }

    /// <summary>
    /// Returns a collection matching <paramref name="name"/> containing every matching <see cref="XElement"/> in <paramref name="source"/> and its matching descendants.
    /// </summary>
    /// <param name="source">An <see cref="IEnumerable{T}"/> of <see cref="XElement"/> instances.</param>
    /// <param name="name">The <see cref="XName"/> to match, or <see langword="null"/> to yield an empty sequence.</param>
    /// <returns>A <see cref="VeloSequence{T, TSource, TEnumerator}"/> of matching elements.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="source"/> is <see langword="null"/>.</exception>
    public static VeloSequence<XElement,
        XmlDescendantsSource<XElement, EnumerableSource<XElement>, EnumerableEnumerator<XElement>>,
        XmlDescendantsEnumerator<XElement, EnumerableEnumerator<XElement>>>
        DescendantsAndSelf(IEnumerable<XElement> source, XName? name)
    {
        ArgumentNullException.ThrowIfNull(source);
        return source.AsVelo().DescendantsAndSelf(name);
    }

    /// <summary>
    /// Returns a collection of child <see cref="XElement"/> elements for every <see cref="XContainer"/> in <paramref name="source"/>.
    /// </summary>
    /// <typeparam name="T">The <see cref="XContainer"/> subtype in <paramref name="source"/>.</typeparam>
    /// <param name="source">An <see cref="IEnumerable{T}"/> of <see cref="XContainer"/> instances.</param>
    /// <returns>A <see cref="VeloSequence{T, TSource, TEnumerator}"/> of child elements.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="source"/> is <see langword="null"/>.</exception>
    public static VeloSequence<XElement,
        XmlElementsSource<T, EnumerableSource<T>, EnumerableEnumerator<T>>,
        XmlElementsEnumerator<T, EnumerableEnumerator<T>>>
        Elements<T>(IEnumerable<T> source)
        where T : XContainer
    {
        ArgumentNullException.ThrowIfNull(source);
        return source.AsVelo().Elements();
    }

    /// <summary>
    /// Returns a collection of child <see cref="XElement"/> elements matching <paramref name="name"/> for every <see cref="XContainer"/> in <paramref name="source"/>.
    /// </summary>
    /// <typeparam name="T">The <see cref="XContainer"/> subtype in <paramref name="source"/>.</typeparam>
    /// <param name="source">An <see cref="IEnumerable{T}"/> of <see cref="XContainer"/> instances.</param>
    /// <param name="name">The <see cref="XName"/> to match, or <see langword="null"/> to yield an empty sequence.</param>
    /// <returns>A <see cref="VeloSequence{T, TSource, TEnumerator}"/> of matching child elements.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="source"/> is <see langword="null"/>.</exception>
    public static VeloSequence<XElement,
        XmlElementsSource<T, EnumerableSource<T>, EnumerableEnumerator<T>>,
        XmlElementsEnumerator<T, EnumerableEnumerator<T>>>
        Elements<T>(IEnumerable<T> source, XName? name)
        where T : XContainer
    {
        ArgumentNullException.ThrowIfNull(source);
        return source.AsVelo().Elements(name);
    }

    /// <summary>
    /// Returns a collection of <see cref="XNode"/> instances sorted in XML document order.
    /// </summary>
    /// <typeparam name="T">The <see cref="XNode"/> subtype in <paramref name="source"/>.</typeparam>
    /// <param name="source">An <see cref="IEnumerable{T}"/> of <see cref="XNode"/> instances.</param>
    /// <returns>A <see cref="VeloSequence{T, TSource, TEnumerator}"/> yielding the nodes in document order.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="source"/> is <see langword="null"/>.</exception>
    public static VeloSequence<T,
        XmlInDocumentOrderSource<T, EnumerableSource<T>, EnumerableEnumerator<T>>,
        XmlInDocumentOrderEnumerator<T, EnumerableEnumerator<T>>>
        InDocumentOrder<T>(IEnumerable<T> source)
        where T : XNode
    {
        ArgumentNullException.ThrowIfNull(source);
        return source.AsVelo().InDocumentOrder();
    }

    /// <summary>
    /// Removes every <see cref="XAttribute"/> in <paramref name="source"/> from its parent <see cref="XElement"/>.
    /// </summary>
    /// <param name="source">An <see cref="IEnumerable{T}"/> of <see cref="XAttribute"/> instances.</param>
    /// <exception cref="ArgumentNullException"><paramref name="source"/> is <see langword="null"/>.</exception>
    public static void Remove(IEnumerable<XAttribute> source)
    {
        ArgumentNullException.ThrowIfNull(source);
        source.AsVelo().Remove();
    }

    /// <summary>
    /// Removes every <see cref="XNode"/> in <paramref name="source"/> from its parent <see cref="XContainer"/>.
    /// </summary>
    /// <typeparam name="T">The <see cref="XNode"/> subtype in <paramref name="source"/>.</typeparam>
    /// <param name="source">An <see cref="IEnumerable{T}"/> of <see cref="XNode"/> instances.</param>
    /// <exception cref="ArgumentNullException"><paramref name="source"/> is <see langword="null"/>.</exception>
    public static void Remove<T>(IEnumerable<T> source)
        where T : XNode
    {
        ArgumentNullException.ThrowIfNull(source);
        source.AsVelo().Remove();
    }
}
