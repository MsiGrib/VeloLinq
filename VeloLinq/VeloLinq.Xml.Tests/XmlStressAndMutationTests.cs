using System.Xml.Linq;
using VeloLinq.Extensions;

namespace VeloLinq.Xml.Tests;

public sealed class XmlStressAndMutationTests
{
    private static XDocument BuildDeepTree(int branches, int depth)
    {
        XElement BuildNode(int level, int index)
        {
            XElement element = new(
                $"level{level}",
                new XAttribute("level", level),
                new XAttribute("idx", index),
                level % 2 == 0 ? new XAttribute("obsolete", "true") : null);

            if (level < depth)
            {
                for (int i = 0; i < branches; i++)
                {
                    element.Add(BuildNode(level + 1, (index * branches) + i));
                }
            }
            else
            {
                element.Add(new XComment($"leaf-{index}"));
                element.Add(new XElement("leaf", new XAttribute("val", index)));
            }

            return element;
        }

        return new XDocument(new XElement("root", BuildNode(1, 0)));
    }

    [Fact]
    public void DeepTreeTraversal_AllAxesMatchSystemXmlLinq()
    {
        XDocument doc = BuildDeepTree(branches: 3, depth: 5);
        XElement root = doc.Root!;

        Assert.Equal(doc.Descendants(), doc.VeloDescendants().ToArray());
        Assert.Equal(doc.DescendantNodes(), doc.VeloDescendantNodes().ToArray());
        Assert.Equal(root.Descendants("leaf"), root.VeloDescendants("leaf").ToArray());
        Assert.Equal(root.DescendantsAndSelf(), root.VeloDescendantsAndSelf().ToArray());

        XElement deepLeaf = root.VeloDescendants("leaf").Last();
        Assert.Equal(deepLeaf.Ancestors(), deepLeaf.VeloAncestors().ToArray());
        Assert.Equal(deepLeaf.AncestorsAndSelf(), deepLeaf.VeloAncestorsAndSelf().ToArray());

        XElement[] reversedLeaves = root.VeloDescendants("leaf").Reverse().ToArray();
        Assert.Equal(reversedLeaves.InDocumentOrder(), reversedLeaves.AsVelo().InDocumentOrder().ToArray());
    }

    [Fact]
    public void TargetedMutations_RemoveOnlySelectedNodesAndAttributes()
    {
        XDocument doc = BuildDeepTree(branches: 2, depth: 3);
        int initialLeafCount = doc.Root!.Descendants("leaf").Count();
        int initialObsoleteCount = doc.Root!.Descendants().Attributes("obsolete").Count();
        Assert.True(initialObsoleteCount > 0);

        doc.Root!.VeloDescendants().Attributes("obsolete").Remove();
        Assert.Empty(doc.Root!.Descendants().Attributes("obsolete"));
        Assert.Equal(initialLeafCount, doc.Root!.Descendants("leaf").Count());

        doc.Root!.VeloDescendants("leaf").Where(static e => (int)e.Attribute("val")! % 2 == 0).Remove();
        int remainingLeaves = doc.Root!.VeloDescendants("leaf").Count();
        Assert.True(remainingLeaves < initialLeafCount);
        Assert.All(doc.Root!.VeloDescendants("leaf").ToArray(), static e => Assert.NotEqual(0, (int)e.Attribute("val")! % 2));
    }

    [Fact]
    public void StaticAndExtensionXmlOverloads_ProduceIdenticalResults()
    {
        XDocument doc = BuildDeepTree(branches: 2, depth: 3);
        XElement[] level2 = doc.Root!.VeloDescendants("level2").ToArray();

        Assert.Equal(VeloXml.Elements(level2).ToArray(), level2.AsVelo().Elements().ToArray());
        Assert.Equal(VeloXml.Elements(level2, "level3").ToArray(), level2.AsVelo().Elements("level3").ToArray());
        Assert.Equal(VeloXml.Descendants(level2).ToArray(), level2.AsVelo().Descendants().ToArray());
        Assert.Equal(VeloXml.Descendants(level2, "leaf").ToArray(), level2.AsVelo().Descendants("leaf").ToArray());
        Assert.Equal(VeloXml.Attributes(level2).ToArray(), level2.AsVelo().Attributes().ToArray());
        Assert.Equal(VeloXml.Attributes(level2, "idx").ToArray(), level2.AsVelo().Attributes("idx").ToArray());
        Assert.Equal(VeloXml.Ancestors(level2).ToArray(), level2.AsVelo().Ancestors().ToArray());
        Assert.Equal(VeloXml.AncestorsAndSelf(level2).ToArray(), level2.AsVelo().AncestorsAndSelf().ToArray());
        Assert.Equal(VeloXml.Nodes(level2).ToArray(), level2.AsVelo().Nodes().ToArray());
        Assert.Equal(VeloXml.DescendantNodes(level2).ToArray(), level2.AsVelo().DescendantNodes().ToArray());
        Assert.Equal(VeloXml.DescendantNodesAndSelf(level2).ToArray(), level2.AsVelo().DescendantNodesAndSelf().ToArray());
    }
}
