using VeloLinq.Extensions;

namespace VeloLinq.Tests.Sources;

public class ArraySourceTests
{
    [Fact]
    public void AsVelo_EnumeratesArray()
    {
        int[] values = [1, 2, 3, 4];

        int[] result = values.AsVelo().ToArray();

        Assert.Equal(values, result);
    }

    [Fact]
    public void AsVelo_ReportsExactCount()
    {
        int count = new[] { 1, 2, 3, 4 }.AsVelo().Count();

        Assert.Equal(4, count);
    }

    [Fact]
    public void AsVelo_ThrowsForNullArray()
    {
        Assert.Throws<ArgumentNullException>(() => VeloExtensions.AsVelo<int>((int[]?)null));
    }
}
