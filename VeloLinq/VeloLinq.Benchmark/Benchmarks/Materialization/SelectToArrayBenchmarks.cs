using BenchmarkDotNet.Attributes;
using VeloLinq.Benchmark.Shared;
using VeloLinq.Extensions;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Benchmark.Benchmarks.Materialization;

[MemoryDiagnoser]
public class SelectToArrayBenchmarks
{
    private int[] _data = [];

    [ParamsSource(typeof(BenchmarkProfiles), nameof(BenchmarkProfiles.ExtendedSizes))]
    public int N { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _data = BenchmarkData.Create(N);

        long[] expected = ManualFor();

        if (!expected.SequenceEqual(SystemLinqToArray()) || !expected.SequenceEqual(VeloToArray()))
            throw new InvalidOperationException("Benchmark implementations returned different results.");
    }

    [Benchmark(Baseline = true)]
    public long[] ManualFor()
    {
        long[] result = new long[_data.Length];

        for (int i = 0; i < _data.Length; i++)
            result[i] = (long)_data[i] * 2;

        return result;
    }

    [Benchmark]
    public long[] SystemLinqToArray()
        => _data
            .Select(static value => (long)value * 2)
            .ToArray();

    [Benchmark]
    public long[] VeloToArray()
        => _data
            .AsVelo()
            .Select(VeloSelector.Create<int, long, MultiplyByTwo>(new MultiplyByTwo()))
            .ToArray();
}
