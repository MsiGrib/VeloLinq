using VeloLinq.Extensions;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Sources;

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
#pragma warning disable CS8625 // Cannot convert null literal to non-nullable reference type.
        Assert.Throws<ArgumentNullException>(() => VeloExtensions.AsVelo((List<int>?)null));
#pragma warning restore CS8625 // Cannot convert null literal to non-nullable reference type.
    }

    [Fact]
    public void ListSourceSupportsNewTerminalsAndOperators()
    {
        List<int> values = [2, 4, 6, 8];
        VeloSequence<int, ListSource<int>, ListEnumerator<int>> sequence = values.AsVelo();

        Assert.True(sequence.Any());
        Assert.Equal(8, sequence.Last());
        Assert.Equal(10, sequence.Skip(1).Take(2).Sum());
        Assert.Equal(5d, sequence.Average());
    }

}
