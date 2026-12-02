using BenchmarkDotNet.Attributes;
using VeloLinq.Benchmark.Shared;
using VeloLinq.Extensions;

namespace VeloLinq.Benchmark.Benchmarks.Parallel;

[MemoryDiagnoser]
public class ParallelWhereToArrayBenchmarks
{
    private int[] _data = [];

    [ParamsSource(typeof(BenchmarkProfiles), nameof(BenchmarkProfiles.StandardSizes))]
    public int N { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _data = BenchmarkData.Create(N);

        int[] orderedExpected = SystemPlinqOrdered();
        if (!VeloPlinqOrdered().AsSpan().SequenceEqual(orderedExpected))
            throw new InvalidOperationException("Ordered parallel ToArray mismatch.");

        if (SystemPlinqUnordered().Length != orderedExpected.Length
            || VeloPlinqUnordered().Length != orderedExpected.Length)
        {
            throw new InvalidOperationException("Unordered parallel ToArray length mismatch.");
        }
    }

    [Benchmark(Baseline = true)]
    public int[] SystemPlinqUnordered()
        => _data.AsParallel()
            .Where(static value => value % 3 == 0)
            .ToArray();

    [Benchmark]
    public int[] VeloPlinqUnordered()
        => _data.AsVeloParallel()
            .Where(new IsDivisibleByThree())
            .ToArray();

    [Benchmark]
    public int[] SystemPlinqOrdered()
        => _data.AsParallel()
            .AsOrdered()
            .Where(static value => value % 3 == 0)
            .ToArray();

    [Benchmark]
    public int[] VeloPlinqOrdered()
        => _data.AsVeloParallel()
            .AsOrdered()
            .Where(new IsDivisibleByThree())
            .ToArray();
}
