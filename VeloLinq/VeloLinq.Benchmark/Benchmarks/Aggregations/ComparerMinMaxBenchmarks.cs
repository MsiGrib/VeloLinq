using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using VeloLinq.Extensions;

namespace VeloLinq.Benchmark.Benchmarks.Aggregations;

[MemoryDiagnoser]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
[CategoriesColumn]
public class ComparerMinMaxBenchmarks
{
    private string[] _values = Array.Empty<string>();
    private static readonly StringComparer Comparer = StringComparer.OrdinalIgnoreCase;

    [Params(100, 1_000, 10_000, 100_000)]
    public int N { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _values = Enumerable.Range(0, N).Select(value => $"value-{N - value:D8}").ToArray();
        if (SystemMin() != VeloMin() || SystemMax() != VeloMax())
            throw new InvalidOperationException("System.Linq and VeloLinq comparer aggregates returned different values.");
    }

    [Benchmark(Baseline = true), BenchmarkCategory("Min.Comparer")]
    public string? SystemMin() => Enumerable.Min(_values, Comparer);

    [Benchmark, BenchmarkCategory("Min.Comparer")]
    public string? VeloMin() => _values.AsVelo().Min(Comparer);

    [Benchmark(Baseline = true), BenchmarkCategory("Max.Comparer")]
    public string? SystemMax() => Enumerable.Max(_values, Comparer);

    [Benchmark, BenchmarkCategory("Max.Comparer")]
    public string? VeloMax() => _values.AsVelo().Max(Comparer);
}
