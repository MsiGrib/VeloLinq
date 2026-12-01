using BenchmarkDotNet.Attributes;
using VeloLinq.Benchmark.Shared;
using VeloLinq.Extensions;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Benchmark.Benchmarks.Pipelines;

[MemoryDiagnoser]
[DisassemblyDiagnoser(maxDepth: 4)]
public class ArrayPipelineBenchmarks
{
    private int[] _data = [];

    [ParamsSource(typeof(BenchmarkProfiles), nameof(BenchmarkProfiles.ExtendedSizes))]
    public int N { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _data = BenchmarkData.Create(N);

        long expected = ManualFor();

        if (SystemLinq() != expected || VeloStructs() != expected || VeloInterfaceSelector() != expected || VeloDelegates() != expected)
            throw new InvalidOperationException("Benchmark implementations returned different results.");
    }

    [Benchmark(Baseline = true)]
    public long ManualFor()
    {
        long sum = 0;

        for (int i = 0; i < _data.Length; i++)
        {
            int value = _data[i];

            if (value % 3 == 0)
                sum = checked(sum + ((long)value * 2));
        }

        return sum;
    }

    [Benchmark]
    public long SystemLinq()
        => _data
            .Where(static value => value % 3 == 0)
            .Select(static value => (long)value * 2)
            .Sum();

    [Benchmark]
    public long VeloStructs()
        => _data
            .AsVelo()
            .Where(new IsDivisibleByThree())
            .Select(VeloSelector.Create<int, long, MultiplyByTwo>(new MultiplyByTwo()))
            .Sum();

    [Benchmark]
    public long VeloInterfaceSelector()
        => _data
            .AsVelo()
            .Where(new IsDivisibleByThree())
            .Select(new MultiplyByTwo())
            .Sum();

    [Benchmark]
    public long VeloDelegates()
        => _data
            .AsVelo()
            .Where(static value => value % 3 == 0)
            .Select(static value => (long)value * 2)
            .Sum();
}
