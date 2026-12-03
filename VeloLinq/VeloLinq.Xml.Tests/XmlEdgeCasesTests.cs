using System.Xml.Linq;
using VeloLinq.Extensions;

namespace VeloLinq.Xml.Tests;

public sealed class XmlEdgeCasesTests
{
    [Fact]
    public void NullSequenceArguments_ThrowArgumentNullException()
    {
        IEnumerable<XElement>? nullElements = null;
        IEnumerable<XNode>? nullNodes = null;
        IEnumerable<XAttribute>? nullAttrs = null;

        Assert.Throws<ArgumentNullException>(() => VeloXml.Attributes(nullElements!));
        Assert.Throws<ArgumentNullException>(() => VeloXml.Attributes(nullElements!, "id"));
        Assert.Throws<ArgumentNullException>(() => VeloXml.Ancestors(nullNodes!));
        Assert.Throws<ArgumentNullException>(() => VeloXml.Ancestors(nullNodes!, "a"));
        Assert.Throws<ArgumentNullException>(() => VeloXml.AncestorsAndSelf(nullElements!));
        Assert.Throws<ArgumentNullException>(() => VeloXml.AncestorsAndSelf(nullElements!, "a"));
        Assert.Throws<ArgumentNullException>(() => VeloXml.Nodes(nullElements!));
        Assert.Throws<ArgumentNullException>(() => VeloXml.DescendantNodes(nullElements!));
        Assert.Throws<ArgumentNullException>(() => VeloXml.DescendantNodesAndSelf(nullElements!));
        Assert.Throws<ArgumentNullException>(() => VeloXml.Descendants(nullElements!));
        Assert.Throws<ArgumentNullException>(() => VeloXml.Descendants(nullElements!, "a"));
        Assert.Throws<ArgumentNullException>(() => VeloXml.DescendantsAndSelf(nullElements!));
        Assert.Throws<ArgumentNullException>(() => VeloXml.DescendantsAndSelf(nullElements!, "a"));
        Assert.Throws<ArgumentNullException>(() => VeloXml.Elements(nullElements!));
        Assert.Throws<ArgumentNullException>(() => VeloXml.Elements(nullElements!, "a"));
        Assert.Throws<ArgumentNullException>(() => VeloXml.InDocumentOrder(nullNodes!));
        Assert.Throws<ArgumentNullException>(() => VeloXml.Remove(nullNodes!));
        Assert.Throws<ArgumentNullException>(() => VeloXml.Remove(nullAttrs!));
    }

    [Fact]
    public void SiblingAxes_AtBoundaryPositions_MatchSystemXmlLinq()
    {
        var doc = XDocument.Parse(
            """
            <root>
              <a id="1" />
              <!-- mid -->
              <b id="2" />
              <c id="3" />
            </root>
            """);

        XElement first = doc.Root!.Elements().First();
        XElement last = doc.Root!.Elements().Last();

        Assert.Empty(first.VeloElementsBeforeSelf().ToArray());
        Assert.Equal(first.ElementsAfterSelf(), first.VeloElementsAfterSelf().ToArray());
        Assert.Equal(first.NodesBeforeSelf(), first.VeloNodesBeforeSelf().ToArray());
        Assert.Equal(first.NodesAfterSelf(), first.VeloNodesAfterSelf().ToArray());

        Assert.Empty(last.VeloElementsAfterSelf().ToArray());
        Assert.Equal(last.ElementsBeforeSelf(), last.VeloElementsBeforeSelf().ToArray());
        Assert.Equal(last.NodesAfterSelf(), last.VeloNodesAfterSelf().ToArray());
        Assert.Equal(last.NodesBeforeSelf(), last.VeloNodesBeforeSelf().ToArray());
    }

    [Fact]
    public void InDocumentOrder_AcrossDifferentBranchesAndDetachedNodes_MatchesMicrosoft()
    {
        var doc = XDocument.Parse(
            """
            <root>
              <branch1><x id="1" /><x id="2" /></branch1>
              <branch2><y id="3" /><z id="4" /></branch2>
            </root>
            """);

        XNode[] nodes =
        [
            doc.Root!.Descendants("z").Single(),
            doc.Root!.Descendants("x").First(),
            doc.Root!.Descendants("y").Single(),
            doc.Root!.Descendants("x").Last(),
            doc.Root!.Descendants("z").Single()
        ];

        Assert.Equal(nodes.InDocumentOrder(), nodes.AsVelo().InDocumentOrder().ToArray());

        XElement detached1 = new("d1");
        XElement detached2 = new("d2");
        XNode[] detached = [detached1, detached2];
        Assert.Throws<InvalidOperationException>(() => detached.InDocumentOrder().ToArray());
        Assert.Throws<InvalidOperationException>(() => detached.AsVelo().InDocumentOrder().ToArray());
    }
}
