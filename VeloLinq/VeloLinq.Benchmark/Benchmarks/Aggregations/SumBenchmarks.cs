using BenchmarkDotNet.Attributes;
using VeloLinq.Benchmark.Shared;
using VeloLinq.Extensions;

namespace VeloLinq.Benchmark.Benchmarks.Aggregations;

[MemoryDiagnoser]
public class SumBenchmarks
{
    private int[] _data = [];

    [ParamsSource(typeof(BenchmarkProfiles), nameof(BenchmarkProfiles.ExtendedSizes))]
    public int N { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _data = BenchmarkData.CreateSmallValues(N);

        int expected = ManualFor();

        if (SystemLinq() != expected || VeloLinq() != expected)
            throw new InvalidOperationException("Benchmark implementations returned different results.");
    }

    [Benchmark(Baseline = true)]
    public int ManualFor()
    {
        int sum = 0;

        for (int i = 0; i < _data.Length; i++)
            sum = checked(sum + _data[i]);

        return sum;
    }

    [Benchmark]
    public int SystemLinq()
        => _data.Sum();

    [Benchmark]
    public int VeloLinq()
        => _data.AsVelo().Sum();
}
