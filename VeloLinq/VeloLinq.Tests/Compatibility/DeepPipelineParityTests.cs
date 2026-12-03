using VeloLinq.Extensions;

namespace VeloLinq.Tests.Compatibility;

public sealed class DeepPipelineParityTests
{
    private sealed record OrderLine(int OrderId, string? Region, int Quantity, decimal UnitPrice);

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(15)]
    [InlineData(200)]
    public void DeepMultiStagePipeline_MatchesSystemLinqExactly(int count)
    {
        Random random = new(1337 + count);
        string?[] regions = ["EU", "US", "APAC", null, "eu"];

        OrderLine[] orders = Enumerable.Range(1, count)
            .Select(i => new OrderLine(
                i,
                regions[random.Next(regions.Length)],
                random.Next(0, 20),
                random.Next(1, 500) / 10m))
            .ToArray();

        (int OrderId, string Region, decimal Total)[] expected = orders
            .Where(static (o, idx) => o.Quantity > 0 && idx % 5 != 4)
            .Select(static o => (o.OrderId, Region: o.Region?.ToUpperInvariant() ?? "NONE", Total: o.Quantity * o.UnitPrice))
            .OrderBy(static x => x.Region, StringComparer.Ordinal)
            .ThenByDescending(static x => x.Total)
            .ThenBy(static x => x.OrderId)
            .Skip(count > 4 ? 2 : 0)
            .Take(count > 10 ? count / 2 : count)
            .DistinctBy(static x => (x.Region, Bucket: (int)x.Total / 10))
            .Reverse()
            .ToArray();

        (int OrderId, string Region, decimal Total)[] actual = orders
            .AsVelo()
            .Where(static (o, idx) => o.Quantity > 0 && idx % 5 != 4)
            .Select(static o => (o.OrderId, Region: o.Region?.ToUpperInvariant() ?? "NONE", Total: o.Quantity * o.UnitPrice))
            .OrderBy(static x => x.Region, StringComparer.Ordinal)
            .ThenByDescending(static x => x.Total)
            .ThenBy(static x => x.OrderId)
            .Skip(count > 4 ? 2 : 0)
            .Take(count > 10 ? count / 2 : count)
            .DistinctBy(static x => (x.Region, Bucket: (int)x.Total / 10))
            .Reverse()
            .ToArray();

        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(7)]
    [InlineData(42)]
    [InlineData(2026)]
    public void RandomizedJoinsGroupingAndAggregations_MatchSystemLinq(int seed)
    {
        Random random = new(seed);
        string[] keys = ["alpha", "BETA", "beta", "Gamma", "delta"];

        (string Key, int Value)[] left = Enumerable.Range(0, 60)
            .Select(_ => (keys[random.Next(keys.Length)], random.Next(-50, 50)))
            .ToArray();
        (string Key, int Weight)[] right = Enumerable.Range(0, 45)
            .Select(_ => (keys[random.Next(keys.Length)], random.Next(1, 10)))
            .ToArray();

        int[] expectedJoin = left
            .Join(right, static l => l.Key, static r => r.Key, static (l, r) => l.Value * r.Weight, StringComparer.OrdinalIgnoreCase)
            .Order()
            .ToArray();
        int[] actualJoin = left
            .AsVelo()
            .Join(right.AsVelo(), static l => l.Key, static r => r.Key, static (l, r) => l.Value * r.Weight, StringComparer.OrdinalIgnoreCase)
            .Order()
            .ToArray();
        Assert.Equal(expectedJoin, actualJoin);

        (string Key, int Sum)[] expectedLeftJoin = left
            .LeftJoin(right, static l => l.Key, static r => r.Key, static (l, r) => (l.Key, Sum: l.Value + r.Weight), StringComparer.OrdinalIgnoreCase)
            .ToArray();
        (string Key, int Sum)[] actualLeftJoin = left
            .AsVelo()
            .LeftJoin(right, static l => l.Key, static r => r.Key, static (l, r) => (l.Key, Sum: l.Value + r.Weight), StringComparer.OrdinalIgnoreCase)
            .ToArray();
        Assert.Equal(expectedLeftJoin, actualLeftJoin);

        (string Key, int TotalWeight)[] expectedGroupJoin = left
            .GroupJoin(right, static l => l.Key, static r => r.Key, static (l, rs) => (l.Key, TotalWeight: rs.Sum(static r => r.Weight)), StringComparer.OrdinalIgnoreCase)
            .ToArray();
        (string Key, int TotalWeight)[] actualGroupJoin = left
            .AsVelo()
            .GroupJoin(right.AsVelo(), static l => l.Key, static r => r.Key, static (l, rs) => (l.Key, TotalWeight: rs.Sum(static r => r.Weight)), StringComparer.OrdinalIgnoreCase)
            .ToArray();
        Assert.Equal(expectedGroupJoin, actualGroupJoin);

        KeyValuePair<string, int>[] expectedAggregateBy = left
            .AggregateBy(static x => x.Key, static _ => 100, static (acc, x) => acc + x.Value, StringComparer.OrdinalIgnoreCase)
            .ToArray();
        KeyValuePair<string, int>[] actualAggregateBy = left
            .AsVelo()
            .AggregateBy(static x => x.Key, static _ => 100, static (acc, x) => acc + x.Value, StringComparer.OrdinalIgnoreCase)
            .ToArray();
        Assert.Equal(expectedAggregateBy, actualAggregateBy);

        KeyValuePair<string, int>[] expectedCountBy = left
            .CountBy(static x => x.Key, StringComparer.OrdinalIgnoreCase)
            .ToArray();
        KeyValuePair<string, int>[] actualCountBy = left
            .AsVelo()
            .CountBy(static x => x.Key, StringComparer.OrdinalIgnoreCase)
            .ToArray();
        Assert.Equal(expectedCountBy, actualCountBy);
    }
}
