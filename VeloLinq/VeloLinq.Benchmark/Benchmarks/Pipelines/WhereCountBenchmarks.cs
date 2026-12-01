using BenchmarkDotNet.Attributes;
using VeloLinq.Benchmark.Shared;
using VeloLinq.Extensions;

namespace VeloLinq.Benchmark.Benchmarks.Pipelines;

[MemoryDiagnoser]
public class WhereCountBenchmarks
{
    private int[] _data = [];

    [ParamsSource(typeof(BenchmarkProfiles), nameof(BenchmarkProfiles.ExtendedSizes))]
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
        {
            if (_data[i] % 3 == 0)
                count++;
        }

        return count;
    }

    [Benchmark]
    public int SystemLinq()
        => _data.Count(static value => value % 3 == 0);

    [Benchmark]
    public int VeloLinq()
        => _data.AsVelo().Where(new IsDivisibleByThree()).Count();
}
