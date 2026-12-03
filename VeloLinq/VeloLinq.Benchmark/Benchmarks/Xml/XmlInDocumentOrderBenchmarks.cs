using System.Xml.Linq;
using BenchmarkDotNet.Attributes;
using VeloLinq.Benchmark.Shared;
using VeloLinq.Extensions;

namespace VeloLinq.Benchmark.Benchmarks.Xml;

[MemoryDiagnoser]
public class XmlInDocumentOrderBenchmarks
{
    private XElement[] _shuffled = [];

    [Params(100, 2_000)]
    public int N { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        var root = new XElement("root");
        var items = new XElement[N];
        for (int i = 0; i < N; i++)
        {
            var el = new XElement("item", new XAttribute("i", i));
            root.Add(el);
            items[i] = el;
        }

        _shuffled = new XElement[N];
        for (int i = 0; i < N; i++)
            _shuffled[i] = items[N - 1 - i];

        int expected = SystemXmlLinq();
        if (VeloXml() != expected)
            throw new InvalidOperationException("XML InDocumentOrder benchmarks returned different results.");
    }

    [Benchmark(Baseline = true)]
    public int SystemXmlLinq()
        => _shuffled.InDocumentOrder().Count();

    [Benchmark]
    public int VeloXml()
        => _shuffled.AsVelo().InDocumentOrder().Count();
}
