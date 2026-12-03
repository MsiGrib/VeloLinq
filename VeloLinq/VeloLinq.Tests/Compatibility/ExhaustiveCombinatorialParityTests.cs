using VeloLinq.Extensions;

namespace VeloLinq.Tests.Compatibility;

public sealed class ExhaustiveCombinatorialParityTests
{
    private sealed class ConstantHashComparer : IEqualityComparer<string?>
    {
        public static readonly ConstantHashComparer Instance = new();

        public bool Equals(string? x, string? y)
            => StringComparer.OrdinalIgnoreCase.Equals(x, y);

        public int GetHashCode(string? obj)
            => 0;
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(7)]
    [InlineData(16)]
    [InlineData(17)]
    [InlineData(64)]
    [InlineData(100)]
    public void AllSourceAdapters_MatchSystemLinqAcrossBoundarySizes(int size)
    {
        Random rng = new(9000 + size);
        int[] array = Enumerable.Range(0, size).Select(_ => rng.Next(-20, 21)).ToArray();
        List<int> list = [.. array];
        IEnumerable<int> uncounted = Yield(array);

        int[] expected = array
            .Where(static x => x % 2 == 0)
            .Select(static x => x * 3)
            .Skip(size > 3 ? 1 : 0)
            .Take(size > 10 ? size / 2 : size)
            .Distinct()
            .OrderDescending()
            .ToArray();

        Assert.Equal(expected, array.AsVelo().Where(static x => x % 2 == 0).Select(static x => x * 3).Skip(size > 3 ? 1 : 0).Take(size > 10 ? size / 2 : size).Distinct().OrderDescending().ToArray());
        Assert.Equal(expected, list.AsVelo().Where(static x => x % 2 == 0).Select(static x => x * 3).Skip(size > 3 ? 1 : 0).Take(size > 10 ? size / 2 : size).Distinct().OrderDescending().ToArray());
        Assert.Equal(expected, uncounted.AsVelo().Where(static x => x % 2 == 0).Select(static x => x * 3).Skip(size > 3 ? 1 : 0).Take(size > 10 ? size / 2 : size).Distinct().OrderDescending().ToArray());

        int[] spanExpected = array
            .Where(static x => x % 2 == 0)
            .Select(static x => x * 3)
            .Skip(size > 3 ? 1 : 0)
            .Take(size > 10 ? size / 2 : size)
            .ToArray();

        int[] spanActual = array
            .AsSpan()
            .AsVelo()
            .Where(static x => x % 2 == 0)
            .Select(static x => x * 3)
            .Skip(size > 3 ? 1 : 0)
            .Take(size > 10 ? size / 2 : size)
            .ToArray();

        Assert.Equal(spanExpected, spanActual);
        Assert.Equal(array.Sum(), array.AsVelo().Sum());
        Assert.Equal(array.Sum(), list.AsVelo().Sum());
        Assert.Equal(array.Sum(), uncounted.AsVelo().Sum());
        Assert.Equal(array.Sum(), array.AsSpan().AsVelo().Sum());
    }

    [Fact]
    public void HashCollisions_DoNotCorruptSetGroupingOrJoinOperators()
    {
        string?[] left = ["a", "A", null, "b", "c", "B", null, "d"];
        string?[] right = ["B", null, "e", "A", "f"];
        ConstantHashComparer cmp = ConstantHashComparer.Instance;

        Assert.Equal(left.Distinct(cmp), left.AsVelo().Distinct(cmp).ToArray());
        Assert.Equal(left.Union(right, cmp), left.AsVelo().Union(right, cmp).ToArray());
        Assert.Equal(left.Intersect(right, cmp), left.AsVelo().Intersect(right, cmp).ToArray());
        Assert.Equal(left.Except(right, cmp), left.AsVelo().Except(right, cmp).ToArray());

        Assert.Equal(
            left.DistinctBy(static s => s, cmp),
            left.AsVelo().DistinctBy(static s => s, cmp).ToArray());
        Assert.Equal(
            left.UnionBy(right, static s => s, cmp),
            left.AsVelo().UnionBy(right, static s => s, cmp).ToArray());
        Assert.Equal(
            left.IntersectBy(right, static s => s, cmp),
            left.AsVelo().IntersectBy(right, static s => s, cmp).ToArray());
        Assert.Equal(
            left.ExceptBy(right, static s => s, cmp),
            left.AsVelo().ExceptBy(right, static s => s, cmp).ToArray());

        Assert.Equal(
            left.GroupBy(static s => s, static (k, g) => $"{k ?? "<null>"}:{g.Count()}", cmp),
            left.AsVelo().GroupBy(static s => s, static (k, g) => $"{k ?? "<null>"}:{g.Count()}", cmp).ToArray());

        Assert.Equal(
            left.Join(right, static l => l, static r => r, static (l, r) => $"{l}:{r}", cmp),
            left.AsVelo().Join(right, static l => l, static r => r, static (l, r) => $"{l}:{r}", cmp).ToArray());

        Assert.Equal(
            left.LeftJoin(right, static l => l, static r => r, static (l, r) => $"{l ?? "<null>"}:{r ?? "<null>"}", cmp),
            left.AsVelo().LeftJoin(right, static l => l, static r => r, static (l, r) => $"{l ?? "<null>"}:{r ?? "<null>"}", cmp).ToArray());

        Assert.Equal(
            left.RightJoin(right, static l => l, static r => r, static (l, r) => $"{l ?? "<null>"}:{r ?? "<null>"}", cmp),
            left.AsVelo().RightJoin(right, static l => l, static r => r, static (l, r) => $"{l ?? "<null>"}:{r ?? "<null>"}", cmp).ToArray());

        Assert.Equal(
            left.FullJoin(right, static l => l, static r => r, static (l, r) => $"{l ?? "<null>"}:{r ?? "<null>"}", cmp),
            left.AsVelo().FullJoin(right, static l => l, static r => r, static (l, r) => $"{l ?? "<null>"}:{r ?? "<null>"}", cmp).ToArray());

        ILookup<string?, string?> expectedLookup = left.ToLookup(static s => s, cmp);
        ILookup<string?, string?> actualLookup = left.AsVelo().ToLookup(static s => s, cmp);
        Assert.Equal(expectedLookup.Count, actualLookup.Count);
        Assert.Equal(expectedLookup["a"], actualLookup["a"]);
        Assert.Equal(expectedLookup[null], actualLookup[null]);

        string[] nonNull = ["a", "b", "c"];
        Assert.Equal(
            nonNull.CountBy(static s => s, cmp),
            nonNull.AsVelo().CountBy(static s => s, cmp).ToArray());
        Assert.Equal(
            nonNull.AggregateBy(static s => s, 0, static (acc, _) => acc + 1, cmp),
            nonNull.AsVelo().AggregateBy(static s => s, 0, static (acc, _) => acc + 1, cmp).ToArray());
    }

    [Fact]
    public void AllNumericTypes_AggregatesMatchSystemLinq()
    {
        int[] ints = [-5, 0, 12, 7];
        long[] longs = [-50L, 0L, 120L, 70L];
        float[] floats = [-1.5f, 0f, 3.25f, 2.5f];
        double[] doubles = [-1.5, 0.0, 3.25, 2.5];
        decimal[] decimals = [-1.5m, 0m, 3.25m, 2.5m];

        Assert.Equal(ints.Sum(), ints.AsVelo().Sum());
        Assert.Equal(ints.Average(), ints.AsVelo().Average());
        Assert.Equal(ints.Min(), ints.AsVelo().Min());
        Assert.Equal(ints.Max(), ints.AsVelo().Max());

        Assert.Equal(longs.Sum(), longs.AsVelo().Sum());
        Assert.Equal(longs.Average(), longs.AsVelo().Average());
        Assert.Equal(longs.Min(), longs.AsVelo().Min());
        Assert.Equal(longs.Max(), longs.AsVelo().Max());

        Assert.Equal(floats.Sum(), floats.AsVelo().Sum());
        Assert.Equal(floats.Average(), floats.AsVelo().Average());
        Assert.Equal(floats.Min(), floats.AsVelo().Min());
        Assert.Equal(floats.Max(), floats.AsVelo().Max());

        Assert.Equal(doubles.Sum(), doubles.AsVelo().Sum());
        Assert.Equal(doubles.Average(), doubles.AsVelo().Average());
        Assert.Equal(doubles.Min(), doubles.AsVelo().Min());
        Assert.Equal(doubles.Max(), doubles.AsVelo().Max());

        Assert.Equal(decimals.Sum(), decimals.AsVelo().Sum());
        Assert.Equal(decimals.Average(), decimals.AsVelo().Average());
        Assert.Equal(decimals.Min(), decimals.AsVelo().Min());
        Assert.Equal(decimals.Max(), decimals.AsVelo().Max());
    }

    private static IEnumerable<int> Yield(int[] source)
    {
        foreach (int item in source)
        {
            yield return item;
        }
    }
}
