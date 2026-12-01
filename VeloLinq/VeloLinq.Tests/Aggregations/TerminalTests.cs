using VeloLinq.Extensions;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Sources;
using VeloLinq.Tests.Shared;

namespace VeloLinq.Tests.Aggregations;

public class TerminalTests
{
    [Fact]
    public void Any_ReturnsFalseForEmptyAndTrueForNonEmpty()
    {
        Assert.False(Array.Empty<int>().AsVelo().Any());
        Assert.True(new[] { 5 }.AsVelo().Any());
    }

    [Fact]
    public void AnyPredicateAndAllMatchSystemLinq()
    {
        int[] values = [1, 2, 3, 4, 5];
        Assert.Equal(values.Any(static value => value > 4), values.AsVelo().Any(static value => value > 4));
        Assert.Equal(values.All(static value => value < 6), values.AsVelo().All(static value => value < 6));
        Assert.False(values.AsVelo().All(static value => value < 5));
        Assert.True(Array.Empty<int>().AsVelo().All(static value => value > 0));
    }

    [Fact]
    public void PredicateTerminalsShortCircuit()
    {
        InvocationCounter counter = new();
        bool found = new[] { 1, 2, 3, 4 }.AsVelo().Any(new CountingPredicate(counter));
        Assert.True(found);
        Assert.Equal(1, counter.Count);

        counter.Count = 0;
        int first = new[] { 1, 2, 3, 4 }.AsVelo().First(new CountingPredicate(counter));
        Assert.Equal(1, first);
        Assert.Equal(1, counter.Count);
    }

    [Fact]
    public void Contains_UsesEquality()
    {
        string[] values = ["alpha", "beta", "gamma"];
        Assert.Equal(values.Contains("beta"), values.AsVelo().Contains("beta"));
        Assert.Equal(values.Contains("delta"), values.AsVelo().Contains("delta"));
    }

    [Fact]
    public void FirstAndLastMatchSystemLinq()
    {
        int[] values = [10, 20, 30, 40];
        Assert.Equal(values.First(), values.AsVelo().First());
        Assert.Equal(values.First(static value => value > 15), values.AsVelo().First(static value => value > 15));
        Assert.Equal(values.Last(), values.AsVelo().Last());
        Assert.Equal(values.LastOrDefault(), values.AsVelo().LastOrDefault());
        Assert.Equal(values.Last(static value => value < 35), values.AsVelo().Last(static value => value < 35));
        Assert.Equal(values.LastOrDefault(static value => value > 100, -1), values.AsVelo().LastOrDefault(static value => value > 100, -1));
    }

    [Fact]
    public void FirstOrDefaultSupportsExplicitDefault()
    {
        Assert.Equal(-1, Array.Empty<int>().AsVelo().FirstOrDefault(-1));
        Assert.Equal(-1, new[] { 1, 2, 3 }.AsVelo().FirstOrDefault(static value => value > 10, -1));
        Assert.Equal(2, new[] { 1, 2, 3 }.AsVelo().FirstOrDefault(static value => value > 1, -1));
    }

    [Fact]
    public void EmptyFirstAndLastThrowLikeLinq()
    {
        Assert.Throws<InvalidOperationException>(() => Array.Empty<int>().AsVelo().First());
        Assert.Throws<InvalidOperationException>(() => Array.Empty<int>().AsVelo().First(static value => value > 0));
        Assert.Throws<InvalidOperationException>(() => Array.Empty<int>().AsVelo().Last());
        Assert.Throws<InvalidOperationException>(() => new[] { 1, 2 }.AsVelo().First(static value => value > 5));
    }

    [Fact]
    public void ElementAtMatchesLinqAndHandlesInvalidIndexes()
    {
        int[] values = [5, 10, 15, 20];
        Assert.Equal(values.ElementAt(2), values.AsVelo().ElementAt(2));
        Assert.Equal(values.ElementAtOrDefault(8), values.AsVelo().ElementAtOrDefault(8));
        Assert.Equal(-1, values.AsVelo().ElementAtOrDefault(-1, -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => values.AsVelo().ElementAt(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => values.AsVelo().ElementAt(8));
    }

    [Fact]
    public void MaxSupportsNumbersStringsAndEmptySequence()
    {
        int[] values = [3, 9, -1, 4];
        Assert.Equal(values.Max(), values.AsVelo().Max());
        Assert.Equal("zebra", new[] { "apple", "zebra", "mango" }.AsVelo().Max());
        Assert.Equal("apple", new[] { "zebra", "apple", "mango" }.AsVelo().Min());
        Assert.Null(new string?[] { null, null }.AsVelo().Max());
        Assert.Equal(2, new int?[] { null, 4, 2 }.AsVelo().Min());
        Assert.Equal(4, new int?[] { null, 4, 2 }.AsVelo().Max());
        Assert.Null(new int?[] { null, null }.AsVelo().Min());
        Assert.Null(Array.Empty<int?>().AsVelo().Min());
        Assert.Null(Array.Empty<int?>().AsVelo().Max());
        Assert.Null(Array.Empty<string?>().AsVelo().Min());
        Assert.Null(Array.Empty<string?>().AsVelo().Max());
        Assert.Throws<InvalidOperationException>(() => Array.Empty<int>().AsVelo().Max());
    }

    [Fact]
    public void AverageMatchesLinqForSupportedNumericTypes()
    {
        Assert.Equal(new[] { 1, 2, 4 }.Average(), new[] { 1, 2, 4 }.AsVelo().Average());
        Assert.Equal(new[] { 1L, 2L, 4L }.Average(), new[] { 1L, 2L, 4L }.AsVelo().Average());
        Assert.Equal(new[] { 1f, 2f, 4f }.Average(), new[] { 1f, 2f, 4f }.AsVelo().Average());
        Assert.Equal(new[] { 1d, 2d, 4d }.Average(), new[] { 1d, 2d, 4d }.AsVelo().Average());
        Assert.Equal(new[] { 1m, 2m, 4m }.Average(), new[] { 1m, 2m, 4m }.AsVelo().Average());
    }

    [Fact]
    public void MinAndMaxFollowLinqFloatingPointNaNSemantics()
    {
        float[] singleValues = [1f, float.NaN, 3f];
        double[] doubleValues = [1d, double.NaN, 3d];

        Assert.True(float.IsNaN(singleValues.Min()));
        Assert.True(float.IsNaN(singleValues.AsVelo().Min()));
        Assert.Equal(singleValues.Max(), singleValues.AsVelo().Max());

        Assert.True(double.IsNaN(doubleValues.Min()));
        Assert.True(double.IsNaN(doubleValues.AsVelo().Min()));
        Assert.Equal(doubleValues.Max(), doubleValues.AsVelo().Max());

        Assert.Equal(new[] { float.NaN, 2f, 4f }.Max(), new[] { float.NaN, 2f, 4f }.AsVelo().Max());
        Assert.Equal(new[] { 4d, double.NaN, 2d }.Max(), new[] { 4d, double.NaN, 2d }.AsVelo().Max());
        Assert.True(float.IsNaN(new[] { float.NaN, float.NaN }.AsVelo().Max()));
    }

    [Fact]
    public void AverageThrowsForEmptySequence()
    {
        Assert.Throws<InvalidOperationException>(() => Array.Empty<int>().AsVelo().Average());
        Assert.Throws<InvalidOperationException>(() => Array.Empty<decimal>().AsVelo().Average());
    }

    [Fact]
    public void SpanSupportsTerminals()
    {
        ReadOnlySpan<int> values = [1, 2, 3, 4, 5];
        VeloSpanSequence<int, SpanSource<int>, SpanEnumerator<int>> sequence = values.AsVelo();
        Assert.True(sequence.Any(static value => value == 4));
        Assert.True(sequence.All(static value => value > 0));
        Assert.Equal(3, sequence.First(static value => value > 2));
        Assert.Equal(5, sequence.Last());
        Assert.Equal(4, sequence.ElementAt(3));
        Assert.Equal(5, sequence.Max());
        Assert.Equal(3d, sequence.Average());
    }
}
