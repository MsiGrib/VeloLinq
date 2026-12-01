using BenchmarkDotNet.Attributes;
using VeloLinq.Benchmark.Shared;
using VeloLinq.Extensions;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Benchmark.Benchmarks.Materialization;

[MemoryDiagnoser]
public class ArrayMaterializationBenchmarks
{
    private int[] _data = [];

    [ParamsSource(typeof(BenchmarkProfiles), nameof(BenchmarkProfiles.ExtendedSizes))]
    public int N { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _data = BenchmarkData.Create(N);

        long[] expected = ManualTwoPass();

        if (!expected.SequenceEqual(SystemLinqToArray()) || !expected.SequenceEqual(VeloToArray()))
            throw new InvalidOperationException("Benchmark implementations returned different results.");
    }

    [Benchmark(Baseline = true)]
    public long[] ManualTwoPass()
    {
        int count = 0;

        for (int i = 0; i < _data.Length; i++)
        {
            if (_data[i] % 3 == 0)
                count++;
        }

        long[] result = new long[count];
        int destination = 0;

        for (int i = 0; i < _data.Length; i++)
        {
            int value = _data[i];

            if (value % 3 == 0)
                result[destination++] = (long)value * 2;
        }

        return result;
    }

    [Benchmark]
    public long[] SystemLinqToArray()
        => _data
            .Where(static value => value % 3 == 0)
            .Select(static value => (long)value * 2)
            .ToArray();

    [Benchmark]
    public long[] VeloToArray()
        => _data
            .AsVelo()
            .Where(new IsDivisibleByThree())
            .Select(VeloSelector.Create<int, long, MultiplyByTwo>(new MultiplyByTwo()))
            .ToArray();
}
