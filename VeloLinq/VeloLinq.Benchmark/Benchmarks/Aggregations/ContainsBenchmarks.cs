using BenchmarkDotNet.Attributes;
using VeloLinq.Benchmark.Shared;
using VeloLinq.Extensions;

namespace VeloLinq.Benchmark.Benchmarks.Aggregations;

[MemoryDiagnoser]
public class ContainsBenchmarks
{
    private int[] _data = [];
    private int _needle;
    [ParamsSource(typeof(BenchmarkProfiles), nameof(BenchmarkProfiles.ExtendedSizes))]
    public int N { get; set; }
    [GlobalSetup]
    public void Setup()
    {
        _data = BenchmarkData.Create(N);
        _needle = -1;
        bool expected = ManualFor();
        if (SystemLinq() != expected || VeloLinq() != expected)
            throw new InvalidOperationException("Benchmark implementations returned different results.");
    }
    [Benchmark(Baseline = true)]
    public bool ManualFor()
    {
        for (int i = 0; i < _data.Length; i++)
        {
            if (_data[i] == _needle)
                return true;
        }

        return false;
    }
    [Benchmark]
    public bool SystemLinq() => _data.Contains(_needle);
    [Benchmark]
    public bool VeloLinq() => _data.AsVelo().Contains(_needle);
}
