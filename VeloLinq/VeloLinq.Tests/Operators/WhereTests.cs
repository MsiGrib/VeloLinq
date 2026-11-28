using VeloLinq.Extensions;
using VeloLinq.Tests.Shared;

namespace VeloLinq.Tests.Operators;

public class WhereTests
{
    [Fact]
    public void Where_StructPredicateFiltersValues()
    {
        int[] result = new[] { 1, 2, 3, 4, 5, 6 }
            .AsVelo()
            .Where(new IsEven())
            .ToArray();

        Assert.Equal(new[] { 2, 4, 6 }, result);
    }

    [Fact]
    public void Where_DelegatePredicateFiltersValues()
    {
        int[] result = new[] { 1, 2, 3, 4, 5, 6 }
            .AsVelo()
            .Where(static value => value > 3)
            .ToArray();

        Assert.Equal(new[] { 4, 5, 6 }, result);
    }

    [Fact]
    public void Where_CountCountsMatchingValues()
    {
        int count = new[] { 1, 2, 3, 4, 5, 6 }
            .AsVelo()
            .Where(new IsEven())
            .Count();

        Assert.Equal(3, count);
    }
}
