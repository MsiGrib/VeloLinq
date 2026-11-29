using BenchmarkDotNet.Attributes;
using VeloLinq.Extensions;

namespace VeloLinq.Benchmark.Benchmarks.Pipelines;

[MemoryDiagnoser]
public class ZipChunkBenchmarks
{
    private int[] _first = Array.Empty<int>();
    private int[] _second = Array.Empty<int>();

    [Params(100, 1_000, 10_000, 100_000)]
    public int N { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _first = Enumerable.Range(0, N).ToArray();
        _second = Enumerable.Range(N, N).ToArray();
        if (SystemZip() != VeloZip() || SystemChunk() != VeloChunk())
            throw new InvalidOperationException("Zip/Chunk benchmark implementations returned different results.");
    }

    [Benchmark(Baseline = true)]
    public long SystemZip() => _first.Zip(_second, static (a, b) => (long)a + b).Sum();

    [Benchmark]
    public long VeloZip() => _first.AsVelo().Zip(_second.AsVelo(), static (a, b) => (long)a + b).Sum();

    [Benchmark]
    public int SystemChunk() => _first.Chunk(128).Sum(static chunk => chunk.Length);

    [Benchmark]
    public int VeloChunk() => _first.AsVelo().Chunk(128).Sum(static chunk => chunk.Length);
}
