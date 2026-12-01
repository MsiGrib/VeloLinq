using BenchmarkDotNet.Attributes;
using VeloLinq.Benchmark.Shared;
using VeloLinq.Extensions;

namespace VeloLinq.Benchmark.Benchmarks.Pipelines;

[MemoryDiagnoser]
public class ExtendedProjectionAndSetBenchmarks
{
    private int[] _data = [];
    private int[] _other = [];

    [ParamsSource(typeof(BenchmarkProfiles), nameof(BenchmarkProfiles.StandardSizes))]
    public int N { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _data = Enumerable.Range(0, N).ToArray();
        _other = Enumerable.Range(N / 2, N).ToArray();
        if (SystemSelectMany() != VeloSelectMany() || SystemSelectManyIndexed() != VeloSelectManyIndexed() || SystemExcept() != VeloExcept() || SystemIntersect() != VeloIntersect() || SystemDistinctBy() != VeloDistinctBy() || SystemExceptBy() != VeloExceptBy() || SystemIntersectBy() != VeloIntersectBy() || SystemUnionBy() != VeloUnionBy() || SystemTakeLast() != VeloTakeLast())
            throw new InvalidOperationException("Projection/set benchmark implementations returned different results.");
    }

    [Benchmark(Baseline = true)]
    public long SystemSelectMany() => _data.SelectMany(static value => new[] { value, value + 1 }).Sum(static value => (long)value);

    [Benchmark]
    public long VeloSelectMany() => _data.AsVelo().SelectMany(static value => new[] { value, value + 1 }).Sum(static value => (long)value);

    [Benchmark]
    public long SystemSelectManyIndexed() => _data.SelectMany(static (value, index) => new[] { value, value + index }).Sum(static value => (long)value);

    [Benchmark]
    public long VeloSelectManyIndexed() => _data.AsVelo().SelectMany(static (value, index) => new[] { value, value + index }).Sum(static value => (long)value);

    [Benchmark]
    public int SystemExcept() => _data.Except(_other).Count();

    [Benchmark]
    public int VeloExcept() => _data.AsVelo().Except(_other).Count();

    [Benchmark]
    public int SystemIntersect() => _data.Intersect(_other).Count();

    [Benchmark]
    public int VeloIntersect() => _data.AsVelo().Intersect(_other).Count();

    [Benchmark]
    public int SystemDistinctBy() => _data.DistinctBy(static value => value % 128).Count();

    [Benchmark]
    public int VeloDistinctBy() => _data.AsVelo().DistinctBy(static value => value % 128).Count();

    [Benchmark]
    public int SystemExceptBy() => _data.ExceptBy(_other, static value => value % 257).Count();

    [Benchmark]
    public int VeloExceptBy() => _data.AsVelo().ExceptBy(_other, static value => value % 257).Count();

    [Benchmark]
    public int SystemIntersectBy() => _data.IntersectBy(_other, static value => value % 257).Count();

    [Benchmark]
    public int VeloIntersectBy() => _data.AsVelo().IntersectBy(_other, static value => value % 257).Count();

    [Benchmark]
    public int SystemUnionBy() => _data.UnionBy(_other, static value => value % 257).Count();

    [Benchmark]
    public int VeloUnionBy() => _data.AsVelo().UnionBy(_other, static value => value % 257).Count();

    [Benchmark]
    public long SystemTakeLast() => _data.TakeLast(64).Sum(static value => (long)value);

    [Benchmark]
    public long VeloTakeLast() => _data.AsVelo().TakeLast(64).Sum(static value => (long)value);
}
