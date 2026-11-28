using VeloLinq.Extensions;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Tests.Shared;

namespace VeloLinq.Tests.Operators;

public class SelectTests
{
    [Fact]
    public void Select_TypedStructWrapperProjectsValues()
    {
        int[] result = new[] { 1, 2, 3 }
            .AsVelo()
            .Select(VeloSelector.Create<int, int, MultiplyByTwo>(new MultiplyByTwo()))
            .ToArray();

        Assert.Equal(new[] { 2, 4, 6 }, result);
    }

    [Fact]
    public void Select_InterfaceOverloadInfersResultTypeFromImplementation()
    {
        string[] result = new[] { 1, 2, 3 }
            .AsVelo()
            .Select(new ToStringSelector())
            .ToArray();

        Assert.Equal(new[] { "1", "2", "3" }, result);
    }

    [Fact]
    public void Select_DelegateProjectsValues()
    {
        int[] result = new[] { 1, 2, 3 }
            .AsVelo()
            .Select(static value => value * 2)
            .ToArray();

        Assert.Equal(new[] { 2, 4, 6 }, result);
    }

    [Fact]
    public void Select_CountDoesNotInvokeSelector()
    {
        InvocationCounter counter = new();

        int count = new[] { 1, 2, 3, 4 }
            .AsVelo()
            .Where(new IsEven())
            .Select(new CountingSelector(counter))
            .Count();

        Assert.Equal(2, count);
        Assert.Equal(0, counter.Count);
    }

    [Fact]
    public void WhereSelect_ComposesWithoutMaterializingIntermediateArrays()
    {
        int[] result = new[] { 1, 2, 3, 4, 5, 6 }
            .AsVelo()
            .Where(new IsEven())
            .Select(VeloSelector.Create<int, int, MultiplyByTwo>(new MultiplyByTwo()))
            .ToArray();

        Assert.Equal(new[] { 4, 8, 12 }, result);
    }
}
