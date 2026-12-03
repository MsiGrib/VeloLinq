using System.Collections.Concurrent;
using VeloLinq.Extensions;

namespace VeloLinq.Parallel.Tests.Integrity;

public sealed class ParallelStressAndHashCollisionTests
{
    private sealed class ConstantHashComparer : IEqualityComparer<string?>
    {
        public static readonly ConstantHashComparer Instance = new();

        public bool Equals(string? x, string? y)
            => StringComparer.OrdinalIgnoreCase.Equals(x, y);

        public int GetHashCode(string? obj)
            => 0;
    }

    [Fact]
    public void ParallelHashCollisions_PreserveCorrectResultsAcrossSetGroupAndJoin()
    {
        string?[] left = ["a", "A", null, "b", "c", "B", null, "d"];
        string?[] right = ["B", null, "e", "A", "f"];
        ConstantHashComparer cmp = ConstantHashComparer.Instance;

        Assert.Equal(
            left.Distinct(cmp).OrderBy(static x => x, StringComparer.OrdinalIgnoreCase),
            left.AsVeloParallel().Distinct(cmp).ToArray().OrderBy(static x => x, StringComparer.OrdinalIgnoreCase));

        Assert.Equal(
            left.Union(right, cmp).OrderBy(static x => x, StringComparer.OrdinalIgnoreCase),
            left.AsVeloParallel().Union(right.AsVeloParallel(), cmp).ToArray().OrderBy(static x => x, StringComparer.OrdinalIgnoreCase));

        Assert.Equal(
            left.Intersect(right, cmp).OrderBy(static x => x, StringComparer.OrdinalIgnoreCase),
            left.AsVeloParallel().Intersect(right.AsVeloParallel(), cmp).ToArray().OrderBy(static x => x, StringComparer.OrdinalIgnoreCase));

        Assert.Equal(
            left.Except(right, cmp).OrderBy(static x => x, StringComparer.OrdinalIgnoreCase),
            left.AsVeloParallel().Except(right.AsVeloParallel(), cmp).ToArray().OrderBy(static x => x, StringComparer.OrdinalIgnoreCase));

        string[] nonNullLeft = ["a", "A", "b", "B", "c"];
        string[] nonNullRight = ["b", "A"];

        Assert.Equal(
            nonNullLeft.AsParallel().AsOrdered().GroupBy(static s => s, static (k, g) => $"{k}:{g.Count()}", cmp).ToArray(),
            nonNullLeft.AsVeloParallel().AsOrdered().GroupBy(static s => s, static (k, g) => $"{k}:{g.Count()}", cmp).ToArray());

        Assert.Equal(
            nonNullLeft.AsParallel().AsOrdered().Join(nonNullRight.AsParallel(), static l => l, static r => r, static (l, r) => $"{l}:{r}", cmp).ToArray(),
            nonNullLeft.AsVeloParallel().AsOrdered().Join(nonNullRight.AsVeloParallel(), static l => l, static r => r, static (l, r) => $"{l}:{r}", cmp).ToArray());
    }

    [Fact]
    public void AllParallelSourceAdapters_ProduceIdenticalPipelines()
    {
        int[] array = Enumerable.Range(1, 1_000).ToArray();
        List<int> list = [.. array];
        Partitioner<int> partitioner = Partitioner.Create(array, loadBalance: true);

        int[] expected = array
            .Where(static x => x % 4 != 0)
            .Select(static x => x * 5)
            .OrderByDescending(static x => x % 11)
            .ThenBy(static x => x)
            .Take(250)
            .ToArray();

        int[] fromArray = array.AsVeloParallel().AsOrdered().Where(static x => x % 4 != 0).Select(static x => x * 5).OrderByDescending(static x => x % 11).ThenBy(static x => x).Take(250).ToArray();
        int[] fromList = list.AsVeloParallel().AsOrdered().Where(static x => x % 4 != 0).Select(static x => x * 5).OrderByDescending(static x => x % 11).ThenBy(static x => x).Take(250).ToArray();
        int[] fromPartitioner = partitioner.AsVeloParallel().AsOrdered().Where(static x => x % 4 != 0).Select(static x => x * 5).OrderByDescending(static x => x % 11).ThenBy(static x => x).Take(250).ToArray();
        int[] fromVeloSeq = array.AsVelo().AsParallel().AsOrdered().Where(static x => x % 4 != 0).Select(static x => x * 5).OrderByDescending(static x => x % 11).ThenBy(static x => x).Take(250).ToArray();

        Assert.Equal(expected, fromArray);
        Assert.Equal(expected, fromList);
        Assert.Equal(expected, fromPartitioner);
        Assert.Equal(expected, fromVeloSeq);
    }

    [Fact]
    public void AsymmetricZipConcatAndNumericOverflows_MatchPlinq()
    {
        int[] shortArr = [1, 2];
        int[] longArr = Enumerable.Range(10, 500).ToArray();

        Assert.Equal(
            shortArr.AsParallel().AsOrdered().Zip(longArr.AsParallel().AsOrdered(), static (a, b) => a + b).ToArray(),
            shortArr.AsVeloParallel().AsOrdered().Zip(longArr.AsVeloParallel().AsOrdered(), static (a, b) => a + b).ToArray());

        Assert.Equal(
            Array.Empty<int>().AsParallel().AsOrdered().Zip(longArr.AsParallel().AsOrdered(), static (a, b) => a + b).ToArray(),
            Array.Empty<int>().AsVeloParallel().AsOrdered().Zip(longArr.AsVeloParallel().AsOrdered(), static (a, b) => a + b).ToArray());

        Assert.Equal(
            shortArr.AsParallel().AsOrdered().Concat(longArr.AsParallel().AsOrdered()).ToArray(),
            shortArr.AsVeloParallel().AsOrdered().Concat(longArr.AsVeloParallel().AsOrdered()).ToArray());

        int[] intOverflow = [int.MaxValue, 1];
        Assert.ThrowsAny<Exception>(() => intOverflow.AsVeloParallel().Sum());

        long[] longOverflow = [long.MaxValue, 1L];
        Assert.ThrowsAny<Exception>(() => longOverflow.AsVeloParallel().Sum());
        Assert.ThrowsAny<Exception>(() => longOverflow.AsVeloParallel().Average());
    }
}
