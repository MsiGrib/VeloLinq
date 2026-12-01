using BenchmarkDotNet.Attributes;
using VeloLinq.Benchmark.Shared;
using VeloLinq.Extensions;

namespace VeloLinq.Benchmark.Benchmarks.Aggregations;

[MemoryDiagnoser]
public class MinBenchmarks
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
        int min = _data[0];
        for (int i = 1; i < _data.Length; i++)
        {
            if (_data[i] < min)
                min = _data[i];
        }
        return min;
    }

    [Benchmark]
    public int SystemLinq() => _data.Min();

    [Benchmark]
    public int VeloLinq() => _data.AsVelo().Min();

}
