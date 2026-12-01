using BenchmarkDotNet.Attributes;
using VeloLinq.Benchmark.Shared;
using VeloLinq.Extensions;

namespace VeloLinq.Benchmark.Benchmarks.Aggregations;

[MemoryDiagnoser]
public class AverageBenchmarks
{
    private int[] _data = [];

    [ParamsSource(typeof(BenchmarkProfiles), nameof(BenchmarkProfiles.ExtendedSizes))]
    public int N { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _data = BenchmarkData.CreateSmallValues(N);
        double expected = ManualFor();
        if (SystemLinq() != expected || VeloLinq() != expected)
            throw new InvalidOperationException("Benchmark implementations returned different results.");
    }

    [Benchmark(Baseline = true)]
    public double ManualFor()
    {
        long sum = 0;
        for (int i = 0; i < _data.Length; i++)
            sum += _data[i];
        return (double)sum / _data.Length;
    }

    [Benchmark]
    public double SystemLinq() => _data.Average();

    [Benchmark]
    public double VeloLinq() => _data.AsVelo().Average();
}
