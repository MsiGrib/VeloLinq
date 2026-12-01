using BenchmarkDotNet.Attributes;
using VeloLinq.Benchmark.Shared;
using VeloLinq.Extensions;

namespace VeloLinq.Benchmark.Benchmarks.Materialization;

[MemoryDiagnoser]
public class ExtendedMaterializationBenchmarks
{
    private int[] _data = [];

    [ParamsSource(typeof(BenchmarkProfiles), nameof(BenchmarkProfiles.StandardSizes))]
    public int N { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _data = Enumerable.Range(0, N).ToArray();
        List<int> systemList = SystemList();
        List<int> veloList = VeloList();
        HashSet<int> systemSet = SystemSet();
        HashSet<int> veloSet = VeloSet();
        Dictionary<int, int> systemDictionary = SystemDictionary();
        Dictionary<int, int> veloDictionary = VeloDictionary();

        if (!systemList.SequenceEqual(veloList)
            || !systemSet.SetEquals(veloSet)
            || !SystemSequenceEqual()
            || !VeloSequenceEqual()
            || systemDictionary.Count != veloDictionary.Count
            || systemDictionary.Any(pair => !veloDictionary.TryGetValue(pair.Key, out int value) || value != pair.Value))
        {
            throw new InvalidOperationException("Materialization benchmark implementations returned different results.");
        }
    }

    [Benchmark(Baseline = true)]
    public List<int> SystemList() => _data.ToList();

    [Benchmark]
    public List<int> VeloList() => _data.AsVelo().ToList();

    [Benchmark]
    public HashSet<int> SystemSet() => _data.ToHashSet();

    [Benchmark]
    public HashSet<int> VeloSet() => _data.AsVelo().ToHashSet();

    [Benchmark]
    public bool SystemSequenceEqual() => _data.SequenceEqual(_data);

    [Benchmark]
    public bool VeloSequenceEqual() => _data.AsVelo().SequenceEqual(_data);

    [Benchmark]
    public Dictionary<int, int> SystemDictionary() => _data.ToDictionary(static value => value);

    [Benchmark]
    public Dictionary<int, int> VeloDictionary() => _data.AsVelo().ToDictionary(static value => value);
}
