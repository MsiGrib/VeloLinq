using BenchmarkDotNet.Attributes;
using VeloLinq.Benchmark.Shared;
using VeloLinq.Extensions;

namespace VeloLinq.Benchmark.Benchmarks.Aggregations;

[MemoryDiagnoser]
public class AnyBenchmarks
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
            if (_data[i] > 999_000)
                return true;
        }

        return false;
    }
    [Benchmark]
    public bool SystemLinq() => _data.Any(static value => value > 999_000);
    [Benchmark]
    public bool VeloLinq() => _data.AsVelo().Any(static value => value > 999_000);
}
