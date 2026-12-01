using BenchmarkDotNet.Attributes;
using VeloLinq.Benchmark.Shared;
using VeloLinq.Extensions;

namespace VeloLinq.Benchmark.Benchmarks.Pipelines;

[MemoryDiagnoser]
public class OrderingGroupingJoinBenchmarks
{
    private int[] _outer = [];
    private int[] _inner = [];

    [ParamsSource(typeof(BenchmarkProfiles), nameof(BenchmarkProfiles.StandardSizes))]
    public int N { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _outer = Enumerable.Range(0, N).Select(static value => (value * 17) % 4096).ToArray();
        _inner = Enumerable.Range(0, N).Select(static value => (value * 13) % 4096).ToArray();
        if (SystemOrder() != VeloOrder()
            || SystemGroupBy() != VeloGroupBy()
            || SystemJoin() != VeloJoin()
            || SystemJoinTuple() != VeloJoinTuple()
            || SystemGroupJoin() != VeloGroupJoin())
        {
            throw new InvalidOperationException("Ordering/grouping/join benchmark implementations returned different results.");
        }
    }

    [Benchmark(Baseline = true)]
    public long SystemOrder() => _outer.OrderBy(static value => value % 31)
        .ThenByDescending(static value => value % 7)
        .Sum(static value => (long)value);

    [Benchmark]
    public long VeloOrder() => _outer.AsVelo().OrderBy(static value => value % 31)
        .ThenByDescending(static value => value % 7)
        .Sum(static value => (long)value);

    [Benchmark]
    public int SystemGroupBy() => _outer.GroupBy(static value => value % 32).Sum(static group => group.Count());

    [Benchmark]
    public int VeloGroupBy() => _outer.AsVelo().GroupBy(static value => value % 32).Sum(static group => group.Count());

    [Benchmark]
    public long SystemJoin() => _outer.Join(_inner, static value => value % 97, static value => value % 97,
        static (left, right) => (long)left + right).Sum();

    [Benchmark]
    public long VeloJoin() => _outer.AsVelo().Join(_inner, static value => value % 97, static value => value % 97,
        static (left, right) => (long)left + right).Sum();

    [Benchmark]
    public long SystemJoinTuple() => _outer.Join(_inner, static value => value % 97, static value => value % 97)
        .Sum(static pair => (long)pair.Outer + pair.Inner);

    [Benchmark]
    public long VeloJoinTuple() => _outer.AsVelo()
        .Join(_inner, static value => value % 97, static value => value % 97)
        .Sum(static pair => (long)pair.Outer + pair.Inner);

    [Benchmark]
    public long SystemGroupJoin() => _outer.GroupJoin(_inner, static value => value % 97, static value => value % 97)
        .Sum(static group => (long)group.Key * group.Count());

    [Benchmark]
    public long VeloGroupJoin() => _outer.AsVelo()
        .GroupJoin(_inner, static value => value % 97, static value => value % 97)
        .Sum(static group => (long)group.Key * group.Count());
}
