using BenchmarkDotNet.Attributes;
using VeloLinq.Benchmark.Shared;
using VeloLinq.Extensions;

namespace VeloLinq.Benchmark.Benchmarks.Parallel;

[MemoryDiagnoser]
public class ParallelJoinZipBenchmarks
{
    private int[] _outer = [];
    private int[] _inner = [];

    [ParamsSource(typeof(BenchmarkProfiles), nameof(BenchmarkProfiles.StandardSizes))]
    public int N { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _outer = BenchmarkData.Create(N);
        _inner = BenchmarkData.CreateRandomSigned(N);

        long expectedZip = SystemPlinqZip();
        if (VeloPlinqZip() != expectedZip)
            throw new InvalidOperationException("Zip benchmark implementations returned different results.");

        long expectedJoin = SystemPlinqJoin();
        if (VeloPlinqJoin() != expectedJoin)
            throw new InvalidOperationException("Join benchmark implementations returned different results.");
    }

    [Benchmark(Baseline = true)]
    public long SystemPlinqZip()
        => _outer.AsParallel()
            .AsOrdered()
            .Zip(_inner.AsParallel().AsOrdered(), static (a, b) => (long)a + b)
            .Sum();

    [Benchmark]
    public long VeloPlinqZip()
        => _outer.AsVeloParallel()
            .AsOrdered()
            .Zip(_inner.AsVeloParallel().AsOrdered(), static (a, b) => (long)a + b)
            .Sum();

    [Benchmark]
    public long SystemPlinqJoin()
        => _outer.AsParallel()
            .Join(
                _inner.AsParallel(),
                static x => x & 1023,
                static y => y & 1023,
                static (x, y) => (long)x + y)
            .Sum();

    [Benchmark]
    public long VeloPlinqJoin()
        => _outer.AsVeloParallel()
            .Join(
                _inner.AsVeloParallel(),
                static x => x & 1023,
                static y => y & 1023,
                static (x, y) => (long)x + y)
            .Sum();
}
