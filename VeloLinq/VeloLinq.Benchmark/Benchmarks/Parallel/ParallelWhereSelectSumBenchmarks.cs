using BenchmarkDotNet.Attributes;
using VeloLinq.Benchmark.Shared;
using VeloLinq.Extensions;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Benchmark.Benchmarks.Parallel;

[MemoryDiagnoser]
public class ParallelWhereSelectSumBenchmarks
{
    private int[] _data = [];

    [ParamsSource(typeof(BenchmarkProfiles), nameof(BenchmarkProfiles.ExtendedSizes))]
    public int N { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _data = BenchmarkData.Create(N);

        long expected = SystemPlinq();
        if (VeloPlinqDelegate() != expected || VeloPlinqStruct() != expected)
            throw new InvalidOperationException("Benchmark implementations returned different results.");
    }

    [Benchmark(Baseline = true)]
    public long SystemPlinq()
        => _data.AsParallel()
            .Where(static value => value % 3 == 0)
            .Select(static value => (long)value * 2)
            .Sum();

    [Benchmark]
    public long VeloPlinqDelegate()
        => _data.AsVeloParallel()
            .Where(static value => value % 3 == 0)
            .Select(static value => (long)value * 2)
            .Sum();

    [Benchmark]
    public long VeloPlinqStruct()
        => _data.AsVeloParallel()
            .Where(new IsDivisibleByThree())
            .Select(VeloSelector.Create<int, long, MultiplyByTwo>(new MultiplyByTwo()))
            .Sum();
}
