using VeloLinq.Extensions;
using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Sources;
using VeloLinq.Tests.Shared;

namespace VeloLinq.Tests.OverloadCoverage;

/// <summary>
/// Exercises each public VeloSpanSequence extension overload at least once.
/// The test is intentionally a broad overload smoke/parity test; focused edge-case
/// assertions remain in the existing operator-specific test classes.
/// </summary>
public sealed class SpanOverloadCoverageTests
{
    [Fact]
    public void SpanProjectionFilteringAndNumericOverloads_AreInvocableAndMatchLinq()
    {
        ReadOnlySpan<int> values = [1, 2, 3];
        VeloSpanSequence<int, SpanSource<int>, SpanEnumerator<int>> sequence = values.AsVelo();
        ISelector<int, int> interfaceSelector = new MultiplyByTwo();
        var structSelector = VeloSelector.Create<int, int, MultiplyByTwo>(new MultiplyByTwo());

        Assert.Equal([2], sequence.Where(new IsEven()).ToArray());
        Assert.Equal([2], sequence.Where(static value => value % 2 == 0).ToArray());

        Assert.Equal([2, 4, 6], sequence.Select(structSelector).ToArray());
        Assert.Equal([2, 4, 6], sequence.Select(interfaceSelector).ToArray());
        Assert.Equal([3, 6, 9], sequence.Select(static value => value * 3).ToArray());

        Assert.Equal(3, sequence.Count());
        Assert.Equal(1, sequence.Count(new IsEven()));
        Assert.Equal(2, sequence.Count(static value => value > 1));

        Assert.Equal(6, sequence.Sum());
        Assert.Equal(12, sequence.Sum(structSelector));
        Assert.Equal(12, sequence.Sum(interfaceSelector));
        Assert.Equal(18, sequence.Sum(static value => value * 3));

        Assert.Equal(1, sequence.Min());
        Assert.Equal(3, sequence.Max());
        Assert.Equal(-3, sequence.Min(static value => -value));
        Assert.Equal(-1, sequence.Max(static value => -value));

        Assert.Equal(2d, sequence.Average());
        Assert.Equal(2d, new long[] { 1, 2, 3 }.AsSpan().AsVelo().Average());
        Assert.Equal(2f, new float[] { 1, 2, 3 }.AsSpan().AsVelo().Average());
        Assert.Equal(2d, new double[] { 1, 2, 3 }.AsSpan().AsVelo().Average());
        Assert.Equal(2m, new decimal[] { 1, 2, 3 }.AsSpan().AsVelo().Average());

        Assert.Equal(2d, sequence.Average(static value => value));
        Assert.Equal(2d, sequence.Average(static value => (long)value));
        Assert.Equal(2f, sequence.Average(static value => (float)value));
        Assert.Equal(2d, sequence.Average(static value => (double)value));
        Assert.Equal(2m, sequence.Average(static value => (decimal)value));
    }

    [Fact]
    public void SpanPredicateTerminals_ExerciseAllPredicateOverloads()
    {
        ReadOnlySpan<int> values = [1, 2, 3];
        ReadOnlySpan<int> empty = [];
        VeloSpanSequence<int, SpanSource<int>, SpanEnumerator<int>> sequence = values.AsVelo();
        VeloSpanSequence<int, SpanSource<int>, SpanEnumerator<int>> emptySequence = empty.AsVelo();

        Assert.True(sequence.Any());
        Assert.True(sequence.Any(new IsEven()));
        Assert.True(sequence.Any(static value => value == 3));
        Assert.False(sequence.All(new IsEven()));
        Assert.True(sequence.All(static value => value > 0));
        Assert.True(sequence.Contains(2));

        Assert.Equal(1, sequence.First());
        Assert.Equal(2, sequence.First(new IsEven()));
        Assert.Equal(3, sequence.First(static value => value > 2));

        Assert.Equal(-1, emptySequence.FirstOrDefault(-1));
        Assert.Equal(2, sequence.FirstOrDefault(new IsEven(), -1));
        Assert.Equal(3, sequence.FirstOrDefault(static value => value > 2, -1));

        Assert.Equal(3, sequence.Last());
        Assert.Equal(2, sequence.Last(new IsEven()));
        Assert.Equal(2, sequence.Last(static value => value < 3));

        Assert.Equal(-1, emptySequence.LastOrDefault(-1));
        Assert.Equal(2, sequence.LastOrDefault(new IsEven(), -1));
        Assert.Equal(2, sequence.LastOrDefault(static value => value < 3, -1));

        Assert.Equal(2, sequence.ElementAt(1));
        Assert.Equal(42, sequence.ElementAtOrDefault(8, 42));
    }

    [Fact]
    public void SpanMaterializersCountingAndSingleOverloads_AreCovered()
    {
        ReadOnlySpan<int> values = [1, 2, 3];
        ReadOnlySpan<int> empty = [];
        ReadOnlySpan<int> one = [2];
        VeloSpanSequence<int, SpanSource<int>, SpanEnumerator<int>> sequence = values.AsVelo();
        VeloSpanSequence<int, SpanSource<int>, SpanEnumerator<int>> emptySequence = empty.AsVelo();
        VeloSpanSequence<int, SpanSource<int>, SpanEnumerator<int>> singleSequence = one.AsVelo();

        Assert.Equal(3L, sequence.LongCount());
        Assert.Equal(1L, sequence.LongCount(new IsEven()));
        Assert.Equal(2L, sequence.LongCount(static value => value > 1));

        Assert.True(sequence.TryGetNonEnumeratedCount(out int count));
        Assert.Equal(3, count);

        Assert.Equal(2, singleSequence.Single());
        Assert.Equal(2, sequence.Single(new IsEven()));
        Assert.Equal(3, sequence.Single(static value => value > 2));

        Assert.Equal(-1, emptySequence.SingleOrDefault(-1));
        Assert.Equal(2, sequence.SingleOrDefault(new IsEven(), -1));
        Assert.Equal(3, sequence.SingleOrDefault(static value => value > 2, -1));

        Assert.Equal(6, sequence.Aggregate(static (left, right) => left + right));
        Assert.Equal(16, sequence.Aggregate(10, static (sum, value) => sum + value));
        Assert.Equal("16", sequence.Aggregate(10, static (sum, value) => sum + value, static sum => sum.ToString()));

        Assert.Equal(values.ToArray(), sequence.ToArray());
        Assert.Equal(values.ToArray(), sequence.ToList());
        Assert.True(new HashSet<int>(values.ToArray()).SetEquals(sequence.ToHashSet()));

        var dictionary = sequence.ToDictionary(static value => value, static value => value * 10);
        Assert.Equal(10, dictionary[1]);
        Assert.Equal(20, dictionary[2]);
        Assert.Equal(30, dictionary[3]);
        Assert.True(sequence.SequenceEqual(values.ToArray()));

        Assert.Equal(1, sequence.MinBy(static value => value));
        Assert.Equal(3, sequence.MaxBy(static value => value));
        Assert.Equal([2, 3], sequence.Skip(1).ToArray());
        Assert.Equal([1, 2], sequence.Take(2).ToArray());
    }
}
