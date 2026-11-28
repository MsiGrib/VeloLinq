using BenchmarkDotNet.Attributes;
using VeloLinq.Extensions;

namespace VeloLinq.Benchmark.Benchmarks.Aggregations;

[MemoryDiagnoser]
public class MaxBenchmarks
{
    private int[] _data = Array.Empty<int>();

    [Params(10, 100, 1_000, 10_000, 100_000, 1_000_000)]
    public int N { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _data = Enumerable.Range(1, N).ToArray();

        int expected = ManualFor();

        if (SystemLinq() != expected || VeloEnumerator() != expected)
            throw new InvalidOperationException("Benchmark implementations returned different results.");
    }

    [Benchmark(Baseline = true)]
    public int ManualFor()
    {
        int max = _data[0];

        for (int i = 1; i < _data.Length; i++)
        {
            if (_data[i] > max)
                max = _data[i];
        }

        return max;
    }

    [Benchmark]
    public int SystemLinq()
        => _data.Max();

    [Benchmark]
    public int VeloEnumerator()
    {
        var enumerator = _data.AsVelo().GetEnumerator();

        if (!enumerator.MoveNext())
            throw new InvalidOperationException("Source must not be empty.");

        int max = enumerator.Current;

        while (enumerator.MoveNext())
        {
            if (enumerator.Current > max)
                max = enumerator.Current;
        }

        return max;
    }
}
