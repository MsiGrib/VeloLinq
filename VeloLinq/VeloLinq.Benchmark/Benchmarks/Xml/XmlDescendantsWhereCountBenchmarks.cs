using System.Xml.Linq;
using BenchmarkDotNet.Attributes;
using VeloLinq.Benchmark.Shared;
using VeloLinq.Extensions;
using VeloLinq.Interfaces;

namespace VeloLinq.Benchmark.Benchmarks.Xml;

[MemoryDiagnoser]
public class XmlDescendantsWhereCountBenchmarks
{
    private XElement _root = null!;

    [ParamsSource(typeof(BenchmarkProfiles), nameof(BenchmarkProfiles.StandardSizes))]
    public int N { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _root = new XElement("root");
        int groupCount = Math.Max(1, N / 10);
        int perGroup = Math.Max(1, N / groupCount);
        int id = 0;

        for (int g = 0; g < groupCount; g++)
        {
            var group = new XElement("group", new XAttribute("id", g));
            for (int i = 0; i < perGroup; i++)
            {
                group.Add(new XElement("item",
                    new XAttribute("id", id),
                    new XAttribute("active", (id & 1) == 0 ? "1" : "0")));
                id++;
            }

            _root.Add(group);
        }

        int expected = SystemXmlLinq();
        if (VeloXmlDelegate() != expected || VeloXmlStruct() != expected)
            throw new InvalidOperationException("XML Descendants benchmarks returned different results.");
    }

    [Benchmark(Baseline = true)]
    public int SystemXmlLinq()
        => _root.Descendants("item")
            .Count(static e => e.Attribute("active")?.Value == "1");

    [Benchmark]
    public int VeloXmlDelegate()
        => _root.VeloDescendants("item")
            .Count(static e => e.Attribute("active")?.Value == "1");

    [Benchmark]
    public int VeloXmlStruct()
        => _root.VeloDescendants("item")
            .Count(new IsActiveItem());

    public readonly struct IsActiveItem : IPredicate<XElement>
    {
        public bool Invoke(XElement value) => value.Attribute("active")?.Value == "1";
    }
}
