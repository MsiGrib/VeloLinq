using System.Xml.Linq;
using VeloLinq.Extensions;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Xml.Operators;
using VeloLinq.Structures.Xml.Sources;

namespace VeloLinq.Xml.Tests;

public sealed class XmlDataIntegrityTests
{
    private static readonly XNamespace s_ns = "urn:velolinq:catalog";

    private static XDocument CreateNamespacedDocument() => new(
        new XDeclaration("1.0", "utf-8", "yes"),
        new XComment("top-comment"),
        new XProcessingInstruction("xml-stylesheet", "type=\"text/xsl\" href=\"style.xsl\""),
        new XElement(
            s_ns + "catalog",
            new XAttribute("version", "2"),
            new XAttribute(XNamespace.Xmlns + "c", s_ns),
            new XElement(
                s_ns + "section",
                new XAttribute("code", "A"),
                new XComment("section-a"),
                new XText("leading-text"),
                new XCData("raw<data>"),
                new XElement(s_ns + "item", new XAttribute("id", "1"), new XAttribute("price", "10"), "One"),
                new XElement(s_ns + "item", new XAttribute("id", "2"), new XAttribute("price", "20"), "Two")),
            new XElement(
                s_ns + "section",
                new XAttribute("code", "B"),
                new XElement(s_ns + "item", new XAttribute("id", "3"), new XAttribute("price", "30"), "Three"))));

    [Fact]
    public void ReadOnlyQueries_NeverMutateXmlDom_WithNamespacesAndMixedContent()
    {
        XDocument doc = CreateNamespacedDocument();
        string original = doc.ToString(SaveOptions.DisableFormatting);
        XElement root = doc.Root!;

        Assert.Equal(doc.Nodes(), doc.VeloNodes().ToArray());
        Assert.Equal(doc.DescendantNodes(), doc.VeloDescendantNodes().ToArray());
        Assert.Equal(root.Elements(s_ns + "section"), root.VeloElements(s_ns + "section").ToArray());
        Assert.Equal(root.Descendants(s_ns + "item"), root.VeloDescendants(s_ns + "item").ToArray());
        Assert.Equal(root.Attributes("version"), root.VeloAttributes("version").ToArray());

        XElement firstItem = root.Descendants(s_ns + "item").First();
        Assert.Equal(firstItem.Ancestors(s_ns + "catalog"), firstItem.VeloAncestors(s_ns + "catalog").ToArray());
        Assert.Equal(firstItem.AncestorsAndSelf(s_ns + "item"), firstItem.VeloAncestorsAndSelf(s_ns + "item").ToArray());
        Assert.Equal(firstItem.NodesBeforeSelf(), firstItem.VeloNodesBeforeSelf().ToArray());
        Assert.Equal(firstItem.NodesAfterSelf(), firstItem.VeloNodesAfterSelf().ToArray());
        Assert.Equal(firstItem.ElementsBeforeSelf(s_ns + "item"), firstItem.VeloElementsBeforeSelf(s_ns + "item").ToArray());
        Assert.Equal(firstItem.ElementsAfterSelf(s_ns + "item"), firstItem.VeloElementsAfterSelf(s_ns + "item").ToArray());

        XElement firstSection = root.Elements(s_ns + "section").First();
        Assert.Equal(firstSection.DescendantNodesAndSelf(), firstSection.VeloDescendantNodesAndSelf().ToArray());
        Assert.Equal(firstSection.DescendantsAndSelf(s_ns + "item"), firstSection.VeloDescendantsAndSelf(s_ns + "item").ToArray());

        Assert.Equal(original, doc.ToString(SaveOptions.DisableFormatting));
    }

    [Fact]
    public void XmlQueries_AreIdempotentAcrossMultipleEnumerations()
    {
        XDocument doc = CreateNamespacedDocument();
        VeloSequence<XElement, XContainerDescendantsSource, XContainerDescendantsEnumerator> itemsQuery = doc.Root!.VeloDescendants(s_ns + "item");
        VeloSequence<XNode, XContainerDescendantNodesSource, XContainerDescendantNodesEnumerator> nodesQuery = doc.VeloDescendantNodes();
        VeloSequence<XAttribute, XmlAttributesSource<XContainerDescendantsSource, XContainerDescendantsEnumerator>, XmlAttributesEnumerator<XContainerDescendantsEnumerator>> attrsQuery = itemsQuery.Attributes("price");

        for (int pass = 0; pass < 3; pass++)
        {
            Assert.Equal(["1", "2", "3"], itemsQuery.Select(static e => (string)e.Attribute("id")!).ToArray());
            Assert.Equal(doc.DescendantNodes(), nodesQuery.ToArray());
            Assert.Equal(["10", "20", "30"], attrsQuery.Select(static a => a.Value).ToArray());
        }
    }

    [Fact]
    public void XmlToParallelAndObjectsInterop_PreservesAllNodesAndValues()
    {
        XDocument doc = CreateNamespacedDocument();

        int[] expectedPrices = doc.Root!
            .Descendants(s_ns + "item")
            .Attributes("price")
            .Select(static a => (int)a)
            .OrderBy(static p => p)
            .ToArray();

        int[] actualPrices = doc.Root!
            .VeloDescendants(s_ns + "item")
            .Attributes("price")
            .AsParallel()
            .AsOrdered()
            .Select(static a => (int)a)
            .ToArray();

        Assert.Equal(expectedPrices, actualPrices);
        Assert.Equal(60, actualPrices.AsVelo().Sum());
    }

    [Fact]
    public void EmptyAndDisconnectedXmlCollections_RemoveSafelyWithoutCorruptingSiblings()
    {
        XDocument doc = CreateNamespacedDocument();
        XElement[] empty = [];
        XAttribute[] emptyAttrs = [];

        empty.AsVelo().Remove();
        emptyAttrs.AsVelo().Remove();
        VeloXml.Remove((IEnumerable<XElement>)empty);
        VeloXml.Remove((IEnumerable<XAttribute>)emptyAttrs);

        XElement orphan = new("orphan", new XAttribute("k", "v"));
        XElement[] orphanArray = [orphan];
        Assert.Throws<InvalidOperationException>(() => orphanArray.AsVelo().Remove());

        Assert.Equal(3, doc.Root!.VeloDescendants(s_ns + "item").Count());
    }
}
