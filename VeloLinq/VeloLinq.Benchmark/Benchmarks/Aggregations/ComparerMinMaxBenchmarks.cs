using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using VeloLinq.Benchmark.Shared;
using VeloLinq.Extensions;

namespace VeloLinq.Benchmark.Benchmarks.Aggregations;

[MemoryDiagnoser]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
[CategoriesColumn]
public class ComparerMinMaxBenchmarks
{
    private string[] _values = [];
    private static readonly StringComparer s_comparer = StringComparer.OrdinalIgnoreCase;

    [ParamsSource(typeof(BenchmarkProfiles), nameof(BenchmarkProfiles.StandardSizes))]
    public int N { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _values = Enumerable.Range(0, N).Select(value => $"value-{N - value:D8}").ToArray();
        if (SystemMin() != VeloMin() || SystemMax() != VeloMax())
            throw new InvalidOperationException("System.Linq and VeloLinq comparer aggregates returned different values.");
    }

    [Benchmark(Baseline = true), BenchmarkCategory("Min.Comparer")]
    public string? SystemMin() => Enumerable.Min(_values, s_comparer);

    [Benchmark, BenchmarkCategory("Min.Comparer")]
    public string? VeloMin() => _values.AsVelo().Min(s_comparer);

    [Benchmark(Baseline = true), BenchmarkCategory("Max.Comparer")]
    public string? SystemMax() => Enumerable.Max(_values, s_comparer);

    [Benchmark, BenchmarkCategory("Max.Comparer")]
    public string? VeloMax() => _values.AsVelo().Max(s_comparer);
}
