using BenchmarkDotNet.Attributes;
using VeloLinq.Benchmark.Shared;
using VeloLinq.Extensions;
using VeloLinq.Structures.Sources;

namespace VeloLinq.Benchmark.Benchmarks.Pipelines;

[MemoryDiagnoser]
public class LatestOperatorsBenchmarks
{
    private int[] _first = [];
    private int[] _second = [];
    private int[] _third = [];

    [ParamsSource(typeof(BenchmarkProfiles), nameof(BenchmarkProfiles.StandardSizes))]
    public int N { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _first = Enumerable.Range(0, N).Select(static value => value % 10_007).ToArray();
        _second = Enumerable.Range(0, N).Select(static value => (value * 3) % 10_007).ToArray();
        _third = Enumerable.Range(0, N).Select(static value => (value * 7) % 10_007).ToArray();

        if (SystemCountBy() != VeloCountBy()
            || SystemAggregateBy() != VeloAggregateBy()
            || SystemLeftJoin() != VeloLeftJoin()
            || SystemRightJoin() != VeloRightJoin()
            || SystemFullJoin() != VeloFullJoin()
            || SystemLeftJoinTuple() != VeloLeftJoinTuple()
            || SystemRightJoinTuple() != VeloRightJoinTuple()
            || SystemFullJoinTuple() != VeloFullJoinTuple()
            || SystemIndex() != VeloIndex()
            || SystemSequence() != VeloSequence()
            || SystemInfiniteSequence() != VeloInfiniteSequence()
            || SystemZipThree() != VeloZipThree()
            || !SystemTakeRange().SequenceEqual(VeloTakeRange()))
        {
            throw new InvalidOperationException("The modern LINQ benchmark implementations returned different results.");
        }
    }

    [Benchmark(Baseline = true)]
    public int SystemCountBy() => _first.CountBy(static value => value % 97).Sum(static pair => pair.Value);

    [Benchmark]
    public int VeloCountBy() => _first.AsVelo().CountBy(static value => value % 97).Sum(static pair => pair.Value);

    [Benchmark]
    public long SystemAggregateBy() => _first.AggregateBy(static value => value % 97, 0L,
        static (sum, value) => sum + value).Sum(static pair => pair.Value);

    [Benchmark]
    public long VeloAggregateBy() => _first.AsVelo().AggregateBy(static value => value % 97, 0L,
        static (sum, value) => sum + value).Sum(static pair => pair.Value);

    [Benchmark]
    public long SystemLeftJoin() => _first.LeftJoin(_second, static value => value % 127,
        static value => value % 127, static (left, right) => (long)left + right).Sum();

    [Benchmark]
    public long VeloLeftJoin() => _first.AsVelo().LeftJoin(_second, static value => value % 127,
        static value => value % 127, static (left, right) => (long)left + right).Sum();

    [Benchmark]
    public long SystemRightJoin() => _first.RightJoin(_second, static value => value % 127,
        static value => value % 127, static (left, right) => (long)left + right).Sum();

    [Benchmark]
    public long VeloRightJoin() => _first.AsVelo().RightJoin(_second, static value => value % 127,
        static value => value % 127, static (left, right) => (long)left + right).Sum();

    [Benchmark]
    public long SystemFullJoin() => _first.FullJoin(_second, static value => value % 127,
        static value => value % 127, static (left, right) => (long)left + right).Sum();

    [Benchmark]
    public long VeloFullJoin() => _first.AsVelo().FullJoin(_second, static value => value % 127,
        static value => value % 127, static (left, right) => (long)left + right).Sum();

    [Benchmark]
    public long SystemLeftJoinTuple() => _first.LeftJoin(_second,
        static value => value % 127, static value => value % 127)
        .Sum(static pair => (long)pair.Outer + pair.Inner);

    [Benchmark]
    public long VeloLeftJoinTuple() => _first.AsVelo().LeftJoin(_second,
        static value => value % 127, static value => value % 127)
        .Sum(static pair => (long)pair.Outer + pair.Inner);

    [Benchmark]
    public long SystemRightJoinTuple() => _first.RightJoin(_second,
        static value => value % 127, static value => value % 127)
        .Sum(static pair => pair.Outer + (long)pair.Inner);

    [Benchmark]
    public long VeloRightJoinTuple() => _first.AsVelo().RightJoin(_second,
        static value => value % 127, static value => value % 127)
        .Sum(static pair => pair.Outer + (long)pair.Inner);

    [Benchmark]
    public long SystemFullJoinTuple() => _first.FullJoin(_second,
        static value => value % 127, static value => value % 127)
        .Sum(static pair => pair.Outer + (long)pair.Inner);

    [Benchmark]
    public long VeloFullJoinTuple() => _first.AsVelo().FullJoin(_second,
        static value => value % 127, static value => value % 127)
        .Sum(static pair => pair.Outer + (long)pair.Inner);

    [Benchmark]
    public long SystemIndex() => _first.Index().Sum(static pair => (long)pair.Index + pair.Item);

    [Benchmark]
    public long VeloIndex() => _first.AsVelo().Index().Sum(static pair => (long)pair.Index + pair.Item);

    [Benchmark]
    public long SystemSequence() => Enumerable.Sequence(0, N - 1, 1).Sum(static value => (long)value);

    [Benchmark]
    public long VeloSequence() => VeloExtensions.Sequence(0, N - 1, 1).Sum(static value => (long)value);

    [Benchmark]
    public long SystemInfiniteSequence() => Enumerable.InfiniteSequence(0, 1).Take(N).Sum(static value => (long)value);

    [Benchmark]
    public long VeloInfiniteSequence() => VeloExtensions.InfiniteSequence(0, 1).Take(N).Sum(static value => (long)value);

    [Benchmark]
    public long SystemZipThree() =>
        _first.Zip(_second, _third)
            .Sum(static x => (long)x.First + x.Second + x.Third);

    [Benchmark]
    public long VeloZipThree()
    {
        static long resultSelector(int a, int b, int c) => (long)a + b + c;

        return VeloExtensions.Zip<
            int, int, int, long,
            ArraySource<int>, ArrayEnumerator<int>,
            ArraySource<int>, ArrayEnumerator<int>,
            ArraySource<int>, ArrayEnumerator<int>>(
                _first.AsVelo(),
                _second.AsVelo(),
                _third.AsVelo(),
resultSelector)
            .Sum();
    }

    [Benchmark]
    public int[] SystemTakeRange() => _first.Take(10..^10).ToArray();

    [Benchmark]
    public int[] VeloTakeRange() => _first.AsVelo().Take(10..^10).ToArray();

    [Benchmark]
    public int[] SystemShuffle() => _first.Shuffle().ToArray();

    [Benchmark]
    public int[] VeloShuffle() => _first.AsVelo().Shuffle().ToArray();
}
