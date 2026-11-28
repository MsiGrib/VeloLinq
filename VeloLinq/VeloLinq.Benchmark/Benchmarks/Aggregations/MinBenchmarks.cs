using BenchmarkDotNet.Attributes;
using VeloLinq.Extensions;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Benchmark.Benchmarks.Aggregations;

[MemoryDiagnoser]
public class MinBenchmarks
{
    private int[] _data = Array.Empty<int>();

    [Params(10, 100, 1_000, 10_000, 100_000, 1_000_000)]
    public int N { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _data = Enumerable.Range(1, N).ToArray();

        int expected = ManualFor();

        if (SystemLinq() != expected || VeloLinq() != expected || VeloLinqSortedMetadata() != expected)
            throw new InvalidOperationException("Benchmark implementations returned different results.");
    }

    [Benchmark(Baseline = true)]
    public int ManualFor()
    {
        int min = _data[0];

        for (int i = 1; i < _data.Length; i++)
        {
            if (_data[i] < min)
                min = _data[i];
        }

        return min;
    }

    [Benchmark]
    public int SystemLinq()
        => _data.Min();

    [Benchmark]
    public int VeloLinq()
        => _data.AsVelo().Min();

    [Benchmark]
    public int VeloLinqSortedMetadata()
        => _data.AsVelo().AssumeSortedAscending().Min();
}
