using BenchmarkDotNet.Attributes;
using VeloLinq.Benchmark.Shared;
using VeloLinq.Extensions;

namespace VeloLinq.Benchmark.Benchmarks.Pipelines;

[MemoryDiagnoser]
public class ExtendedFactoriesAndLookupBenchmarks
{
    private int[] _data = [];
    private int[] _other = [];
    private object?[] _objects = [];
    private object[] _boxedInts = [];

    [ParamsSource(typeof(BenchmarkProfiles), nameof(BenchmarkProfiles.StandardSizes))]
    public int N { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _data = Enumerable.Range(0, N).ToArray();
        _other = Enumerable.Range(N / 2, N).ToArray();
        _objects = _data.Cast<object?>().Concat([null, "not-an-int", 3L]).ToArray();
        _boxedInts = _data.Select(static value => (object)value).ToArray();

        if (SystemRange() != VeloRange()
            || SystemRepeat() != VeloRepeat()
            || SystemDefaultIfEmpty() != VeloDefaultIfEmpty()
            || SystemOfType() != VeloOfType()
            || SystemCast() != VeloCast()
            || SystemLookup() != VeloLookup()
            || SystemGroupJoin() != VeloGroupJoin())
        {
            throw new InvalidOperationException("Factory/conversion/lookup benchmark implementations returned different results.");
        }
    }

    [Benchmark(Baseline = true)]
    public long SystemRange() => Enumerable.Range(5, N).Sum(static value => (long)value);

    [Benchmark]
    public long VeloRange() => VeloExtensions.Range(5, N).Sum(static value => (long)value);

    [Benchmark]
    public long SystemRepeat() => Enumerable.Repeat(17, N).Sum(static value => (long)value);

    [Benchmark]
    public long VeloRepeat() => VeloExtensions.Repeat(17, N).Sum(static value => (long)value);

    [Benchmark]
    public int SystemDefaultIfEmpty() => Array.Empty<int>().DefaultIfEmpty(9).Sum();

    [Benchmark]
    public int VeloDefaultIfEmpty() => VeloExtensions.Empty<int>().DefaultIfEmpty(9).Sum();

    [Benchmark]
    public int SystemOfType() => _objects.OfType<int>().Count();

    [Benchmark]
    public int VeloOfType() => _objects.AsVelo().OfType<int>().Count();

    [Benchmark]
    public long SystemCast() => _boxedInts.Cast<int>().Sum(static value => (long)value);

    [Benchmark]
    public long VeloCast() => _boxedInts.AsVelo().Cast<int>().Sum(static value => (long)value);

    [Benchmark]
    public int SystemLookup() => _data.ToLookup(static value => value % 31).Count;

    [Benchmark]
    public int VeloLookup() => _data.AsVelo().ToLookup(static value => value % 31).Count;

    [Benchmark]
    public long SystemGroupJoin() => _data.GroupJoin(_other, static value => value % 31, static value => value % 31,
        static (_, group) => (long)group.Count()).Sum();

    [Benchmark]
    public long VeloGroupJoin() => _data.AsVelo().GroupJoin(_other, static value => value % 31, static value => value % 31,
        static (_, group) => (long)group.Count()).Sum();
}
