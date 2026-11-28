using VeloLinq.Extensions;
using VeloLinq.Tests.Shared;
using VeloLinq.Structures.Abstractions;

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
}
