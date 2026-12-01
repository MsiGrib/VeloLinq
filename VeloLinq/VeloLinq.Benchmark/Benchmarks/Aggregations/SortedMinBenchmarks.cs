using BenchmarkDotNet.Attributes;
using VeloLinq.Benchmark.Shared;
using VeloLinq.Extensions;

namespace VeloLinq.Benchmark.Benchmarks.Aggregations;

[MemoryDiagnoser]
public class SortedMinBenchmarks
{
    private int[] _data = [];
    [ParamsSource(typeof(BenchmarkProfiles), nameof(BenchmarkProfiles.ExtendedSizes))]
    public int N { get; set; }
    [GlobalSetup]
    public void Setup()
    {
        _data = Enumerable.Range(-N, N).ToArray();
        int expected = ManualFor();
        if (SystemLinq() != expected || VeloLinqMetadata() != expected)
            throw new InvalidOperationException("Benchmark implementations returned different results.");
    }
    [Benchmark(Baseline = true)]
    public int ManualFor() => _data[0];
    [Benchmark]
    public int SystemLinq() => _data.Min();
    [Benchmark]
    public int VeloLinqMetadata() => _data.AsVelo().AssumeSortedAscending().Min();
}
