using VeloLinq.Extensions;

namespace VeloLinq.Tests.Sources;

public class ListSourceTests
{
    [Fact]
    public void AsVelo_EnumeratesList()
    {
        List<int> values = [1, 2, 3, 4];

        int[] result = values.AsVelo().ToArray();

        Assert.Equal(values, result);
    }

    [Fact]
    public void AsVelo_ThrowsForNullList()
    {
        Assert.Throws<ArgumentNullException>(() => VeloExtensions.AsVelo<int>((List<int>?)null));
    }
}
