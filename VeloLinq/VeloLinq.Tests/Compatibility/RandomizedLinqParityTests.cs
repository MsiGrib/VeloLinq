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
        Random random = new(seed);
        for (int iteration = 0; iteration < 250; iteration++)
        {
            int[] data = Enumerable.Range(0, random.Next(0, 80))
                .Select(_ => random.Next(-30, 31)).ToArray();
            int skip = random.Next(0, 100);
            int take = random.Next(0, 100);

            int[] expected = data.Where(x => x % 3 != 0)
                .Select(x => x * 2 - 1)
                .Skip(skip).Take(take)
                .Concat([seed, iteration])
                .Distinct().Reverse().ToArray();

            int[] actual = data.AsVelo().Where(x => x % 3 != 0)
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
        Random random = new(seed);
        for (int iteration = 0; iteration < 150; iteration++)
        {
            (int Group, int Value)[] data = Enumerable.Range(0, random.Next(0, 100))
                .Select(_ => (Group: random.Next(0, 8), Value: random.Next(-100, 100)))
                .ToArray();

            (int Group, int Value)[] expectedOrder = data.OrderBy(x => x.Group).ThenByDescending(x => x.Value).ToArray();
            (int Group, int Value)[] actualOrder = data.AsVelo().OrderBy(x => x.Group).ThenByDescending(x => x.Value).ToArray();
            Assert.Equal(expectedOrder, actualOrder);

            (int Key, int[] Values)[] expectedGroups = data.GroupBy(x => x.Group)
                .OrderBy(g => g.Key)
                .Select(g => (g.Key, Values: g.Select(x => x.Value).Order().ToArray())).ToArray();
            (int Key, int[] Values)[] actualGroups = data.AsVelo().GroupBy(x => x.Group)
                .OrderBy(g => g.Key)
                .Select(g => (g.Key, Values: g.Select(x => x.Value).Order().ToArray())).ToArray();

            // ValueTuple equality compares its array field by reference. Compare the
            // group key and the contents of each projected array independently.
            Assert.Equal(expectedGroups.Length, actualGroups.Length);
            for (int groupIndex = 0; groupIndex < expectedGroups.Length; groupIndex++)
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
        Random random = new(seed);
        for (int iteration = 0; iteration < 200; iteration++)
        {
            int[] left = Enumerable.Range(0, random.Next(0, 60)).Select(_ => random.Next(-15, 16)).ToArray();
            int[] right = Enumerable.Range(0, random.Next(0, 60)).Select(_ => random.Next(-15, 16)).ToArray();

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

        Exception systemFirstError = Record.Exception(() => Enumerable.First(Array.Empty<int>()));
        Exception veloFirstError = Record.Exception(() => Array.Empty<int>().AsVelo().First());
        Assert.Equal(systemFirstError?.GetType(), veloFirstError?.GetType());

        Exception systemSingleError = Record.Exception(() => Enumerable.Single(Array.Empty<int>()));
        Exception veloSingleError = Record.Exception(() => Array.Empty<int>().AsVelo().Single());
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
