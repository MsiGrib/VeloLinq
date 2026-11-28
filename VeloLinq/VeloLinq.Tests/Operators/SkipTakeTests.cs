using VeloLinq.Extensions;

namespace VeloLinq.Tests.Operators;

public class SkipTakeTests
{
    [Fact]
    public void Skip_SkipsRequestedElements()
    {
        int[] result = new[] { 1, 2, 3, 4, 5 }.AsVelo().Skip(2).ToArray();
        Assert.Equal(new[] { 3, 4, 5 }, result);
    }

    [Fact]
    public void Take_ReturnsAtMostRequestedElements()
    {
        int[] result = new[] { 1, 2, 3, 4, 5 }.AsVelo().Take(3).ToArray();
        Assert.Equal(new[] { 1, 2, 3 }, result);
    }

    [Fact]
    public void SkipTake_ComposesAfterWhereSelect()
    {
        int[] result = new[] { 1, 2, 3, 4, 5, 6, 7, 8 }
            .AsVelo()
            .Where(static value => value % 2 == 0)
            .Select(static value => value * 10)
            .Skip(1)
            .Take(2)
            .ToArray();

        Assert.Equal(new[] { 40, 60 }, result);
    }

    [Fact]
    public void SkipAndTake_CountUsesKnownLengthWhenAvailable()
    {
        Assert.Equal(3, new[] { 1, 2, 3, 4, 5 }.AsVelo().Skip(2).Count());
        Assert.Equal(2, new[] { 1, 2, 3, 4, 5 }.AsVelo().Take(2).Count());
        Assert.Equal(0, new[] { 1, 2, 3 }.AsVelo().Skip(10).Count());
    }

    [Fact]
    public void SkipTake_ZeroAndBeyondLengthAreHandled()
    {
        Assert.Equal(new[] { 1, 2, 3 }, new[] { 1, 2, 3 }.AsVelo().Skip(0).ToArray());
        Assert.Empty(new[] { 1, 2, 3 }.AsVelo().Take(0).ToArray());
        Assert.Empty(new[] { 1, 2, 3 }.AsVelo().Take(10).Skip(10).ToArray());
    }

    [Fact]
    public void SkipTake_RejectNegativeArguments()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new[] { 1 }.AsVelo().Skip(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => new[] { 1 }.AsVelo().Take(-1));
    }

    [Fact]
    public void SpanSkipTakeWorks()
    {
        ReadOnlySpan<int> values = [1, 2, 3, 4, 5];
        int[] result = values.AsVelo().Skip(1).Take(3).ToArray();
        Assert.Equal(new[] { 2, 3, 4 }, result);
    }
}
