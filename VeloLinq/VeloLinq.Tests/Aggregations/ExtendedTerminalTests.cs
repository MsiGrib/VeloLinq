using VeloLinq.Extensions;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Sources;

namespace VeloLinq.Tests.Aggregations;

public class ExtendedTerminalTests
{
    [Fact]
    public void SingleAndSingleOrDefault_MatchSystemLinq()
    {
        int[] values = [1, 2, 3];
        Assert.Equal(values.Single(static value => value == 2), values.AsVelo().Single(static value => value == 2));
        Assert.Equal(42, Array.Empty<int>().AsVelo().SingleOrDefault(42));
        Assert.Equal(42, values.AsVelo().SingleOrDefault(static value => value > 10, 42));
        Assert.Throws<InvalidOperationException>(() => Array.Empty<int>().AsVelo().Single());
        Assert.Throws<InvalidOperationException>(() => values.AsVelo().Single());
        Assert.Throws<InvalidOperationException>(() => values.AsVelo().Single(static value => value > 1));
        Assert.Throws<InvalidOperationException>(() => values.AsVelo().SingleOrDefault());
    }

    [Fact]
    public void CountAndLongCount_SupportPredicatesAndMetadata()
    {
        int[] values = [1, 2, 3, 4, 5, 6];
        Assert.Equal(values.Count(static value => value % 2 == 0), values.AsVelo().Count(static value => value % 2 == 0));
        Assert.Equal(values.LongCount(), values.AsVelo().LongCount());
        Assert.Equal(values.LongCount(static value => value > 3), values.AsVelo().LongCount(static value => value > 3));
        Assert.True(values.AsVelo().TryGetNonEnumeratedCount(out int count));
        Assert.Equal(values.Length, count);
        Assert.False(values.AsVelo().Where(static value => value > 2).TryGetNonEnumeratedCount(out _));
    }

    [Fact]
    public void Aggregate_ImplementsAllStandardOverloads()
    {
        int[] values = [1, 2, 3, 4];

        Assert.Equal(values.Aggregate(static (current, value) => current + value), values.AsVelo().Aggregate(static (current, value) => current + value));
        Assert.Equal(values.Aggregate(10, static (current, value) => current + value), values.AsVelo().Aggregate(10, static (current, value) => current + value));
        Assert.Equal(values.Aggregate(10, static (current, value) => current + value, static total => total.ToString()),
            values.AsVelo().Aggregate(10, static (current, value) => current + value, static total => total.ToString()));
        Assert.Throws<InvalidOperationException>(() => Array.Empty<int>().AsVelo().Aggregate(static (a, b) => a + b));
        Assert.Equal(0, Array.Empty<int>().AsVelo().Aggregate(0, static (a, b) => a + b));
    }

    [Fact]
    public void MaterializersAndSequenceEqual_MatchSystemLinq()
    {
        int[] values = [1, 2, 3, 2];
        Assert.Equal(values.ToList(), values.AsVelo().ToList());
        Assert.True(values.ToHashSet().SetEquals(values.AsVelo().ToHashSet()));
        var expectedDictionary = values.Take(3).ToDictionary(static value => value, static value => value * 10);
        var actualDictionary = values.Take(3).AsVelo().ToDictionary(static value => value, static value => value * 10);
        Assert.Equal(expectedDictionary.OrderBy(static pair => pair.Key), actualDictionary.OrderBy(static pair => pair.Key));
        Assert.True(values.AsVelo().SequenceEqual(values));
        Assert.True(values.AsVelo().SequenceEqual(values.AsVelo()));
        Assert.False(values.AsVelo().SequenceEqual(values.Reverse()));
        Assert.False(values.AsVelo().SequenceEqual(new[] { 1, 2 }.AsVelo()));
        Assert.Throws<ArgumentException>(() => values.AsVelo().ToDictionary(static _ => 0));
        Assert.Throws<ArgumentNullException>(() => values.AsVelo().SequenceEqual(null!));
    }

    [Fact]
    public void MinByAndMaxBy_MatchSystemLinq()
    {
        string[] values = ["pear", "watermelon", "fig", "plum"];
        Assert.Equal(values.MinBy(static value => value.Length), values.AsVelo().MinBy(static value => value.Length));
        Assert.Equal(values.MaxBy(static value => value.Length), values.AsVelo().MaxBy(static value => value.Length));
        Assert.Null(Array.Empty<string>().AsVelo().MinBy(static value => value.Length));
        Assert.Throws<InvalidOperationException>(() => Array.Empty<int>().AsVelo().MinBy(static value => value));
        Assert.Throws<InvalidOperationException>(() => Array.Empty<int>().AsVelo().MaxBy(static value => value));

        (string? Key, int Id)[] nullableKeys =
        [
            (null, 0),
            ("z", 1),
            ("a", 2),
            (null, 3)
        ];
        Assert.Equal(nullableKeys.MinBy(static value => value.Key), nullableKeys.AsVelo().MinBy(static value => value.Key));
        Assert.Equal(nullableKeys.MaxBy(static value => value.Key), nullableKeys.AsVelo().MaxBy(static value => value.Key));
        (string? Key, int Id)[] allNullKeys = [(null, 0), (null, 1)];
        Assert.Equal(allNullKeys.MinBy(static value => value.Key), allNullKeys.AsVelo().MinBy(static value => value.Key));
        Assert.Equal(allNullKeys.MaxBy(static value => value.Key), allNullKeys.AsVelo().MaxBy(static value => value.Key));

        int[] numbers = [3, 1, 8, 4];
        Assert.Equal(numbers.Min(static value => -value), numbers.AsVelo().Min(static value => -value));
        Assert.Equal(numbers.Max(static value => -value), numbers.AsVelo().Max(static value => -value));
        Assert.Equal(numbers.Average(static value => value * 2), numbers.AsVelo().Average(static value => value * 2));
    }

    [Fact]
    public void SpanSupportsAddedTerminals()
    {
        ReadOnlySpan<int> values = [1, 2, 3];
        VeloSpanSequence<int, SpanSource<int>, SpanEnumerator<int>> sequence = values.AsVelo();
        Assert.Equal(3L, sequence.LongCount());
        Assert.Equal(2, values.Slice(1, 1).AsVelo().SingleOrDefault(2));
        Assert.Equal(16, sequence.Aggregate(10, static (sum, value) => sum + value));
        Assert.Equal(new[] { 1, 2, 3 }, sequence.ToList());
        Assert.Equal(2.0, sequence.Average(static value => value));
        Assert.Equal(2, sequence.Count(static value => value > 1));
        Assert.Equal(2L, sequence.LongCount(static value => value > 1));
        Assert.True(sequence.TryGetNonEnumeratedCount(out int count));
        Assert.Equal(3, count);
        Assert.Equal(2, sequence.Single(static value => value == 2));
        Assert.Equal(2, sequence.SingleOrDefault(static value => value == 2, 42));
        Assert.Equal(6, sequence.Aggregate(static (left, right) => left + right));
        Assert.Equal("6", sequence.Aggregate(0, static (sum, value) => sum + value, static sum => sum.ToString()));
        Assert.True(new HashSet<int> { 1, 2, 3 }.SetEquals(sequence.ToHashSet()));
        var expectedDictionary = new Dictionary<int, int> { [1] = 10, [2] = 20, [3] = 30 };
        var actualDictionary = sequence.ToDictionary(static value => value, static value => value * 10);
        Assert.Equal(expectedDictionary.OrderBy(static pair => pair.Key), actualDictionary.OrderBy(static pair => pair.Key));
        Assert.True(sequence.SequenceEqual([1, 2, 3]));
        Assert.Equal(1, sequence.MinBy(static value => value));
        Assert.Equal(3, sequence.MaxBy(static value => value));
    }
}
