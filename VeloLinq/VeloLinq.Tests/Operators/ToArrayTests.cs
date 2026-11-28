using VeloLinq.Extensions;
using VeloLinq.Tests.Shared;

namespace VeloLinq.Tests.Operators;

public class ToArrayTests
{
    [Fact]
    public void ToArray_ReturnsEmptyArrayForEmptySource()
    {
        int[] result = Array.Empty<int>().AsVelo().ToArray();

        Assert.Empty(result);
    }

    [Fact]
    public void ToArray_MaterializesFilteredAndProjectedSequence()
    {
        int[] result = new[] { 1, 2, 3, 4, 5, 6 }
            .AsVelo()
            .Where(new IsEven())
            .Select(static value => value * 10)
            .ToArray();

        Assert.Equal(new[] { 20, 40, 60 }, result);
    }
}
