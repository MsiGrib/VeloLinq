using BenchmarkDotNet.Attributes;
using VeloLinq.Benchmark.Shared;
using VeloLinq.Extensions;

namespace VeloLinq.Benchmark.Benchmarks.Aggregations;

[MemoryDiagnoser]
public class AllBenchmarks
{
    private int[] _data = [];
    [ParamsSource(typeof(BenchmarkProfiles), nameof(BenchmarkProfiles.ExtendedSizes))]
    public int N { get; set; }
    [GlobalSetup]
    public void Setup()
    {
        _data = BenchmarkData.Create(N);
        bool expected = ManualFor();
        if (SystemLinq() != expected || VeloLinq() != expected)
            throw new InvalidOperationException("Benchmark implementations returned different results.");
    }
    [Benchmark(Baseline = true)]
    public bool ManualFor()
    {
        for (int i = 0; i < _data.Length; i++)
        {
            if (_data[i] <= 0)
                return false;
        }

        return true;
    }
    [Benchmark]
    public bool SystemLinq() => _data.All(static value => value > 0);
    [Benchmark]
    public bool VeloLinq() => _data.AsVelo().All(static value => value > 0);
}
