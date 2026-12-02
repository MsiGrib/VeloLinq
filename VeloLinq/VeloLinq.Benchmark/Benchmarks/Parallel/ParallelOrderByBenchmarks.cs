using BenchmarkDotNet.Attributes;
using VeloLinq.Benchmark.Shared;
using VeloLinq.Extensions;

namespace VeloLinq.Benchmark.Benchmarks.Parallel;

[MemoryDiagnoser]
public class ParallelOrderByBenchmarks
{
    private int[] _data = [];

    [ParamsSource(typeof(BenchmarkProfiles), nameof(BenchmarkProfiles.StandardSizes))]
    public int N { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _data = BenchmarkData.CreateRandomSigned(N);

        int[] expected = SystemPlinq();
        int[] actual = VeloPlinq();
        if (!expected.AsSpan().SequenceEqual(actual))
            throw new InvalidOperationException("Parallel OrderBy implementations returned different results.");
    }

    [Benchmark(Baseline = true)]
    public int[] SystemPlinq()
        => _data.AsParallel()
            .OrderBy(static x => x & 0xFF)
            .ThenByDescending(static x => x)
            .ToArray();

    [Benchmark]
    public int[] VeloPlinq()
        => _data.AsVeloParallel()
            .OrderBy(static x => x & 0xFF)
            .ThenByDescending(static x => x)
            .ToArray();
}
