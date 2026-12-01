using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using VeloLinq.Benchmark.Shared;
using VeloLinq.Extensions;

namespace VeloLinq.Benchmark.Benchmarks.Pipelines;

/// <summary>
/// Compares Span-backed VeloLinq operators with System.Linq over the exact same
/// backing array. No array copy is included in the VeloLinq path.
/// </summary>
[MemoryDiagnoser]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
[CategoriesColumn]
public class SpanSequenceBenchmarks
{
    private Func<int, bool> _firstPredicate = null!;
    private Func<int, bool> _lastPredicate = null!;
    private Func<int, bool> _anyPredicate = null!;

    private int[] _values = [];
    private long[] _longValues = [];

    [ParamsSource(typeof(BenchmarkProfiles), nameof(BenchmarkProfiles.StandardSizes))]
    public int N { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _values = Enumerable.Range(0, N).ToArray();
        _longValues = Enumerable.Range(0, N).Select(static value => (long)value).ToArray();

        _firstPredicate = value => value > N / 2;
        _lastPredicate = value => value < N / 2;
        _anyPredicate = value => value == N - 1;

        EnsureSequenceEqual(SystemWhereToArray(), VeloWhereToArray());
        EnsureSequenceEqual(SystemSelectToArray(), VeloSelectToArray());
        EnsureEqual(SystemCountPredicate(), VeloCountPredicate());
        EnsureEqual(SystemLongCountPredicate(), VeloLongCountPredicate());
        EnsureEqual(SystemSum(), VeloSum());
        EnsureEqual(SystemSumSelector(), VeloSumSelector());
        EnsureEqual(SystemAverage(), VeloAverage());
        EnsureEqual(SystemAverageSelector(), VeloAverageSelector());
        EnsureEqual(SystemMinSelector(), VeloMinSelector());
        EnsureEqual(SystemMaxSelector(), VeloMaxSelector());
        EnsureEqual(SystemFirstPredicate(), VeloFirstPredicate());
        EnsureEqual(SystemLastPredicate(), VeloLastPredicate());
        EnsureEqual(SystemFirstOrDefaultDefault(), VeloFirstOrDefaultDefault());
        EnsureEqual(SystemLastOrDefaultDefault(), VeloLastOrDefaultDefault());
        EnsureEqual(SystemAnyPredicate(), VeloAnyPredicate());
        EnsureEqual(SystemAllPredicate(), VeloAllPredicate());
        EnsureSequenceEqual(SystemSkipTakeToArray(), VeloSkipTakeToArray());
        EnsureSequenceEqual(SystemToList(), VeloToList());
        EnsureSetEqual(SystemToHashSet(), VeloToHashSet());
        EnsureDictionaryEqual(SystemToDictionary(), VeloToDictionary());
    }

    private static void EnsureEqual<T>(T expected, T actual)
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual))
            throw new InvalidOperationException($"System.Linq and VeloLinq differ: expected {expected}, got {actual}.");
    }

    private static void EnsureSequenceEqual(IEnumerable<int> expected, IEnumerable<int> actual)
    {
        if (!expected.SequenceEqual(actual))
            throw new InvalidOperationException("System.Linq and VeloLinq returned different sequences.");
    }

    private static void EnsureSetEqual(HashSet<int> expected, HashSet<int> actual)
    {
        if (!expected.SetEquals(actual))
            throw new InvalidOperationException("System.Linq and VeloLinq returned different sets.");
    }

    private static void EnsureDictionaryEqual(Dictionary<int, int> expected, Dictionary<int, int> actual)
    {
        if (expected.Count != actual.Count
            || expected.Any(pair => !actual.TryGetValue(pair.Key, out int value) || value != pair.Value))
        {
            throw new InvalidOperationException("System.Linq and VeloLinq returned different dictionaries.");
        }
    }

    [Benchmark(Baseline = true), BenchmarkCategory("Span.Where.ToArray")]
    public int[] SystemWhereToArray() => System.Linq.Enumerable.Where(_values, static value => (value & 1) == 0).ToArray();

    [Benchmark, BenchmarkCategory("Span.Where.ToArray")]
    public int[] VeloWhereToArray() => _values.AsSpan().AsVelo().Where(static value => (value & 1) == 0).ToArray();

    [Benchmark(Baseline = true), BenchmarkCategory("Span.Select.ToArray")]
    public int[] SystemSelectToArray() => System.Linq.Enumerable.Select(_values, static value => value * 2).ToArray();

    [Benchmark, BenchmarkCategory("Span.Select.ToArray")]
    public int[] VeloSelectToArray() => _values.AsSpan().AsVelo().Select(static value => value * 2).ToArray();

    [Benchmark(Baseline = true), BenchmarkCategory("Span.Count.Predicate")]
    public int SystemCountPredicate() => System.Linq.Enumerable.Count(_values, static value => (value & 1) == 0);

    [Benchmark, BenchmarkCategory("Span.Count.Predicate")]
    public int VeloCountPredicate() => _values.AsSpan().AsVelo().Count(static value => (value & 1) == 0);

    [Benchmark(Baseline = true), BenchmarkCategory("Span.LongCount.Predicate")]
    public long SystemLongCountPredicate() => System.Linq.Enumerable.LongCount(_values, static value => (value & 1) == 0);

    [Benchmark, BenchmarkCategory("Span.LongCount.Predicate")]
    public long VeloLongCountPredicate() => _values.AsSpan().AsVelo().LongCount(static value => (value & 1) == 0);

    [Benchmark(Baseline = true), BenchmarkCategory("Span.Sum.Source")]
    public long SystemSum() => System.Linq.Enumerable.Sum(_longValues);

    [Benchmark, BenchmarkCategory("Span.Sum.Source")]
    public long VeloSum() => _longValues.AsSpan().AsVelo().Sum();

    [Benchmark(Baseline = true), BenchmarkCategory("Span.Sum.Selector")]
    public long SystemSumSelector() => System.Linq.Enumerable.Sum(_values, static value => (long)value * 2);

    [Benchmark, BenchmarkCategory("Span.Sum.Selector")]
    public long VeloSumSelector() => _values.AsSpan().AsVelo().Sum(static value => (long)value * 2);

    [Benchmark(Baseline = true), BenchmarkCategory("Span.Average.Source")]
    public double SystemAverage() => System.Linq.Enumerable.Average(_values);

    [Benchmark, BenchmarkCategory("Span.Average.Source")]
    public double VeloAverage() => _values.AsSpan().AsVelo().Average();

    [Benchmark(Baseline = true), BenchmarkCategory("Span.Average.Selector")]
    public double SystemAverageSelector() => System.Linq.Enumerable.Average(_values, static value => value * 2);

    [Benchmark, BenchmarkCategory("Span.Average.Selector")]
    public double VeloAverageSelector() => _values.AsSpan().AsVelo().Average(static value => value * 2);

    [Benchmark(Baseline = true), BenchmarkCategory("Span.Min.Selector")]
    public int SystemMinSelector() => System.Linq.Enumerable.Min(_values, static value => -value);

    [Benchmark, BenchmarkCategory("Span.Min.Selector")]
    public int VeloMinSelector() => _values.AsSpan().AsVelo().Min(static value => -value);

    [Benchmark(Baseline = true), BenchmarkCategory("Span.Max.Selector")]
    public int SystemMaxSelector() => System.Linq.Enumerable.Max(_values, static value => -value);

    [Benchmark, BenchmarkCategory("Span.Max.Selector")]
    public int VeloMaxSelector() => _values.AsSpan().AsVelo().Max(static value => -value);

    [Benchmark(Baseline = true), BenchmarkCategory("Span.First.Predicate")]
    public int SystemFirstPredicate()
    => System.Linq.Enumerable.First(_values, _firstPredicate);

    [Benchmark, BenchmarkCategory("Span.First.Predicate")]
    public int VeloFirstPredicate()
        => _values.AsSpan().AsVelo().First(_firstPredicate);


    [Benchmark(Baseline = true), BenchmarkCategory("Span.Last.Predicate")]
    public int SystemLastPredicate()
        => System.Linq.Enumerable.Last(_values, _lastPredicate);

    [Benchmark, BenchmarkCategory("Span.Last.Predicate")]
    public int VeloLastPredicate()
        => _values.AsSpan().AsVelo().Last(_lastPredicate);


    [Benchmark(Baseline = true), BenchmarkCategory("Span.Any.Predicate")]
    public bool SystemAnyPredicate()
        => System.Linq.Enumerable.Any(_values, _anyPredicate);

    [Benchmark, BenchmarkCategory("Span.Any.Predicate")]
    public bool VeloAnyPredicate()
        => _values.AsSpan().AsVelo().Any(_anyPredicate);

    [Benchmark(Baseline = true), BenchmarkCategory("Span.FirstOrDefault.Default")]
    public int SystemFirstOrDefaultDefault() => System.Linq.Enumerable.FirstOrDefault(_values, -1);

    [Benchmark, BenchmarkCategory("Span.FirstOrDefault.Default")]
    public int VeloFirstOrDefaultDefault() => _values.AsSpan().AsVelo().FirstOrDefault(-1);

    [Benchmark(Baseline = true), BenchmarkCategory("Span.LastOrDefault.Default")]
    public int SystemLastOrDefaultDefault() => System.Linq.Enumerable.LastOrDefault(_values, -1);

    [Benchmark, BenchmarkCategory("Span.LastOrDefault.Default")]
    public int VeloLastOrDefaultDefault() => _values.AsSpan().AsVelo().LastOrDefault(-1);

    [Benchmark(Baseline = true), BenchmarkCategory("Span.All.Predicate")]
    public bool SystemAllPredicate() => System.Linq.Enumerable.All(_values, static value => value >= 0);

    [Benchmark, BenchmarkCategory("Span.All.Predicate")]
    public bool VeloAllPredicate() => _values.AsSpan().AsVelo().All(static value => value >= 0);

    [Benchmark(Baseline = true), BenchmarkCategory("Span.Skip.Take.ToArray")]
    public int[] SystemSkipTakeToArray()
        => System.Linq.Enumerable.Take(System.Linq.Enumerable.Skip(_values, N / 4), N / 2).ToArray();

    [Benchmark, BenchmarkCategory("Span.Skip.Take.ToArray")]
    public int[] VeloSkipTakeToArray() => _values.AsSpan().AsVelo().Skip(N / 4).Take(N / 2).ToArray();

    [Benchmark(Baseline = true), BenchmarkCategory("Span.ToList")]
    public List<int> SystemToList() => System.Linq.Enumerable.ToList(_values);

    [Benchmark, BenchmarkCategory("Span.ToList")]
    public List<int> VeloToList() => _values.AsSpan().AsVelo().ToList();

    [Benchmark(Baseline = true), BenchmarkCategory("Span.ToHashSet")]
    public HashSet<int> SystemToHashSet() => System.Linq.Enumerable.ToHashSet(_values);

    [Benchmark, BenchmarkCategory("Span.ToHashSet")]
    public HashSet<int> VeloToHashSet() => _values.AsSpan().AsVelo().ToHashSet();

    [Benchmark(Baseline = true), BenchmarkCategory("Span.ToDictionary")]
    public Dictionary<int, int> SystemToDictionary()
        => System.Linq.Enumerable.ToDictionary(_values, static value => value, static value => value * 2);

    [Benchmark, BenchmarkCategory("Span.ToDictionary")]
    public Dictionary<int, int> VeloToDictionary()
        => _values.AsSpan().AsVelo().ToDictionary(static value => value, static value => value * 2);
}
