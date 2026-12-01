using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Engines;
using VeloLinq.Benchmark.Shared;
using VeloLinq.Extensions;

namespace VeloLinq.Benchmark.Benchmarks.Materialization;

[MemoryDiagnoser]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
[CategoriesColumn]
public class AsEnumerableInteropBenchmarks
{
    private readonly Consumer _consumer = new();
    private int[] _values = [];
    private VeloLinq.Structures.Abstractions.VeloSequence<int,
        VeloLinq.Structures.Sources.ArraySource<int>,
        VeloLinq.Structures.Sources.ArrayEnumerator<int>> _velo;

    [ParamsSource(typeof(BenchmarkProfiles), nameof(BenchmarkProfiles.StandardSizes))]
    public int N { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _values = Enumerable.Range(0, N).ToArray();
        _velo = _values.AsVelo();
        IEnumerable<int> expected = Enumerable.AsEnumerable(_values);
        IEnumerable<int> actual = _velo.AsEnumerable();
        if (!expected.SequenceEqual(actual))
            throw new InvalidOperationException("AsEnumerable changed the sequence contents.");
    }

    [Benchmark(Baseline = true), BenchmarkCategory("AsEnumerable.Interop")]
    public void SystemLinqAsEnumerable()
        => Enumerable.AsEnumerable(_values).Consume(_consumer);

    [Benchmark, BenchmarkCategory("AsEnumerable.Interop")]
    public void VeloLinqAsEnumerable()
        => _velo.AsEnumerable().Consume(_consumer);
}
