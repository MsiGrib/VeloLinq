using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using VeloLinq.Extensions;

namespace VeloLinq.Benchmark.Benchmarks.Aggregations;

[MemoryDiagnoser]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
[CategoriesColumn]
public class NullableSumAverageBenchmarks
{
    private int?[] _int32 = Array.Empty<int?>();
    private long?[] _int64 = Array.Empty<long?>();
    private float?[] _single = Array.Empty<float?>();
    private double?[] _double = Array.Empty<double?>();
    private decimal?[] _decimal = Array.Empty<decimal?>();
    private NullableRow[] _rows = Array.Empty<NullableRow>();

    private readonly record struct NullableRow(int? Int32, long? Int64, float? Single, double? Double, decimal? Decimal);

    [Params(100, 1_000, 10_000, 100_000)]
    public int N { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        int?[] baseValues = Enumerable.Range(1, N).Select(static value => value % 10 == 0 ? (int?)null : value % 10).ToArray();
        _int32 = baseValues;
        _int64 = baseValues.Select(static value => value.HasValue ? (long?)value.Value : null).ToArray();
        _single = baseValues.Select(static value => value.HasValue ? (float?)value.Value / 3f : null).ToArray();
        _double = baseValues.Select(static value => value.HasValue ? (double?)value.Value / 3d : null).ToArray();
        _decimal = baseValues.Select(static value => value.HasValue ? (decimal?)value.Value / 3m : null).ToArray();
        _rows = Enumerable.Range(1, N).Select(static value => value % 10 == 0
            ? new NullableRow(null, null, null, null, null)
            : new NullableRow(value % 10, value % 10, (value % 10) / 3f, (value % 10) / 3d, (value % 10) / 3m)).ToArray();

        ValidatePair(SystemLinqSumInt32(), VeloLinqSumInt32());
        ValidatePair(SystemLinqSumInt64(), VeloLinqSumInt64());
        ValidatePair(SystemLinqSumSingle(), VeloLinqSumSingle());
        ValidatePair(SystemLinqSumDouble(), VeloLinqSumDouble());
        ValidatePair(SystemLinqSumDecimal(), VeloLinqSumDecimal());
        ValidatePair(SystemLinqAverageInt32(), VeloLinqAverageInt32());
        ValidatePair(SystemLinqAverageInt64(), VeloLinqAverageInt64());
        ValidatePair(SystemLinqAverageSingle(), VeloLinqAverageSingle());
        ValidatePair(SystemLinqAverageDouble(), VeloLinqAverageDouble());
        ValidatePair(SystemLinqAverageDecimal(), VeloLinqAverageDecimal());
        ValidatePair(SystemLinqSumInt32Selector(), VeloLinqSumInt32Selector());
        ValidatePair(SystemLinqSumInt64Selector(), VeloLinqSumInt64Selector());
        ValidatePair(SystemLinqSumSingleSelector(), VeloLinqSumSingleSelector());
        ValidatePair(SystemLinqSumDoubleSelector(), VeloLinqSumDoubleSelector());
        ValidatePair(SystemLinqSumDecimalSelector(), VeloLinqSumDecimalSelector());
        ValidatePair(SystemLinqAverageInt32Selector(), VeloLinqAverageInt32Selector());
        ValidatePair(SystemLinqAverageInt64Selector(), VeloLinqAverageInt64Selector());
        ValidatePair(SystemLinqAverageSingleSelector(), VeloLinqAverageSingleSelector());
        ValidatePair(SystemLinqAverageDoubleSelector(), VeloLinqAverageDoubleSelector());
        ValidatePair(SystemLinqAverageDecimalSelector(), VeloLinqAverageDecimalSelector());
    }

    private static void ValidatePair<T>(T expected, T actual)
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual))
            throw new InvalidOperationException($"System.Linq and VeloLinq differ: expected {expected}, got {actual}.");
    }

    [Benchmark(Baseline = true), BenchmarkCategory("Sum.Int32.Source")] public int? SystemLinqSumInt32() => Enumerable.Sum(_int32);
    [Benchmark, BenchmarkCategory("Sum.Int32.Source")] public int? VeloLinqSumInt32() => _int32.AsVelo().Sum();

    [Benchmark(Baseline = true), BenchmarkCategory("Average.Int32.Source")] public double? SystemLinqAverageInt32() => Enumerable.Average(_int32);
    [Benchmark, BenchmarkCategory("Average.Int32.Source")] public double? VeloLinqAverageInt32() => _int32.AsVelo().Average();

    [Benchmark(Baseline = true), BenchmarkCategory("Sum.Int32.Selector")] public int? SystemLinqSumInt32Selector() => Enumerable.Sum(_rows, static row => row.Int32);
    [Benchmark, BenchmarkCategory("Sum.Int32.Selector")] public int? VeloLinqSumInt32Selector() => _rows.AsVelo().Sum(static row => row.Int32);

    [Benchmark(Baseline = true), BenchmarkCategory("Average.Int32.Selector")] public double? SystemLinqAverageInt32Selector() => Enumerable.Average(_rows, static row => row.Int32);
    [Benchmark, BenchmarkCategory("Average.Int32.Selector")] public double? VeloLinqAverageInt32Selector() => _rows.AsVelo().Average(static row => row.Int32);

    [Benchmark(Baseline = true), BenchmarkCategory("Sum.Int64.Source")] public long? SystemLinqSumInt64() => Enumerable.Sum(_int64);
    [Benchmark, BenchmarkCategory("Sum.Int64.Source")] public long? VeloLinqSumInt64() => _int64.AsVelo().Sum();

    [Benchmark(Baseline = true), BenchmarkCategory("Average.Int64.Source")] public double? SystemLinqAverageInt64() => Enumerable.Average(_int64);
    [Benchmark, BenchmarkCategory("Average.Int64.Source")] public double? VeloLinqAverageInt64() => _int64.AsVelo().Average();

    [Benchmark(Baseline = true), BenchmarkCategory("Sum.Int64.Selector")] public long? SystemLinqSumInt64Selector() => Enumerable.Sum(_rows, static row => row.Int64);
    [Benchmark, BenchmarkCategory("Sum.Int64.Selector")] public long? VeloLinqSumInt64Selector() => _rows.AsVelo().Sum(static row => row.Int64);

    [Benchmark(Baseline = true), BenchmarkCategory("Average.Int64.Selector")] public double? SystemLinqAverageInt64Selector() => Enumerable.Average(_rows, static row => row.Int64);
    [Benchmark, BenchmarkCategory("Average.Int64.Selector")] public double? VeloLinqAverageInt64Selector() => _rows.AsVelo().Average(static row => row.Int64);

    [Benchmark(Baseline = true), BenchmarkCategory("Sum.Single.Source")] public float? SystemLinqSumSingle() => Enumerable.Sum(_single);
    [Benchmark, BenchmarkCategory("Sum.Single.Source")] public float? VeloLinqSumSingle() => _single.AsVelo().Sum();

    [Benchmark(Baseline = true), BenchmarkCategory("Average.Single.Source")] public float? SystemLinqAverageSingle() => Enumerable.Average(_single);
    [Benchmark, BenchmarkCategory("Average.Single.Source")] public float? VeloLinqAverageSingle() => _single.AsVelo().Average();

    [Benchmark(Baseline = true), BenchmarkCategory("Sum.Single.Selector")] public float? SystemLinqSumSingleSelector() => Enumerable.Sum(_rows, static row => row.Single);
    [Benchmark, BenchmarkCategory("Sum.Single.Selector")] public float? VeloLinqSumSingleSelector() => _rows.AsVelo().Sum(static row => row.Single);

    [Benchmark(Baseline = true), BenchmarkCategory("Average.Single.Selector")] public float? SystemLinqAverageSingleSelector() => Enumerable.Average(_rows, static row => row.Single);
    [Benchmark, BenchmarkCategory("Average.Single.Selector")] public float? VeloLinqAverageSingleSelector() => _rows.AsVelo().Average(static row => row.Single);

    [Benchmark(Baseline = true), BenchmarkCategory("Sum.Double.Source")] public double? SystemLinqSumDouble() => Enumerable.Sum(_double);
    [Benchmark, BenchmarkCategory("Sum.Double.Source")] public double? VeloLinqSumDouble() => _double.AsVelo().Sum();

    [Benchmark(Baseline = true), BenchmarkCategory("Average.Double.Source")] public double? SystemLinqAverageDouble() => Enumerable.Average(_double);
    [Benchmark, BenchmarkCategory("Average.Double.Source")] public double? VeloLinqAverageDouble() => _double.AsVelo().Average();

    [Benchmark(Baseline = true), BenchmarkCategory("Sum.Double.Selector")] public double? SystemLinqSumDoubleSelector() => Enumerable.Sum(_rows, static row => row.Double);
    [Benchmark, BenchmarkCategory("Sum.Double.Selector")] public double? VeloLinqSumDoubleSelector() => _rows.AsVelo().Sum(static row => row.Double);

    [Benchmark(Baseline = true), BenchmarkCategory("Average.Double.Selector")] public double? SystemLinqAverageDoubleSelector() => Enumerable.Average(_rows, static row => row.Double);
    [Benchmark, BenchmarkCategory("Average.Double.Selector")] public double? VeloLinqAverageDoubleSelector() => _rows.AsVelo().Average(static row => row.Double);

    [Benchmark(Baseline = true), BenchmarkCategory("Sum.Decimal.Source")] public decimal? SystemLinqSumDecimal() => Enumerable.Sum(_decimal);
    [Benchmark, BenchmarkCategory("Sum.Decimal.Source")] public decimal? VeloLinqSumDecimal() => _decimal.AsVelo().Sum();

    [Benchmark(Baseline = true), BenchmarkCategory("Average.Decimal.Source")] public decimal? SystemLinqAverageDecimal() => Enumerable.Average(_decimal);
    [Benchmark, BenchmarkCategory("Average.Decimal.Source")] public decimal? VeloLinqAverageDecimal() => _decimal.AsVelo().Average();

    [Benchmark(Baseline = true), BenchmarkCategory("Sum.Decimal.Selector")] public decimal? SystemLinqSumDecimalSelector() => Enumerable.Sum(_rows, static row => row.Decimal);
    [Benchmark, BenchmarkCategory("Sum.Decimal.Selector")] public decimal? VeloLinqSumDecimalSelector() => _rows.AsVelo().Sum(static row => row.Decimal);

    [Benchmark(Baseline = true), BenchmarkCategory("Average.Decimal.Selector")] public decimal? SystemLinqAverageDecimalSelector() => Enumerable.Average(_rows, static row => row.Decimal);
    [Benchmark, BenchmarkCategory("Average.Decimal.Selector")] public decimal? VeloLinqAverageDecimalSelector() => _rows.AsVelo().Average(static row => row.Decimal);

}
