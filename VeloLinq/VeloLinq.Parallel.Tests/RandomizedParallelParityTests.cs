using VeloLinq.Extensions;

namespace VeloLinq.Parallel.Tests;

public sealed class RandomizedParallelParityTests
{
    [Theory]
    [InlineData(1729, 0)]
    [InlineData(1730, 1)]
    [InlineData(1731, 63)]
    [InlineData(1732, 600)]
    [InlineData(1733, 2500)]
    public void RandomizedParallelPipelines_OrderedAndUnordered_MatchMicrosoftPlinq(int seed, int length)
    {
        var rng = new Random(seed);
        int[] data = new int[length];
        for (int i = 0; i < data.Length; i++)
            data[i] = rng.Next(-200, 200);

        int[] other = new int[Math.Max(1, length / 2)];
        for (int i = 0; i < other.Length; i++)
            other[i] = rng.Next(-100, 100);

        // Ordered pipeline parity
        int[] expectedOrdered = data.AsParallel()
            .AsOrdered()
            .WithExecutionMode(ParallelExecutionMode.ForceParallelism)
            .Where(static x => x > -150)
            .Select(static (x, i) => x + (i & 7))
            .Skip(2)
            .Take(400)
            .Distinct()
            .OrderByDescending(static x => x)
            .ToArray();

        int[] actualOrdered = data.AsVeloParallel()
            .AsOrdered()
            .WithExecutionMode(ParallelExecutionMode.ForceParallelism)
            .Where(static x => x > -150)
            .Select(static (x, i) => x + (i & 7))
            .Skip(2)
            .Take(400)
            .Distinct()
            .OrderByDescending(static x => x)
            .ToArray();

        Assert.Equal(expectedOrdered, actualOrdered);

        // Unordered aggregation parity
        long expectedSum = data.AsParallel()
            .WithExecutionMode(ParallelExecutionMode.ForceParallelism)
            .Where(static x => (x & 1) == 0)
            .Select(static x => (long)x * 3)
            .Sum();

        long actualSum = data.AsVeloParallel()
            .WithExecutionMode(ParallelExecutionMode.ForceParallelism)
            .Where(static x => (x & 1) == 0)
            .Select(static x => (long)x * 3)
            .Sum();

        Assert.Equal(expectedSum, actualSum);

        // Set + Join parity
        int[] expectedUnion = data.AsParallel()
            .Union(other.AsParallel())
            .OrderBy(static x => x)
            .ToArray();

        int[] actualUnion = data.AsVeloParallel()
            .Union(other.AsVeloParallel())
            .OrderBy(static x => x)
            .ToArray();

        Assert.Equal(expectedUnion, actualUnion);
    }
}
