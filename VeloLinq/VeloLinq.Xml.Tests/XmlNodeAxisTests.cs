using System.Xml.Linq;
using VeloLinq.Extensions;

namespace VeloLinq.Xml.Tests;

public sealed class XmlNodeAxisTests
{
    private static XDocument CreateSampleDocument() => XDocument.Parse(
        """
        <?xml version="1.0" encoding="utf-8"?>
        <!-- header -->
        <root id="r0" env="prod">
          <!-- first comment -->
          <group name="a">
            <item id="1" qty="2">alpha</item>
            <note>text-note</note>
            <item id="2" qty="3"><nested id="n1" /></item>
          </group>
          <group name="b">
            <item id="3" qty="5" />
          </group>
          <!-- trailing -->
        </root>
        """);

    [Fact]
    public void ContainerAxes_MatchSystemXmlLinq_OnDocumentAndElement()
    {
        XDocument doc = CreateSampleDocument();
        XElement root = doc.Root!;

        Assert.Equal(doc.Nodes(), doc.VeloNodes().ToArray());
        Assert.Equal(doc.DescendantNodes(), doc.VeloDescendantNodes().ToArray());
        Assert.Equal(doc.Elements(), doc.VeloElements().ToArray());
        Assert.Equal(doc.Elements("root"), doc.VeloElements("root").ToArray());
        Assert.Equal(doc.Elements((XName?)null), doc.VeloElements((XName?)null).ToArray());
        Assert.Equal(doc.Descendants(), doc.VeloDescendants().ToArray());
        Assert.Equal(doc.Descendants("item"), doc.VeloDescendants("item").ToArray());
        Assert.Equal(doc.Descendants((XName?)null), doc.VeloDescendants((XName?)null).ToArray());

        Assert.Equal(root.Nodes(), root.VeloNodes().ToArray());
        Assert.Equal(root.DescendantNodes(), root.VeloDescendantNodes().ToArray());
        Assert.Equal(root.Elements(), root.VeloElements().ToArray());
        Assert.Equal(root.Elements("group"), root.VeloElements("group").ToArray());
        Assert.Equal(root.Elements((XName?)null), root.VeloElements((XName?)null).ToArray());
        Assert.Equal(root.Descendants(), root.VeloDescendants().ToArray());
        Assert.Equal(root.Descendants("item"), root.VeloDescendants("item").ToArray());
        Assert.Equal(root.Descendants((XName?)null), root.VeloDescendants((XName?)null).ToArray());
    }

    [Fact]
    public void ElementSelfAndAttributeAxes_MatchSystemXmlLinq()
    {
        XDocument doc = CreateSampleDocument();
        XElement root = doc.Root!;
        XElement nested = root.Descendants("nested").Single();

        Assert.Equal(nested.AncestorsAndSelf(), nested.VeloAncestorsAndSelf().ToArray());
        Assert.Equal(nested.AncestorsAndSelf("item"), nested.VeloAncestorsAndSelf("item").ToArray());
        Assert.Equal(nested.AncestorsAndSelf((XName?)null), nested.VeloAncestorsAndSelf((XName?)null).ToArray());

        Assert.Equal(root.Attributes(), root.VeloAttributes().ToArray());
        Assert.Equal(root.Attributes("env"), root.VeloAttributes("env").ToArray());
        Assert.Equal(root.Attributes((XName?)null), root.VeloAttributes((XName?)null).ToArray());

        XElement firstGroup = root.Elements("group").First();
        Assert.Equal(firstGroup.DescendantNodesAndSelf(), firstGroup.VeloDescendantNodesAndSelf().ToArray());
        Assert.Equal(firstGroup.DescendantsAndSelf(), firstGroup.VeloDescendantsAndSelf().ToArray());
        Assert.Equal(firstGroup.DescendantsAndSelf("item"), firstGroup.VeloDescendantsAndSelf("item").ToArray());
        Assert.Equal(firstGroup.DescendantsAndSelf((XName?)null), firstGroup.VeloDescendantsAndSelf((XName?)null).ToArray());
    }

    [Fact]
    public void NodeAncestorAndSiblingAxes_MatchSystemXmlLinq_IncludingDocumentChildrenAndOrphans()
    {
        XDocument doc = CreateSampleDocument();
        XElement root = doc.Root!;
        XElement firstGroup = root.Elements("group").First();
        XNode note = firstGroup.Elements("note").Single();

        Assert.Equal(note.Ancestors(), note.VeloAncestors().ToArray());
        Assert.Equal(note.Ancestors("group"), note.VeloAncestors("group").ToArray());
        Assert.Equal(note.Ancestors((XName?)null), note.VeloAncestors((XName?)null).ToArray());

        Assert.Equal(note.NodesAfterSelf(), note.VeloNodesAfterSelf().ToArray());
        Assert.Equal(note.NodesBeforeSelf(), note.VeloNodesBeforeSelf().ToArray());
        Assert.Equal(note.ElementsAfterSelf(), note.VeloElementsAfterSelf().ToArray());
        Assert.Equal(note.ElementsAfterSelf("item"), note.VeloElementsAfterSelf("item").ToArray());
        Assert.Equal(note.ElementsAfterSelf((XName?)null), note.VeloElementsAfterSelf((XName?)null).ToArray());
        Assert.Equal(note.ElementsBeforeSelf(), note.VeloElementsBeforeSelf().ToArray());
        Assert.Equal(note.ElementsBeforeSelf("item"), note.VeloElementsBeforeSelf("item").ToArray());
        Assert.Equal(note.ElementsBeforeSelf((XName?)null), note.VeloElementsBeforeSelf((XName?)null).ToArray());

        // Direct child of XDocument (Parent == null, Document != null)
        Assert.Equal(root.NodesBeforeSelf(), root.VeloNodesBeforeSelf().ToArray());
        Assert.Equal(root.NodesAfterSelf(), root.VeloNodesAfterSelf().ToArray());

        // Orphan node (Parent == null, Document == null)
        var orphan = new XElement("orphan", new XElement("child"));
        Assert.Empty(orphan.VeloAncestors().ToArray());
        Assert.Equal([orphan], orphan.VeloAncestorsAndSelf().ToArray());
        Assert.Empty(orphan.VeloNodesAfterSelf().ToArray());
        Assert.Empty(orphan.VeloNodesBeforeSelf().ToArray());
        Assert.Equal(1, orphan.VeloDescendants().Count());
    }

    [Fact]
    public void NullNodeReceivers_ThrowArgumentNullException()
    {
        XContainer? nullContainer = null;
        XElement? nullElement = null;
        XNode? nullNode = null;

        Assert.Throws<ArgumentNullException>(() => nullContainer!.VeloNodes());
        Assert.Throws<ArgumentNullException>(() => nullContainer!.VeloDescendantNodes());
        Assert.Throws<ArgumentNullException>(() => nullContainer!.VeloElements());
        Assert.Throws<ArgumentNullException>(() => nullContainer!.VeloElements("a"));
        Assert.Throws<ArgumentNullException>(() => nullContainer!.VeloDescendants());
        Assert.Throws<ArgumentNullException>(() => nullContainer!.VeloDescendants("a"));

        Assert.Throws<ArgumentNullException>(() => nullElement!.VeloAncestorsAndSelf());
        Assert.Throws<ArgumentNullException>(() => nullElement!.VeloAncestorsAndSelf("a"));
        Assert.Throws<ArgumentNullException>(() => nullElement!.VeloAttributes());
        Assert.Throws<ArgumentNullException>(() => nullElement!.VeloAttributes("a"));
        Assert.Throws<ArgumentNullException>(() => nullElement!.VeloDescendantNodesAndSelf());
        Assert.Throws<ArgumentNullException>(() => nullElement!.VeloDescendantsAndSelf());
        Assert.Throws<ArgumentNullException>(() => nullElement!.VeloDescendantsAndSelf("a"));

        Assert.Throws<ArgumentNullException>(() => nullNode!.VeloAncestors());
        Assert.Throws<ArgumentNullException>(() => nullNode!.VeloAncestors("a"));
        Assert.Throws<ArgumentNullException>(() => nullNode!.VeloNodesAfterSelf());
        Assert.Throws<ArgumentNullException>(() => nullNode!.VeloNodesBeforeSelf());
        Assert.Throws<ArgumentNullException>(() => nullNode!.VeloElementsAfterSelf());
        Assert.Throws<ArgumentNullException>(() => nullNode!.VeloElementsAfterSelf("a"));
        Assert.Throws<ArgumentNullException>(() => nullNode!.VeloElementsBeforeSelf());
        Assert.Throws<ArgumentNullException>(() => nullNode!.VeloElementsBeforeSelf("a"));
    }
}
