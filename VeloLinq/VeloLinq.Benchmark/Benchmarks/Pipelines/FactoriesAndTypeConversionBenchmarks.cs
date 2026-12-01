using System.Collections;
using BenchmarkDotNet.Attributes;
using VeloLinq.Benchmark.Shared;
using VeloLinq.Extensions;

namespace VeloLinq.Benchmark.Benchmarks.Pipelines;

[MemoryDiagnoser]
public class FactoriesAndTypeConversionBenchmarks
{
    private ArrayList _integers = [];
    private ArrayList _mixed = [];

    [ParamsSource(typeof(BenchmarkProfiles), nameof(BenchmarkProfiles.StandardSizes))]
    public int N { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _integers = [with(N)];
        _mixed = [with(N * 2)];
        for (int i = 0; i < N; i++)
        {
            _integers.Add(i);
            _mixed.Add(i);
            _mixed.Add(i.ToString());
        }

        if (SystemEmptyCount() != VeloEmptyCount()
            || SystemCastSum() != VeloCastSum()
            || SystemOfTypeSum() != VeloOfTypeSum())
        {
            throw new InvalidOperationException("Factory/type-conversion benchmark implementations returned different results.");
        }
    }

    [Benchmark(Baseline = true)]
    public int SystemEmptyCount() => Enumerable.Empty<int>().Count();

    [Benchmark]
    public int VeloEmptyCount() => VeloExtensions.Empty<int>().Count();

    [Benchmark]
    public long SystemCastSum() => Enumerable.Cast<int>(_integers).Sum(static value => (long)value);

    [Benchmark]
    public long VeloCastSum() => _integers.AsVelo().Cast<int>().Sum(static value => (long)value);

    [Benchmark]
    public long SystemOfTypeSum() => Enumerable.OfType<int>(_mixed).Sum(static value => (long)value);

    [Benchmark]
    public long VeloOfTypeSum() => _mixed.AsVelo().OfType<int>().Sum(static value => (long)value);
}
