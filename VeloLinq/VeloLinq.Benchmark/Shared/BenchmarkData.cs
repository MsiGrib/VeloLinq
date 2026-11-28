namespace VeloLinq.Benchmark.Shared;

internal static class BenchmarkData
{
    internal static int[] Create(int count)
        => Enumerable.Range(1, count).ToArray();

    internal static int[] CreateSmallValues(int count)
        => Enumerable.Range(1, count)
            .Select(static value => value % 10)
            .ToArray();
}
