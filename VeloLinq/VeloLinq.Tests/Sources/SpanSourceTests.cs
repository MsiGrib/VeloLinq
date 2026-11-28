using VeloLinq.Extensions;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Tests.Shared;

namespace VeloLinq.Tests.Sources;

public class SpanSourceTests
{
    [Fact]
    public void AsVelo_EnumeratesReadOnlySpan()
    {
        ReadOnlySpan<int> values = [1, 2, 3, 4];

        int[] result = values.AsVelo().ToArray();

        Assert.Equal(new[] { 1, 2, 3, 4 }, result);
    }

    [Fact]
    public void AsVelo_AcceptsMutableSpan()
    {
        Span<int> values = stackalloc[] { 1, 2, 3, 4 };

        int[] result = values.AsVelo().ToArray();

        Assert.Equal(new[] { 1, 2, 3, 4 }, result);
    }

    [Fact]
    public void SpanPipeline_SupportsWhereSelectAndSum()
    {
        ReadOnlySpan<int> values = [1, 2, 3, 4, 5, 6];

        int result = values
            .AsVelo()
            .Where(new IsEven())
            .Select(VeloSelector.Create<int, int, MultiplyByTwo>(new MultiplyByTwo()))
            .Sum();

        Assert.Equal(24, result);
    }

    [Fact]
    public void SpanPipeline_SelectCanInferResultTypeFromStructSelector()
    {
        ReadOnlySpan<int> values = [1, 2, 3];

        string[] result = values
            .AsVelo()
            .Select(new ToStringSelector())
            .ToArray();

        Assert.Equal(new[] { "1", "2", "3" }, result);
    }

    [Fact]
    public void SpanPipeline_SupportsDelegateOverloads()
    {
        ReadOnlySpan<int> values = [1, 2, 3, 4, 5, 6];

        int[] result = values
            .AsVelo()
            .Where(static value => value % 2 == 0)
            .Select(static value => value * 3)
            .ToArray();

        Assert.Equal(new[] { 6, 12, 18 }, result);
    }
}
