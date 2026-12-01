using BenchmarkDotNet.Attributes;
using VeloLinq.Benchmark.Shared;
using VeloLinq.Extensions;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Benchmark.Benchmarks.Pipelines;

[MemoryDiagnoser]
public class SelectSumBenchmarks
{
    private int[] _data = [];

    [ParamsSource(typeof(BenchmarkProfiles), nameof(BenchmarkProfiles.ExtendedSizes))]
    public int N { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _data = BenchmarkData.Create(N);

        long expected = ManualFor();

        if (SystemLinq() != expected || VeloLinq() != expected)
            throw new InvalidOperationException("Benchmark implementations returned different results.");
    }

    [Benchmark(Baseline = true)]
    public long ManualFor()
    {
        long sum = 0;

        for (int i = 0; i < _data.Length; i++)
            sum = checked(sum + _data[i]);

        return sum;
    }

    [Benchmark]
    public long SystemLinq()
        => _data.Select(static value => (long)value).Sum();

    [Benchmark]
    public long VeloLinq()
        => _data
            .AsVelo()
            .Select(VeloSelector.Create<int, long, ToLong>(new ToLong()))
            .Sum();
}
