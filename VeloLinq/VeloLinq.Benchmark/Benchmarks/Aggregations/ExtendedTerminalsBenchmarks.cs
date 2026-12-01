using BenchmarkDotNet.Attributes;
using VeloLinq.Benchmark.Shared;
using VeloLinq.Extensions;

namespace VeloLinq.Benchmark.Benchmarks.Aggregations;

[MemoryDiagnoser]
public class ExtendedTerminalsBenchmarks
{
    private int[] _data = [];
    private int[] _single = [42];

    [ParamsSource(typeof(BenchmarkProfiles), nameof(BenchmarkProfiles.StandardSizes))]
    public int N { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _data = Enumerable.Range(1, N).ToArray();
        if (SystemAggregate() != ManualAggregate() || VeloAggregate() != ManualAggregate())
            throw new InvalidOperationException("Aggregate benchmark implementations disagree.");
        if (SystemSingle() != VeloSingle())
            throw new InvalidOperationException("Single benchmark implementations disagree.");
        if (SystemLongCount() != N || VeloLongCount() != N)
            throw new InvalidOperationException("LongCount benchmark implementations disagree.");
        if (SystemMinBy() != VeloMinBy())
            throw new InvalidOperationException("MinBy benchmark implementations disagree.");
        if (SystemAverageBy() != VeloAverageBy() || SystemMinBySelector() != VeloMinBySelector())
            throw new InvalidOperationException("Selector terminal benchmark implementations disagree.");
    }

    private long ManualAggregate()
    {
        long sum = 0;
        for (int i = 0; i < _data.Length; i++)
            sum = checked(sum + (long)_data[i] * 2);
        return sum;
    }

    [Benchmark(Baseline = true)]
    public long ManualFor() => ManualAggregate();

    [Benchmark]
    public long SystemAggregate() => _data.Aggregate(0L, static (sum, value) => sum + (long)value * 2);

    [Benchmark]
    public long VeloAggregate() => _data.AsVelo().Aggregate(0L, static (sum, value) => sum + (long)value * 2);

    [Benchmark]
    public long SystemLongCount() => _data.LongCount();

    [Benchmark]
    public long VeloLongCount() => _data.AsVelo().LongCount();

    [Benchmark]
    public int SystemSingle() => _single.Single();

    [Benchmark]
    public int VeloSingle() => _single.AsVelo().Single();

    [Benchmark]
    public int SystemMinBy() => _data.MinBy(static value => value % 97);

    [Benchmark]
    public int VeloMinBy() => _data.AsVelo().MinBy(static value => value % 97);

    [Benchmark]
    public double SystemAverageBy() => _data.Average(static value => value % 101);

    [Benchmark]
    public double VeloAverageBy() => _data.AsVelo().Average(static value => value % 101);

    [Benchmark]
    public int SystemMinBySelector() => _data.Min(static value => value % 101);

    [Benchmark]
    public int VeloMinBySelector() => _data.AsVelo().Min(static value => value % 101);
}
