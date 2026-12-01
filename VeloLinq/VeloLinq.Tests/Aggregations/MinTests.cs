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

    [Fact]
    public void Min_UsesMetadataOnlyWhenCallerAssumesSorted()
    {
        int[] values = [1, 2, 3, 4, 5];
        Assert.Equal(1, values.AsVelo().AssumeSortedAscending().Min());
        Assert.Equal(-2, new[] { 5, 1, 8, -2, 3 }.AsVelo().Min());
    }

}
