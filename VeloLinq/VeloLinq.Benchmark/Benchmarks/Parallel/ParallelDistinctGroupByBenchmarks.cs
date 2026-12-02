using BenchmarkDotNet.Attributes;
using VeloLinq.Benchmark.Shared;
using VeloLinq.Extensions;

namespace VeloLinq.Benchmark.Benchmarks.Parallel;

[MemoryDiagnoser]
public class ParallelDistinctGroupByBenchmarks
{
    private int[] _data = [];

    [ParamsSource(typeof(BenchmarkProfiles), nameof(BenchmarkProfiles.StandardSizes))]
    public int N { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _data = BenchmarkData.CreateSmallValues(N);

        if (SystemPlinqDistinctCount() != VeloPlinqDistinctCount())
            throw new InvalidOperationException("Parallel Distinct Count mismatch.");

        if (SystemPlinqGroupByCount() != VeloPlinqGroupByCount())
            throw new InvalidOperationException("Parallel GroupBy Count mismatch.");
    }

    [Benchmark(Baseline = true)]
    public int SystemPlinqDistinctCount()
        => _data.AsParallel().Distinct().Count();

    [Benchmark]
    public int VeloPlinqDistinctCount()
        => _data.AsVeloParallel().Distinct().Count();

    [Benchmark]
    public int SystemPlinqGroupByCount()
        => _data.AsParallel().GroupBy(static x => x % 7).Count();

    [Benchmark]
    public int VeloPlinqGroupByCount()
        => _data.AsVeloParallel().GroupBy(static x => x % 7).Count();
}
