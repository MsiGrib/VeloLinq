using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using VeloLinq.Extensions;

namespace VeloLinq.Benchmark.Benchmarks.Materialization;

[MemoryDiagnoser]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
[CategoriesColumn]
public class AsEnumerableInteropBenchmarks
{
    private int[] _values = Array.Empty<int>();
    private VeloLinq.Structures.Abstractions.VeloSequence<int,
        VeloLinq.Structures.Sources.ArraySource<int>,
        VeloLinq.Structures.Sources.ArrayEnumerator<int>> _velo;

    [Params(100, 1_000, 10_000, 100_000)]
    public int N { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _values = Enumerable.Range(0, N).ToArray();
        _velo = _values.AsVelo();
        IEnumerable<int> expected = System.Linq.Enumerable.AsEnumerable(_values);
        IEnumerable<int> actual = _velo.AsEnumerable();
        if (!expected.SequenceEqual(actual))
            throw new InvalidOperationException("AsEnumerable changed the sequence contents.");
    }

    [Benchmark(Baseline = true), BenchmarkCategory("AsEnumerable.Interop")]
    public IEnumerable<int> SystemLinqAsEnumerable()
        => System.Linq.Enumerable.AsEnumerable(_values);

    [Benchmark, BenchmarkCategory("AsEnumerable.Interop")]
    public IEnumerable<int> VeloLinqAsEnumerable()
        => _velo.AsEnumerable();
}
