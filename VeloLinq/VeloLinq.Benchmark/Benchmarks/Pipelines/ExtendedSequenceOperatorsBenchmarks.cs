using BenchmarkDotNet.Attributes;
using VeloLinq.Benchmark.Shared;
using VeloLinq.Extensions;

namespace VeloLinq.Benchmark.Benchmarks.Pipelines;

[MemoryDiagnoser]
public class ExtendedSequenceOperatorsBenchmarks
{
    private int[] _data = [];
    private int[] _other = [];

    [ParamsSource(typeof(BenchmarkProfiles), nameof(BenchmarkProfiles.StandardSizes))]
    public int N { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _data = Enumerable.Range(0, N).Select(static value => value % 10_000).ToArray();
        _other = Enumerable.Range(N, N / 2).ToArray();
        long expected = ManualFor();
        if (SystemLinq() != expected || VeloLinq() != expected)
            throw new InvalidOperationException("Benchmark implementations returned different results.");
    }

    [Benchmark(Baseline = true)]
    public long ManualFor()
    {
        var seen = new HashSet<int>();
        long sum = 0;
        for (int i = 0; i < _data.Length; i++)
        {
            int value = _data[i];
            if (value < 100)
                continue;
            if (value >= 10_000)
                break;
            if (seen.Add(value))
                sum = checked(sum + value);
        }
        sum = checked(sum - 100);
        sum = checked(sum + _data.Length);
        for (int i = 0; i < _other.Length; i++)
            sum = checked(sum + _other[i]);
        return sum;
    }

    [Benchmark]
    public long SystemLinq()
        => _data.SkipWhile(static value => value < 100)
            .TakeWhile(static value => value < 10_000)
            .Distinct()
            .Prepend(-100)
            .Append(N)
            .Concat(_other)
            .Sum(static value => (long)value);

    [Benchmark]
    public long VeloLinq()
        => _data.AsVelo()
            .SkipWhile(static value => value < 100)
            .TakeWhile(static value => value < 10_000)
            .Distinct()
            .Prepend(-100)
            .Append(N)
            .Concat(_other.AsVelo())
            .Sum(static value => (long)value);

    [Benchmark]
    public int SystemReverseSum() => _data.Reverse().Sum();

    [Benchmark]
    public int VeloReverseSum() => _data.AsVelo().Reverse().Sum();
}
