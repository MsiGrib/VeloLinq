using BenchmarkDotNet.Attributes;
using VeloLinq.Benchmark.Shared;
using VeloLinq.Extensions;

namespace VeloLinq.Benchmark.Benchmarks.Aggregations;

[MemoryDiagnoser]
public class MaxBenchmarks
{
    private int[] _data = [];

    [ParamsSource(typeof(BenchmarkProfiles), nameof(BenchmarkProfiles.ExtendedSizes))]
    public int N { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _data = BenchmarkData.CreateRandomSigned(N);
        int expected = ManualFor();

        if (SystemLinq() != expected || VeloLinq() != expected)
            throw new InvalidOperationException("Benchmark implementations returned different results.");
    }

    [Benchmark(Baseline = true)]
    public int ManualFor()
    {
        int max = _data[0];
        for (int i = 1; i < _data.Length; i++)
        {
            if (_data[i] > max)
                max = _data[i];
        }
        return max;
    }

    [Benchmark]
    public int SystemLinq() => _data.Max();

    [Benchmark]
    public int VeloLinq() => _data.AsVelo().Max();
}
