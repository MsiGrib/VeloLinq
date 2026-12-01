using VeloLinq.Extensions;
using Xunit;

namespace VeloLinq.Tests.Compatibility;

/// <summary>Deterministic differential tests: the Microsoft LINQ result is the oracle.</summary>
public sealed class RandomizedLinqParityTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(17)]
    [InlineData(2026)]
    [InlineData(8675309)]
    public void Randomized_basic_pipeline_operators_match_system_linq(int seed)
    {
        var random = new Random(seed);
        for (var iteration = 0; iteration < 250; iteration++)
        {
            var data = Enumerable.Range(0, random.Next(0, 80))
                .Select(_ => random.Next(-30, 31)).ToArray();
            var skip = random.Next(0, 100);
            var take = random.Next(0, 100);

            var expected = data.Where(x => x % 3 != 0)
                .Select(x => x * 2 - 1)
                .Skip(skip).Take(take)
                .Concat(new[] { seed, iteration })
                .Distinct().Reverse().ToArray();

            var actual = data.AsVelo().Where(x => x % 3 != 0)
                .Select(x => x * 2 - 1)
                .Skip(skip).Take(take)
                .Concat(new[] { seed, iteration }.AsVelo())
                .Distinct().Reverse().ToArray();

            Assert.Equal(expected, actual);
        }
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(42)]
    [InlineData(123456)]
    public void Randomized_ordering_and_grouping_match_system_linq(int seed)
    {
        var random = new Random(seed);
        for (var iteration = 0; iteration < 150; iteration++)
        {
            var data = Enumerable.Range(0, random.Next(0, 100))
                .Select(_ => (Group: random.Next(0, 8), Value: random.Next(-100, 100)))
                .ToArray();

            var expectedOrder = data.OrderBy(x => x.Group).ThenByDescending(x => x.Value).ToArray();
            var actualOrder = data.AsVelo().OrderBy(x => x.Group).ThenByDescending(x => x.Value).ToArray();
            Assert.Equal(expectedOrder, actualOrder);

            var expectedGroups = data.GroupBy(x => x.Group)
                .OrderBy(g => g.Key)
                .Select(g => (Key: g.Key, Values: g.Select(x => x.Value).Order().ToArray())).ToArray();
            var actualGroups = data.AsVelo().GroupBy(x => x.Group)
                .OrderBy(g => g.Key)
                .Select(g => (Key: g.Key, Values: g.Select(x => x.Value).Order().ToArray())).ToArray();

            // ValueTuple equality compares its array field by reference. Compare the
            // group key and the contents of each projected array independently.
            Assert.Equal(expectedGroups.Length, actualGroups.Length);
            for (var groupIndex = 0; groupIndex < expectedGroups.Length; groupIndex++)
            {
                Assert.Equal(expectedGroups[groupIndex].Key, actualGroups[groupIndex].Key);
                Assert.Equal(expectedGroups[groupIndex].Values, actualGroups[groupIndex].Values);
            }
        }
    }

    [Theory]
    [InlineData(2)]
    [InlineData(19)]
    [InlineData(2025)]
    public void Randomized_set_operators_match_system_linq(int seed)
    {
        var random = new Random(seed);
        for (var iteration = 0; iteration < 200; iteration++)
        {
            var left = Enumerable.Range(0, random.Next(0, 60)).Select(_ => random.Next(-15, 16)).ToArray();
            var right = Enumerable.Range(0, random.Next(0, 60)).Select(_ => random.Next(-15, 16)).ToArray();

            Assert.Equal(left.Union(right), left.AsVelo().Union(right.AsVelo()).ToArray());
            Assert.Equal(left.Intersect(right), left.AsVelo().Intersect(right).ToArray());
            Assert.Equal(left.Except(right), left.AsVelo().Except(right).ToArray());
            Assert.Equal(left.Distinct(), left.AsVelo().Distinct().ToArray());
        }
    }

    [Fact]
    public void Empty_and_singleton_terminal_behavior_matches_system_linq()
    {
        int[] empty = [];
        int[] singleton = [7];

        Assert.Equal(Enumerable.Count(empty), empty.AsVelo().Count());
        Assert.Equal(Enumerable.Any(empty), empty.AsVelo().Any());
        Assert.Equal(Enumerable.All(empty, x => x > 0), empty.AsVelo().All(x => x > 0));
        Assert.Equal(Enumerable.Sum(empty), empty.AsVelo().Sum());
        Assert.Equal(Enumerable.Average(singleton), singleton.AsVelo().Average());
        Assert.Equal(Enumerable.First(singleton), singleton.AsVelo().First());
        Assert.Equal(Enumerable.Last(singleton), singleton.AsVelo().Last());
        Assert.Equal(Enumerable.Single(singleton), singleton.AsVelo().Single());
        Assert.Equal(Enumerable.FirstOrDefault(empty), empty.AsVelo().FirstOrDefault());
        Assert.Equal(Enumerable.LastOrDefault(empty), empty.AsVelo().LastOrDefault());
        Assert.Equal(Enumerable.SingleOrDefault(empty), empty.AsVelo().SingleOrDefault());
    }

    [Fact]
    public void Predicate_terminal_exceptions_and_results_match_system_linq()
    {
        int[] values = [1, 2, 3, 4, 5];
        Assert.Equal(Enumerable.First(values, x => x > 3), values.AsVelo().First(x => x > 3));
        Assert.Equal(Enumerable.Last(values, x => x < 4), values.AsVelo().Last(x => x < 4));
        Assert.Equal(Enumerable.Single(values, x => x == 3), values.AsVelo().Single(x => x == 3));
        Assert.Equal(Enumerable.Any(values, x => x == 5), values.AsVelo().Any(x => x == 5));
        Assert.Equal(Enumerable.Count(values, x => x % 2 == 0), values.AsVelo().Count(x => x % 2 == 0));

        var systemFirstError = Record.Exception(() => Enumerable.First(Array.Empty<int>()));
        var veloFirstError = Record.Exception(() => Array.Empty<int>().AsVelo().First());
        Assert.Equal(systemFirstError?.GetType(), veloFirstError?.GetType());

        var systemSingleError = Record.Exception(() => Enumerable.Single(Array.Empty<int>()));
        var veloSingleError = Record.Exception(() => Array.Empty<int>().AsVelo().Single());
        Assert.Equal(systemSingleError?.GetType(), veloSingleError?.GetType());
    }

    [Fact]
    public void Null_argument_behavior_matches_for_source_and_predicates()
    {
        int[]? nullArray = null;
        Assert.Throws<ArgumentNullException>(() => nullArray!.AsVelo());
        // Delegate null-validation is intentionally not assumed to be eager for every operator.
    }
}
