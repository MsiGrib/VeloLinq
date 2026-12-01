using BenchmarkDotNet.Attributes;
using VeloLinq.Benchmark.Shared;
using VeloLinq.Extensions;

namespace VeloLinq.Benchmark.Benchmarks.Pipelines;

[MemoryDiagnoser]
public class SkipTakeSumBenchmarks
{
    private int[] _data = [];

    [ParamsSource(typeof(BenchmarkProfiles), nameof(BenchmarkProfiles.ExtendedSizes))]
    public int N { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _data = BenchmarkData.CreateSmallValues(N);
        long expected = ManualFor();
        if (SystemLinq() != expected || VeloLinq() != expected)
            throw new InvalidOperationException("Benchmark implementations returned different results.");
    }

    [Benchmark(Baseline = true)]
    public long ManualFor()
    {
        long sum = 0;
        int start = Math.Min(10, _data.Length);
        int end = Math.Min(_data.Length, start + 100);
        for (int i = start; i < end; i++)
            sum += _data[i];
        return sum;
    }

    [Benchmark]
    public long SystemLinq() => _data.Skip(10).Take(100).Sum(static value => (long)value);

    [Benchmark]
    public long VeloLinq() => _data.AsVelo().Skip(10).Take(100).Sum(static value => (long)value);
}
