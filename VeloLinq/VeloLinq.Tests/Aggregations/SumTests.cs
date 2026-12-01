using VeloLinq.Extensions;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Tests.Shared;

namespace VeloLinq.Tests.Aggregations;

public class SumTests
{
    [Fact]
    public void Sum_ReturnsSumOfValues()
    {
        int sum = new[] { 1, 2, 3, 4 }.AsVelo().Sum();

        Assert.Equal(10, sum);
    }

    [Fact]
    public void Sum_WorksAfterWhereSelect()
    {
        int sum = new[] { 1, 2, 3, 4, 5, 6 }
            .AsVelo()
            .Where(new IsEven())
            .Select(VeloSelector.Create<int, int, MultiplyByTwo>(new MultiplyByTwo()))
            .Sum();

        Assert.Equal(24, sum);
    }

    [Fact]
    public void Sum_ReturnsZeroForEmptySource()
    {
        int sum = Array.Empty<int>().AsVelo().Sum();

        Assert.Equal(0, sum);
    }

    [Fact]
    public void Sum_ThrowsWhenCheckedIntegerSumOverflows()
    {
        Assert.Throws<OverflowException>(() => new[] { int.MaxValue, 1 }.AsVelo().Sum());
    }

    [Fact]
    public void Sum_SelectorOverloadMatchesSelectThenSum()
    {
        int sum = new[] { 1, 2, 3, 4 }.AsVelo().Sum(static value => value * 3);
        Assert.Equal(30, sum);

        long projectedSum = new[] { 1, 2, 3, 4 }
            .AsVelo()
            .Sum(VeloSelector.Create<int, long, ToLongSelector>(new ToLongSelector()));
        Assert.Equal(10L, projectedSum);
    }

    [Fact]
    public void Sum_SelectorOverloadSupportsSpan()
    {
        ReadOnlySpan<int> values = [1, 2, 3, 4];
        long sum = values.AsVelo().Sum(static value => (long)value * 2);
        Assert.Equal(20L, sum);
    }

}
