using VeloLinq.Extensions;

namespace VeloLinq.Tests.Operators;

public class ExtendedOperatorsTests
{
    [Fact]
    public void IndexedWhereAndSelect_MatchSystemLinq()
    {
        int[] values = [10, 20, 30, 40, 50];

        int[] where = values.AsVelo().Where(static (value, index) => index % 2 == 0).ToArray();
        int[] select = values.AsVelo().Select(static (value, index) => value + index).ToArray();

        Assert.Equal(values.Where(static (value, index) => index % 2 == 0), where);
        Assert.Equal(values.Select(static (value, index) => value + index), select);
    }

    [Fact]
    public void SkipWhileAndTakeWhile_SupportPredicatesAndIndexes()
    {
        int[] values = [1, 2, 3, 4, 1, 2];

        Assert.Equal(values.SkipWhile(static value => value < 3), values.AsVelo().SkipWhile(static value => value < 3).ToArray());
        Assert.Equal(values.TakeWhile(static value => value < 4), values.AsVelo().TakeWhile(static value => value < 4).ToArray());
        Assert.Equal(values.SkipWhile(static (value, index) => index < 2), values.AsVelo().SkipWhile(static (value, index) => index < 2).ToArray());
        Assert.Equal(values.TakeWhile(static (value, index) => index < 3), values.AsVelo().TakeWhile(static (value, index) => index < 3).ToArray());
        Assert.Empty(Array.Empty<int>().AsVelo().TakeWhile(static _ => true).ToArray());
    }

    [Fact]
    public void AppendPrependConcatAndDefaultIfEmpty_MatchSystemLinq()
    {
        int[] first = [1, 2, 3];
        int[] second = [4, 5];

        Assert.Equal(first.Append(4), first.AsVelo().Append(4).ToArray());
        Assert.Equal(first.Prepend(0), first.AsVelo().Prepend(0).ToArray());
        Assert.Equal(first.Concat(second), first.AsVelo().Concat(second.AsVelo()).ToArray());
        Assert.Equal(new[] { 9 }, Array.Empty<int>().AsVelo().DefaultIfEmpty(9).ToArray());
        Assert.Equal(first, first.AsVelo().DefaultIfEmpty(9).ToArray());
        Assert.Equal(4, first.AsVelo().Append(4).Count());
    }

    [Fact]
    public void DistinctAndReverse_MatchSystemLinqAndKeepSourceUnchanged()
    {
        int[] values = [1, 2, 1, 3, 2, 4];

        Assert.Equal(values.Distinct(), values.AsVelo().Distinct().ToArray());
        Assert.Equal(values.Reverse(), values.AsVelo().Reverse().ToArray());
        Assert.Equal(values, values.AsVelo().ToArray());
        Assert.Equal(new[] { "a", "B" }, new[] { "a", "A", "B" }.AsVelo().Distinct(StringComparer.OrdinalIgnoreCase).ToArray());
    }

    [Fact]
    public void ZipAndChunk_MatchSystemLinq()
    {
        int[] first = [1, 2, 3, 4, 5];
        int[] second = [10, 20, 30];

        Assert.Equal(first.Zip(second, static (a, b) => a + b), first.AsVelo().Zip(second.AsVelo(), static (a, b) => a + b).ToArray());
        Assert.Equal(first.Chunk(2).SelectMany(static chunk => chunk), first.AsVelo().Chunk(2).ToArray().SelectMany(static chunk => chunk).ToArray());
        Assert.Equal(new[] { new[] { 1, 2 }, new[] { 3, 4 }, new[] { 5 } }, first.AsVelo().Chunk(2).ToArray());
        Assert.Throws<ArgumentOutOfRangeException>(() => first.AsVelo().Chunk(0));
    }
}
