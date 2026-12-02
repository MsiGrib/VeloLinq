using BenchmarkDotNet.Attributes;
using VeloLinq.Benchmark.Shared;
using VeloLinq.Extensions;
using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Benchmark.Benchmarks.Parallel;

[MemoryDiagnoser]
public class ParallelHeavyComputeBenchmarks
{
    private int[] _data = [];

    [ParamsSource(typeof(BenchmarkProfiles), nameof(BenchmarkProfiles.StandardSizes))]
    public int N { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _data = BenchmarkData.Create(N);

        double expected = SequentialVeloLinq();
        double sPlinq = SystemPlinq();
        double vPlinq = VeloPlinqStruct();

        if (Math.Abs(sPlinq - expected) > 1e-6 || Math.Abs(vPlinq - expected) > 1e-6)
            throw new InvalidOperationException("Heavy compute benchmark mismatch.");
    }

    [Benchmark(Baseline = true)]
    public double SystemPlinq()
        => _data.AsParallel()
            .Select(static x => Compute(x))
            .Sum();

    [Benchmark]
    public double SequentialVeloLinq()
        => _data.AsVelo()
            .Select(VeloSelector.Create<int, double, HeavyComputeSelector>(new HeavyComputeSelector()))
            .Sum();

    [Benchmark]
    public double VeloPlinqStruct()
        => _data.AsVeloParallel()
            .Select(VeloSelector.Create<int, double, HeavyComputeSelector>(new HeavyComputeSelector()))
            .Sum();

    private static double Compute(int value)
    {
        double x = value * 0.001;
        return Math.Sqrt(x * x + 1.0) + Math.Sin(x);
    }

    private readonly struct HeavyComputeSelector : ISelector<int, double>
    {
        public double Invoke(int value) => Compute(value);
    }
}
