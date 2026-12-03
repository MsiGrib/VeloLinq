using System.Xml.Linq;
using BenchmarkDotNet.Attributes;
using VeloLinq.Benchmark.Shared;
using VeloLinq.Extensions;

namespace VeloLinq.Benchmark.Benchmarks.Xml;

[MemoryDiagnoser]
public class XmlElementsAttributesBenchmarks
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

        for (int g = 0; g < groupCount; g++)
        {
            var group = new XElement("group", new XAttribute("id", g));
            for (int i = 0; i < perGroup; i++)
            {
                group.Add(new XElement("item", new XAttribute("price", (i % 100) + 1)));
            }

            _root.Add(group);
        }

        long expected = SystemXmlLinq();
        if (VeloXml() != expected)
            throw new InvalidOperationException("XML Elements+Attributes benchmarks returned different results.");
    }

    [Benchmark(Baseline = true)]
    public long SystemXmlLinq()
        => _root.Elements("group")
            .Elements("item")
            .Attributes("price")
            .Select(static a => long.Parse(a.Value))
            .Sum();

    [Benchmark]
    public long VeloXml()
        => _root.VeloElements("group")
            .Elements("item")
            .Attributes("price")
            .Select(static a => long.Parse(a.Value))
            .Sum();
}
