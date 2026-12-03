using System.Xml.Linq;
using VeloLinq.Extensions;

namespace VeloLinq.Xml.Tests;

public sealed class XmlSequenceOperatorTests
{
    private static XDocument CreateSampleDocument() => XDocument.Parse(
        """
        <root id="r">
          <group name="g1">
            <item id="1" price="10">a</item>
            <!-- c1 -->
            <item id="2" price="20"><sub id="s1" /></item>
          </group>
          <group name="g2">
            <item id="3" price="30" />
            <extra />
          </group>
        </root>
        """);

    [Fact]
    public void AllSequenceExtensionOverloads_MatchSystemXmlLinq()
    {
        XDocument doc = CreateSampleDocument();
        XElement[] groups = doc.Root!.Elements("group").ToArray();
        XElement[] items = doc.Root!.Descendants("item").ToArray();
        XNode[] nodes = [items[0], items[1]];

        Assert.Equal(items.Attributes(), items.AsVelo().Attributes().ToArray());
        Assert.Equal(items.Attributes("price"), items.AsVelo().Attributes("price").ToArray());
        Assert.Equal(items.Attributes((XName?)null), items.AsVelo().Attributes((XName?)null).ToArray());

        Assert.Equal(items.Attributes(), VeloXml.Attributes(items).ToArray());
        Assert.Equal(items.Attributes("price"), VeloXml.Attributes(items, "price").ToArray());

        Assert.Equal(nodes.Ancestors(), nodes.AsVelo().Ancestors().ToArray());
        Assert.Equal(nodes.Ancestors("group"), nodes.AsVelo().Ancestors("group").ToArray());
        Assert.Equal(nodes.Ancestors((XName?)null), nodes.AsVelo().Ancestors((XName?)null).ToArray());

        Assert.Equal(nodes.Ancestors(), VeloXml.Ancestors(nodes).ToArray());
        Assert.Equal(nodes.Ancestors("group"), VeloXml.Ancestors(nodes, "group").ToArray());

        Assert.Equal(items.AncestorsAndSelf(), items.AsVelo().AncestorsAndSelf().ToArray());
        Assert.Equal(items.AncestorsAndSelf("item"), items.AsVelo().AncestorsAndSelf("item").ToArray());
        Assert.Equal(items.AncestorsAndSelf((XName?)null), items.AsVelo().AncestorsAndSelf((XName?)null).ToArray());

        Assert.Equal(items.AncestorsAndSelf(), VeloXml.AncestorsAndSelf(items).ToArray());
        Assert.Equal(items.AncestorsAndSelf("item"), VeloXml.AncestorsAndSelf(items, "item").ToArray());

        Assert.Equal(groups.Nodes(), groups.AsVelo().Nodes().ToArray());
        Assert.Equal(groups.DescendantNodes(), groups.AsVelo().DescendantNodes().ToArray());
        Assert.Equal(groups.Nodes(), VeloXml.Nodes(groups).ToArray());
        Assert.Equal(groups.DescendantNodes(), VeloXml.DescendantNodes(groups).ToArray());

        Assert.Equal(groups.Descendants(), groups.AsVelo().Descendants().ToArray());
        Assert.Equal(groups.Descendants("sub"), groups.AsVelo().Descendants("sub").ToArray());
        Assert.Equal(groups.Descendants((XName?)null), groups.AsVelo().Descendants((XName?)null).ToArray());
        Assert.Equal(groups.Descendants(), VeloXml.Descendants(groups).ToArray());
        Assert.Equal(groups.Descendants("sub"), VeloXml.Descendants(groups, "sub").ToArray());

        Assert.Equal(groups.DescendantNodesAndSelf(), groups.AsVelo().DescendantNodesAndSelf().ToArray());
        Assert.Equal(groups.DescendantNodesAndSelf(), VeloXml.DescendantNodesAndSelf(groups).ToArray());

        Assert.Equal(groups.DescendantsAndSelf(), groups.AsVelo().DescendantsAndSelf().ToArray());
        Assert.Equal(groups.DescendantsAndSelf("item"), groups.AsVelo().DescendantsAndSelf("item").ToArray());
        Assert.Equal(groups.DescendantsAndSelf((XName?)null), groups.AsVelo().DescendantsAndSelf((XName?)null).ToArray());
        Assert.Equal(groups.DescendantsAndSelf(), VeloXml.DescendantsAndSelf(groups).ToArray());
        Assert.Equal(groups.DescendantsAndSelf("item"), VeloXml.DescendantsAndSelf(groups, "item").ToArray());

        Assert.Equal(groups.Elements(), groups.AsVelo().Elements().ToArray());
        Assert.Equal(groups.Elements("item"), groups.AsVelo().Elements("item").ToArray());
        Assert.Equal(groups.Elements((XName?)null), groups.AsVelo().Elements((XName?)null).ToArray());
        Assert.Equal(groups.Elements(), VeloXml.Elements(groups).ToArray());
        Assert.Equal(groups.Elements("item"), VeloXml.Elements(groups, "item").ToArray());
    }

    [Fact]
    public void NullElementsInSourceSequence_AreSafelySkippedLikeMicrosoft()
    {
        XDocument doc = CreateSampleDocument();
        XElement[] elementsWithNull = [doc.Root!, null!, doc.Root!.Elements("group").First()];

        Assert.Equal(elementsWithNull.Attributes(), elementsWithNull.AsVelo().Attributes().ToArray());
        Assert.Equal(elementsWithNull.Ancestors(), elementsWithNull.AsVelo().Ancestors().ToArray());
        Assert.Equal(elementsWithNull.AncestorsAndSelf(), elementsWithNull.AsVelo().AncestorsAndSelf().ToArray());
        Assert.Equal(elementsWithNull.Nodes(), elementsWithNull.AsVelo().Nodes().ToArray());
        Assert.Equal(elementsWithNull.DescendantNodes(), elementsWithNull.AsVelo().DescendantNodes().ToArray());
        Assert.Equal(elementsWithNull.DescendantNodesAndSelf(), elementsWithNull.AsVelo().DescendantNodesAndSelf().ToArray());
        Assert.Equal(elementsWithNull.Descendants(), elementsWithNull.AsVelo().Descendants().ToArray());
        Assert.Equal(elementsWithNull.DescendantsAndSelf(), elementsWithNull.AsVelo().DescendantsAndSelf().ToArray());
        Assert.Equal(elementsWithNull.Elements(), elementsWithNull.AsVelo().Elements().ToArray());
    }

    [Fact]
    public void InDocumentOrder_MatchesMicrosoft_IncludingDuplicatesAndNulls()
    {
        XDocument doc = CreateSampleDocument();
        XElement[] items = doc.Root!.Descendants("item").ToArray();
        XElement[] unordered = [items[2], null!, items[0], items[2], items[1]];

        XElement[] expected = unordered.InDocumentOrder().ToArray();
        XElement[] actualSeq = unordered.AsVelo().InDocumentOrder().ToArray();
        XElement[] actualStatic = VeloXml.InDocumentOrder(unordered).ToArray();

        Assert.Equal(expected, actualSeq);
        Assert.Equal(expected, actualStatic);
        Assert.Empty(Array.Empty<XElement>().AsVelo().InDocumentOrder().ToArray());
    }

    [Fact]
    public void Remove_ForAttributesAndNodes_RemovesSafelyWithNullTolerance()
    {
        XDocument doc1 = CreateSampleDocument();
        doc1.Root!.VeloDescendants("item").Attributes("price").Remove();
        Assert.Empty(doc1.Root!.Descendants("item").Attributes("price"));
        Assert.NotEmpty(doc1.Root!.Descendants("item").Attributes("id"));

        XDocument doc2 = CreateSampleDocument();
        XElement[] nodesWithNull = [doc2.Root!.Descendants("extra").Single(), null!, doc2.Root!.Descendants("sub").Single()];
        nodesWithNull.AsVelo().Remove();
        Assert.Empty(doc2.Root!.Descendants("extra"));
        Assert.Empty(doc2.Root!.Descendants("sub"));

        XDocument doc3 = CreateSampleDocument();
        VeloXml.Remove(doc3.Root!.Descendants("item").Attributes("id"));
        Assert.Empty(doc3.Root!.Descendants("item").Attributes("id"));

        XDocument doc4 = CreateSampleDocument();
        VeloXml.Remove(doc4.Root!.Descendants("item"));
        Assert.Empty(doc4.Root!.Descendants("item"));
    }

    [Fact]
    public void ChainedVeloLinqAndXmlPipeline_ComputesExpectedResult()
    {
        XDocument doc = CreateSampleDocument();

        int total = doc.Root!
            .VeloElements("group")
            .Elements("item")
            .Attributes("price")
            .Select(static a => int.Parse(a.Value))
            .Where(static p => p >= 20)
            .Sum();

        Assert.Equal(50, total);
    }

    [Fact]
    public void VeloXml_NullSource_ThrowsArgumentNullException()
    {
        IEnumerable<XElement>? nullElements = null;
        IEnumerable<XAttribute>? nullAttributes = null;

        Assert.Throws<ArgumentNullException>(() => VeloXml.Attributes(nullElements!));
        Assert.Throws<ArgumentNullException>(() => VeloXml.Attributes(nullElements!, "a"));
        Assert.Throws<ArgumentNullException>(() => VeloXml.Ancestors(nullElements!));
        Assert.Throws<ArgumentNullException>(() => VeloXml.Ancestors(nullElements!, "a"));
        Assert.Throws<ArgumentNullException>(() => VeloXml.AncestorsAndSelf(nullElements!));
        Assert.Throws<ArgumentNullException>(() => VeloXml.AncestorsAndSelf(nullElements!, "a"));
        Assert.Throws<ArgumentNullException>(() => VeloXml.Nodes(nullElements!));
        Assert.Throws<ArgumentNullException>(() => VeloXml.DescendantNodes(nullElements!));
        Assert.Throws<ArgumentNullException>(() => VeloXml.Descendants(nullElements!));
        Assert.Throws<ArgumentNullException>(() => VeloXml.Descendants(nullElements!, "a"));
        Assert.Throws<ArgumentNullException>(() => VeloXml.DescendantNodesAndSelf(nullElements!));
        Assert.Throws<ArgumentNullException>(() => VeloXml.DescendantsAndSelf(nullElements!));
        Assert.Throws<ArgumentNullException>(() => VeloXml.DescendantsAndSelf(nullElements!, "a"));
        Assert.Throws<ArgumentNullException>(() => VeloXml.Elements(nullElements!));
        Assert.Throws<ArgumentNullException>(() => VeloXml.Elements(nullElements!, "a"));
        Assert.Throws<ArgumentNullException>(() => VeloXml.InDocumentOrder(nullElements!));
        Assert.Throws<ArgumentNullException>(() => VeloXml.Remove(nullAttributes!));
        Assert.Throws<ArgumentNullException>(() => VeloXml.Remove(nullElements!));
    }
}
