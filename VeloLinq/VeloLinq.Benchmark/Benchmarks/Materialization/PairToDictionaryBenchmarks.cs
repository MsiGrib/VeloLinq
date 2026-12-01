using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using VeloLinq.Benchmark.Shared;
using VeloLinq.Extensions;

namespace VeloLinq.Benchmark.Benchmarks.Materialization;

[MemoryDiagnoser]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
[CategoriesColumn]
public class PairToDictionaryBenchmarks
{
    private KeyValuePair<string, int>[] _pairs = [];
    private (string Key, int Value)[] _tuples = [];

    [ParamsSource(typeof(BenchmarkProfiles), nameof(BenchmarkProfiles.StandardSizes))]
    public int N { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _pairs = Enumerable.Range(0, N).Select(static value => new KeyValuePair<string, int>($"key-{value}", value)).ToArray();
        _tuples = _pairs.Select(static pair => (pair.Key, pair.Value)).ToArray();
        Validate(System.Linq.Enumerable.ToDictionary(_pairs), _pairs.AsVelo().ToDictionary());
        Validate(System.Linq.Enumerable.ToDictionary(_pairs, StringComparer.Ordinal), _pairs.AsVelo().ToDictionary(StringComparer.Ordinal));
        Validate(System.Linq.Enumerable.ToDictionary(_tuples), _tuples.AsVelo().ToDictionary());
        Validate(System.Linq.Enumerable.ToDictionary(_tuples, StringComparer.Ordinal), _tuples.AsVelo().ToDictionary(StringComparer.Ordinal));
    }

    private static void Validate(Dictionary<string, int> expected, Dictionary<string, int> actual)
    {
        if (expected.Count != actual.Count || expected.Any(pair => !actual.TryGetValue(pair.Key, out int value) || value != pair.Value))
            throw new InvalidOperationException("System.Linq and VeloLinq ToDictionary results differ.");
    }

    [Benchmark(Baseline = true), BenchmarkCategory("ToDictionary.KeyValuePair.DefaultComparer")]
    public Dictionary<string, int> SystemKeyValuePairDefault() => System.Linq.Enumerable.ToDictionary(_pairs);

    [Benchmark, BenchmarkCategory("ToDictionary.KeyValuePair.DefaultComparer")]
    public Dictionary<string, int> VeloKeyValuePairDefault() => _pairs.AsVelo().ToDictionary();

    [Benchmark(Baseline = true), BenchmarkCategory("ToDictionary.KeyValuePair.CustomComparer")]
    public Dictionary<string, int> SystemKeyValuePairComparer() => System.Linq.Enumerable.ToDictionary(_pairs, StringComparer.Ordinal);

    [Benchmark, BenchmarkCategory("ToDictionary.KeyValuePair.CustomComparer")]
    public Dictionary<string, int> VeloKeyValuePairComparer() => _pairs.AsVelo().ToDictionary(StringComparer.Ordinal);

    [Benchmark(Baseline = true), BenchmarkCategory("ToDictionary.ValueTuple.DefaultComparer")]
    public Dictionary<string, int> SystemValueTupleDefault() => System.Linq.Enumerable.ToDictionary(_tuples);

    [Benchmark, BenchmarkCategory("ToDictionary.ValueTuple.DefaultComparer")]
    public Dictionary<string, int> VeloValueTupleDefault() => _tuples.AsVelo().ToDictionary();

    [Benchmark(Baseline = true), BenchmarkCategory("ToDictionary.ValueTuple.CustomComparer")]
    public Dictionary<string, int> SystemValueTupleComparer() => System.Linq.Enumerable.ToDictionary(_tuples, StringComparer.Ordinal);

    [Benchmark, BenchmarkCategory("ToDictionary.ValueTuple.CustomComparer")]
    public Dictionary<string, int> VeloValueTupleComparer() => _tuples.AsVelo().ToDictionary(StringComparer.Ordinal);
}
