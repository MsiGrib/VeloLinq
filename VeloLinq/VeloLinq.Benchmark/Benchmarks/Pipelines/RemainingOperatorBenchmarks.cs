using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using VeloLinq.Benchmark.Shared;
using VeloLinq.Extensions;

namespace VeloLinq.Benchmark.Benchmarks.Pipelines;

[MemoryDiagnoser]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
[CategoriesColumn]
public class RemainingOperatorBenchmarks
{
    private int[] _values = [];
    private int[] _other = [];
    private int[] _single = [];
    private SortRow[] _rows = [];

    public readonly record struct SortRow(int Group, int Key);

    [ParamsSource(typeof(BenchmarkProfiles), nameof(BenchmarkProfiles.StandardSizes))]
    public int N { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _values = Enumerable.Range(0, N).ToArray();
        _other = Enumerable.Range(N / 2, N).ToArray();
        _single = [N];
        _rows = Enumerable.Range(0, N)
            .Select(static value => new SortRow(value % 17, value % 113))
            .ToArray();

        if (SystemElementAtOrDefault() != VeloElementAtOrDefault()
            || SystemFirstOrDefault() != VeloFirstOrDefault()
            || SystemLastOrDefault() != VeloLastOrDefault()
            || SystemSingleOrDefault() != VeloSingleOrDefault()
            || SystemMaxBy() != VeloMaxBy()
            || !SystemOrder().SequenceEqual(VeloOrder())
            || !SystemOrderByDescending().SequenceEqual(VeloOrderByDescending())
            || !SystemOrderDescending().SequenceEqual(VeloOrderDescending())
            || !SystemThenBy().SequenceEqual(VeloThenBy())
            || SystemSkipLast() != VeloSkipLast()
            || SystemUnion() != VeloUnion()
            || SystemTryGetNonEnumeratedCount() != VeloTryGetNonEnumeratedCount()
            || !System.Linq.Enumerable.SkipLast(_values, N / 3).SequenceEqual(_values.AsVelo().SkipLast(N / 3).ToArray())
            || !System.Linq.Enumerable.Union(_values, _other).SequenceEqual(_values.AsVelo().Union(_other.AsVelo()).ToArray()))
        {
            throw new InvalidOperationException("System.Linq and VeloLinq benchmark implementations returned different results.");
        }
    }

    [Benchmark(Baseline = true), BenchmarkCategory("ElementAtOrDefault.Index")]
    public int SystemElementAtOrDefault()
        => System.Linq.Enumerable.ElementAtOrDefault(_values, Index.FromEnd(1));

    [Benchmark, BenchmarkCategory("ElementAtOrDefault.Index")]
    public int VeloElementAtOrDefault()
        => _values.AsVelo().ElementAtOrDefault(Index.FromEnd(1));

    [Benchmark(Baseline = true), BenchmarkCategory("FirstOrDefault.DefaultValue")]
    public int SystemFirstOrDefault()
        => System.Linq.Enumerable.FirstOrDefault(_values, -1);

    [Benchmark, BenchmarkCategory("FirstOrDefault.DefaultValue")]
    public int VeloFirstOrDefault()
        => _values.AsVelo().FirstOrDefault(-1);

    [Benchmark(Baseline = true), BenchmarkCategory("LastOrDefault.DefaultValue")]
    public int SystemLastOrDefault()
        => System.Linq.Enumerable.LastOrDefault(_values, -1);

    [Benchmark, BenchmarkCategory("LastOrDefault.DefaultValue")]
    public int VeloLastOrDefault()
        => _values.AsVelo().LastOrDefault(-1);

    [Benchmark(Baseline = true), BenchmarkCategory("SingleOrDefault.DefaultValue")]
    public int SystemSingleOrDefault()
        => System.Linq.Enumerable.SingleOrDefault(_single, -1);

    [Benchmark, BenchmarkCategory("SingleOrDefault.DefaultValue")]
    public int VeloSingleOrDefault()
        => _single.AsVelo().SingleOrDefault(-1);

    [Benchmark(Baseline = true), BenchmarkCategory("MaxBy")]
    public int SystemMaxBy()
        => System.Linq.Enumerable.MaxBy(_values, static value => value);

    [Benchmark, BenchmarkCategory("MaxBy")]
    public int VeloMaxBy()
        => _values.AsVelo().MaxBy(static value => value)!;

    [Benchmark(Baseline = true), BenchmarkCategory("Order")]
    public int[] SystemOrder()
        => System.Linq.Enumerable.Order(_values).ToArray();

    [Benchmark, BenchmarkCategory("Order")]
    public int[] VeloOrder()
        => _values.AsVelo().Order().ToArray();

    [Benchmark(Baseline = true), BenchmarkCategory("OrderByDescending")]
    public int[] SystemOrderByDescending()
        => System.Linq.Enumerable.OrderByDescending(_values, static value => value).ToArray();

    [Benchmark, BenchmarkCategory("OrderByDescending")]
    public int[] VeloOrderByDescending()
        => _values.AsVelo().OrderByDescending(static value => value).ToArray();

    [Benchmark(Baseline = true), BenchmarkCategory("OrderDescending")]
    public int[] SystemOrderDescending()
        => System.Linq.Enumerable.OrderDescending(_values).ToArray();

    [Benchmark, BenchmarkCategory("OrderDescending")]
    public int[] VeloOrderDescending()
        => _values.AsVelo().OrderDescending().ToArray();

    [Benchmark(Baseline = true), BenchmarkCategory("ThenBy")]
    public SortRow[] SystemThenBy()
        => System.Linq.Enumerable.ThenBy(
            System.Linq.Enumerable.OrderBy(_rows, static row => row.Group),
            static row => row.Key).ToArray();

    [Benchmark, BenchmarkCategory("ThenBy")]
    public SortRow[] VeloThenBy()
        => _rows.AsVelo().OrderBy(static row => row.Group).ThenBy(static row => row.Key).ToArray();

    [Benchmark(Baseline = true), BenchmarkCategory("SkipLast")]
    public int SystemSkipLast()
        => System.Linq.Enumerable.SkipLast(_values, N / 3).Count();

    [Benchmark, BenchmarkCategory("SkipLast")]
    public int VeloSkipLast()
        => _values.AsVelo().SkipLast(N / 3).Count();

    [Benchmark(Baseline = true), BenchmarkCategory("Union")]
    public int SystemUnion()
        => System.Linq.Enumerable.Union(_values, _other).Count();

    [Benchmark, BenchmarkCategory("Union")]
    public int VeloUnion()
        => _values.AsVelo().Union(_other.AsVelo()).Count();

    [Benchmark(Baseline = true), BenchmarkCategory("TryGetNonEnumeratedCount")]
    public (bool Success, int Count) SystemTryGetNonEnumeratedCount()
    {
        bool success = System.Linq.Enumerable.TryGetNonEnumeratedCount(_values, out int count);
        return (success, count);
    }

    [Benchmark, BenchmarkCategory("TryGetNonEnumeratedCount")]
    public (bool Success, int Count) VeloTryGetNonEnumeratedCount()
    {
        bool success = _values.AsVelo().TryGetNonEnumeratedCount(out int count);
        return (success, count);
    }
}
