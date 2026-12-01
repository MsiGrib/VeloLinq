using BenchmarkDotNet.Attributes;
using VeloLinq.Benchmark.Shared;
using VeloLinq.Extensions;

namespace VeloLinq.Benchmark.Benchmarks.Aggregations;

[MemoryDiagnoser]
public class LastBenchmarks
{
    private int[] _data = [];
    [ParamsSource(typeof(BenchmarkProfiles), nameof(BenchmarkProfiles.ExtendedSizes))]
    public int N { get; set; }
    [GlobalSetup]
    public void Setup()
    {
        _data = BenchmarkData.Create(N);
        int expected = ManualFor();
        if (SystemLinq() != expected || VeloLinq() != expected)
            throw new InvalidOperationException("Benchmark implementations returned different results.");
    }
    [Benchmark(Baseline = true)]
    public int ManualFor() => _data[^1];
    [Benchmark]
    public int SystemLinq() => _data.Last();
    [Benchmark]
    public int VeloLinq() => _data.AsVelo().Last();
}
