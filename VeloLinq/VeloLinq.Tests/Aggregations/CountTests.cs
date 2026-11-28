using VeloLinq.Extensions;
using VeloLinq.Tests.Shared;

namespace VeloLinq.Tests.Aggregations;

public class CountTests
{
    [Fact]
    public void Count_ReturnsZeroForEmptySource()
    {
        int count = Array.Empty<int>().AsVelo().Count();

        Assert.Equal(0, count);
    }

    [Fact]
    public void Count_AfterWhereReturnsMatchingCount()
    {
        int count = new[] { 1, 2, 3, 4, 5, 6 }
            .AsVelo()
            .Where(new IsEven())
            .Count();

        Assert.Equal(3, count);
    }
}
