using BenchmarkDotNet.Attributes;
using VeloLinq.Benchmark.Shared;
using VeloLinq.Extensions;

namespace VeloLinq.Benchmark.Benchmarks.Aggregations;

[MemoryDiagnoser]
public class CountBenchmarks
{
    private int[] _data = Array.Empty<int>();

    [Params(10, 100, 1_000, 10_000, 100_000, 1_000_000)]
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
    public int ManualFor()
    {
        int count = 0;

        for (int i = 0; i < _data.Length; i++)
            count++;

        return count;
    }

    [Benchmark]
    public int SystemLinq()
        => _data.Count();

    [Benchmark]
    public int VeloLinq()
        => _data.AsVelo().Count();
}
