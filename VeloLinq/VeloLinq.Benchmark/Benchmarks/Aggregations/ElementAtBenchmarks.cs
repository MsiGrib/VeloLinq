using BenchmarkDotNet.Attributes;
using VeloLinq.Benchmark.Shared;
using VeloLinq.Extensions;

namespace VeloLinq.Benchmark.Benchmarks.Aggregations;

[MemoryDiagnoser]
public class ElementAtBenchmarks
{
    private int[] _data = Array.Empty<int>();
    private int _index;
    [Params(10, 100, 1_000, 10_000, 100_000, 1_000_000)]
    public int N { get; set; }
    [GlobalSetup]
    public void Setup()
    {
        _data = BenchmarkData.Create(N);
        _index = N - 1;
        int expected = ManualFor();
        if (SystemLinq() != expected || VeloLinq() != expected)
            throw new InvalidOperationException("Benchmark implementations returned different results.");
    }
    [Benchmark(Baseline = true)]
    public int ManualFor() => _data[_index];
    [Benchmark]
    public int SystemLinq() => _data.ElementAt(_index);
    [Benchmark]
    public int VeloLinq() => _data.AsVelo().ElementAt(_index);
}
