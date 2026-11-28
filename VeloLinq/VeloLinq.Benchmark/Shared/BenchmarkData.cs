namespace VeloLinq.Benchmark.Shared;

internal static class BenchmarkData
{
    internal static int[] Create(int count)
    {
        Random random = new(1729);
        int[] values = new int[count];

        for (int i = 0; i < values.Length; i++)
            values[i] = random.Next(1, 1_000_001);

        return values;
    }

    internal static int[] CreateRandomSigned(int count)
    {
        Random random = new(1729);
        int[] values = new int[count];

        for (int i = 0; i < values.Length; i++)
            values[i] = random.Next(-1_000_000, 1_000_001);

        return values;
    }

    internal static int[] CreateSmallValues(int count)
        => Enumerable.Range(1, count)
            .Select(static value => value % 10)
            .ToArray();
}
