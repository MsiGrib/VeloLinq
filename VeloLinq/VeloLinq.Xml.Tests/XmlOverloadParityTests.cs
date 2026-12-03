using System.Reflection;
using System.Xml.Linq;
using VeloLinq.Extensions;

namespace VeloLinq.Xml.Tests;

public sealed class XmlOverloadParityTests
{
    [Fact]
    public void VeloXmlExtensions_And_VeloXml_CoverAll18SystemXmlLinqExtensionOverloads()
    {
        MethodInfo[] msOverloads = typeof(System.Xml.Linq.Extensions)
            .GetMethods(BindingFlags.Public | BindingFlags.Static);

        Assert.Equal(18, msOverloads.Length);

        MethodInfo[] veloSeqOverloads = typeof(VeloXmlExtensions)
            .GetMethods(BindingFlags.Public | BindingFlags.Static);

        MethodInfo[] veloStaticOverloads = typeof(VeloXml)
            .GetMethods(BindingFlags.Public | BindingFlags.Static);

        foreach ((string name, int expectedCount) in msOverloads
                     .GroupBy(static m => m.Name)
                     .Select(static g => (g.Key, g.Count())))
        {
            int seqCount = veloSeqOverloads.Count(m => m.Name == name);
            int staticCount = veloStaticOverloads.Count(m => m.Name == name);

            Assert.True(seqCount >= expectedCount,
                $"VeloXmlExtensions.{name} has {seqCount} overloads, expected >= {expectedCount}.");
            Assert.True(staticCount >= expectedCount,
                $"VeloXml.{name} has {staticCount} overloads, expected >= {expectedCount}.");
        }
    }

    [Fact]
    public void VeloXmlNodeExtensions_CoversAll21InstanceAxisOverloads()
    {
        string[] axisNames =
        [
            "Nodes", "DescendantNodes", "Elements", "Descendants",
            "Ancestors", "AncestorsAndSelf", "Attributes",
            "DescendantNodesAndSelf", "DescendantsAndSelf",
            "NodesAfterSelf", "NodesBeforeSelf",
            "ElementsAfterSelf", "ElementsBeforeSelf"
        ];

        int msAxisOverloadCount = typeof(XNode).GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Concat(typeof(XContainer).GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            .Concat(typeof(XElement).GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            .Count(m => axisNames.Contains(m.Name));

        Assert.Equal(21, msAxisOverloadCount);

        MethodInfo[] veloNodeMethods = typeof(VeloXmlNodeExtensions)
            .GetMethods(BindingFlags.Public | BindingFlags.Static);

        Assert.Equal(21, veloNodeMethods.Length);

        foreach (string axis in axisNames)
        {
            string veloName = "Velo" + axis;
            Assert.Contains(veloNodeMethods, m => m.Name == veloName);
        }
    }
}
