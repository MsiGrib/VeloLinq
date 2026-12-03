using BenchmarkDotNet.Attributes;
using VeloLinq.Benchmark.Shared;
using VeloLinq.Extensions;
using VeloLinq.Structures.Parallel.Abstractions;
using VeloLinq.Structures.Parallel.Sources;

namespace VeloLinq.Benchmark.Benchmarks.Parallel;

[MemoryDiagnoser]
public class ParallelAggregateMinMaxBenchmarks
{
    private int[] _data = [];

    [ParamsSource(typeof(BenchmarkProfiles), nameof(BenchmarkProfiles.ExtendedSizes))]
    public int N { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _data = BenchmarkData.CreateRandomSigned(N);

        long expectedAggregate = SystemPlinqAggregate();
        if (VeloPlinqAggregate() != expectedAggregate)
            throw new InvalidOperationException("Aggregate benchmark implementations returned different results.");

        long expectedMinMax = SystemPlinqMinMax();
        if (VeloPlinqMinMax() != expectedMinMax)
            throw new InvalidOperationException("MinMax benchmark implementations returned different results.");
    }

    [Benchmark(Baseline = true)]
    public long SystemPlinqAggregate()
        => _data.AsParallel()
            .Aggregate(
                static () => 0L,
                static (acc, x) => acc + ((x & 1) == 0 ? x : -x),
                static (left, right) => left + right,
                static total => total);

    [Benchmark]
    public long VeloPlinqAggregate()
        => _data.AsVeloParallel()
            .Aggregate(
                static () => 0L,
                static (acc, x) => acc + ((x & 1) == 0 ? x : -x),
                static (left, right) => left + right,
                static total => total);

    [Benchmark]
    public long SystemPlinqMinMax()
    {
        ParallelQuery<int> query = _data.AsParallel();
        return (long)query.Min() + query.Max();
    }

    [Benchmark]
    public long VeloPlinqMinMax()
    {
        VeloParallelSequence<int, ParallelArraySource<int>, ParallelArrayEnumerator<int>> query = _data.AsVeloParallel();
        return (long)query.Min() + query.Max();
    }
}
