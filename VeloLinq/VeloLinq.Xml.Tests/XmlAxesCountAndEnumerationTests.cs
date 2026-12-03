using System.Xml.Linq;
using VeloLinq.Extensions;

namespace VeloLinq.Xml.Tests;

public sealed class XmlAxesCountAndEnumerationTests
{
    [Fact]
    public void XmlAxes_CountAndMultipleEnumeration_MatchSystemXmlLinq()
    {
        var doc = XDocument.Parse(
            """
            <root id="1" env="test">
              <!-- c1 -->
              <group name="g1">
                <item id="10" />
                <item id="20" />
              </group>
              <group name="g2">
                <item id="30" />
              </group>
            </root>
            """);

        XElement root = doc.Root!;
        XElement firstItem = root.Descendants("item").First();

        Assert.Equal(doc.Nodes().Count(), doc.VeloNodes().Count());
        Assert.Equal(doc.DescendantNodes().Count(), doc.VeloDescendantNodes().Count());
        Assert.Equal(root.Elements().Count(), root.VeloElements().Count());
        Assert.Equal(root.Elements("group").Count(), root.VeloElements("group").Count());
        Assert.Equal(root.Descendants().Count(), root.VeloDescendants().Count());
        Assert.Equal(root.Descendants("item").Count(), root.VeloDescendants("item").Count());
        Assert.Equal(root.Attributes().Count(), root.VeloAttributes().Count());
        Assert.Equal(root.Attributes("id").Count(), root.VeloAttributes("id").Count());
        Assert.Equal(firstItem.Ancestors().Count(), firstItem.VeloAncestors().Count());
        Assert.Equal(firstItem.AncestorsAndSelf().Count(), firstItem.VeloAncestorsAndSelf().Count());
        Assert.Equal(firstItem.NodesAfterSelf().Count(), firstItem.VeloNodesAfterSelf().Count());
        Assert.Equal(firstItem.NodesBeforeSelf().Count(), firstItem.VeloNodesBeforeSelf().Count());
        Assert.Equal(firstItem.ElementsAfterSelf().Count(), firstItem.VeloElementsAfterSelf().Count());
        Assert.Equal(firstItem.ElementsBeforeSelf().Count(), firstItem.VeloElementsBeforeSelf().Count());

        XElement[] groups = root.Elements("group").ToArray();
        Assert.Equal(groups.Nodes().Count(), groups.AsVelo().Nodes().Count());
        Assert.Equal(groups.DescendantNodes().Count(), groups.AsVelo().DescendantNodes().Count());
        Assert.Equal(groups.Elements().Count(), groups.AsVelo().Elements().Count());
        Assert.Equal(groups.Descendants().Count(), groups.AsVelo().Descendants().Count());
        Assert.Equal(groups.Attributes().Count(), groups.AsVelo().Attributes().Count());
        Assert.Equal(groups.Ancestors().Count(), groups.AsVelo().Ancestors().Count());
    }
}
