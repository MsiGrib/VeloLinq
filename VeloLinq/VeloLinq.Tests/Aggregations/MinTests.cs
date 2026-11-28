using VeloLinq.Extensions;

namespace VeloLinq.Tests.Aggregations;

public class MinTests
{
    [Fact]
    public void Min_ReturnsMinimumValue()
    {
        int min = new[] { 9, 3, 7, 1, 5 }.AsVelo().Min();

        Assert.Equal(1, min);
    }

    [Fact]
    public void Min_UsesSortedAscendingMetadata()
    {
        int min = new[] { 1, 2, 3, 4, 5 }.AsVelo().AssumeSortedAscending().Min();

        Assert.Equal(1, min);
    }

    [Fact]
    public void Min_ThrowsForEmptySource()
    {
        Assert.Throws<InvalidOperationException>(() => Array.Empty<int>().AsVelo().Min());
    }
}
