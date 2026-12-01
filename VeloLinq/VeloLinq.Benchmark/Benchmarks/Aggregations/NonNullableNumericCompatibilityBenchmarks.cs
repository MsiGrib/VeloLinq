using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using VeloLinq.Benchmark.Shared;
using VeloLinq.Extensions;

namespace VeloLinq.Benchmark.Benchmarks.Aggregations;

/// <summary>
/// Benchmarks the numeric terminal kernels whose accumulator types must match System.Linq.
/// The test data is selected to avoid overflow during the performance measurements;
/// overflow and precision edge cases are covered by unit tests.
/// </summary>
[MemoryDiagnoser]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
[CategoriesColumn]
public class NonNullableNumericCompatibilityBenchmarks
{
    private float[] _single = [];
    private long[] _int64 = [];

    [ParamsSource(typeof(BenchmarkProfiles), nameof(BenchmarkProfiles.StandardSizes))]
    public int N { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _single = Enumerable.Range(1, N).Select(static value => value / 7f).ToArray();
        _int64 = Enumerable.Range(1, N).Select(static value => (long)value).ToArray();

        Validate(System.Linq.Enumerable.Sum(_single), _single.AsVelo().Sum());
        Validate(System.Linq.Enumerable.Sum(_single, static value => value),
            _single.AsVelo().Sum(static value => value));
        Validate(System.Linq.Enumerable.Average(_int64), _int64.AsVelo().Average());
        Validate(System.Linq.Enumerable.Average(_int64, static value => value),
            _int64.AsVelo().Average(static value => value));
    }

    private static void Validate<T>(T expected, T actual)
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual))
            throw new InvalidOperationException($"System.Linq and VeloLinq differ: expected {expected}, got {actual}.");
    }

    [Benchmark(Baseline = true), BenchmarkCategory("Sum.Single.Source")]
    public float SystemSumSingle() => System.Linq.Enumerable.Sum(_single);

    [Benchmark, BenchmarkCategory("Sum.Single.Source")]
    public float VeloSumSingle() => _single.AsVelo().Sum();

    [Benchmark(Baseline = true), BenchmarkCategory("Sum.Single.Selector")]
    public float SystemSumSingleSelector()
        => System.Linq.Enumerable.Sum(_single, static value => value);

    [Benchmark, BenchmarkCategory("Sum.Single.Selector")]
    public float VeloSumSingleSelector()
        => _single.AsVelo().Sum(static value => value);

    [Benchmark(Baseline = true), BenchmarkCategory("Average.Int64.Source")]
    public double SystemAverageInt64() => System.Linq.Enumerable.Average(_int64);

    [Benchmark, BenchmarkCategory("Average.Int64.Source")]
    public double VeloAverageInt64() => _int64.AsVelo().Average();

    [Benchmark(Baseline = true), BenchmarkCategory("Average.Int64.Selector")]
    public double SystemAverageInt64Selector()
        => System.Linq.Enumerable.Average(_int64, static value => value);

    [Benchmark, BenchmarkCategory("Average.Int64.Selector")]
    public double VeloAverageInt64Selector()
        => _int64.AsVelo().Average(static value => value);
}
