using VeloLinq.Extensions;

namespace VeloLinq.Tests.Sources;

public class ArraySourceTests
{
    private static readonly int[] s_sourceArray = [1, 2, 3, 4];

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
        int count = s_sourceArray.AsVelo().Count();

        Assert.Equal(4, count);
    }

    [Fact]
    public void AsVelo_ThrowsForNullArray()
    {
#pragma warning disable CS8625 // Cannot convert null literal to non-nullable reference type.
        Assert.Throws<ArgumentNullException>(() => VeloExtensions.AsVelo((int[]?)null));
#pragma warning restore CS8625 // Cannot convert null literal to non-nullable reference type.
    }
}
