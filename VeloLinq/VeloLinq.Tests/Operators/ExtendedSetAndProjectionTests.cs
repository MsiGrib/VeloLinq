using VeloLinq.Extensions;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Operators;
using VeloLinq.Structures.Sources;

namespace VeloLinq.Tests.Operators;

public class ExtendedSetAndProjectionTests
{
    [Fact]
    public void SelectMany_AndCollectionResultSelector_MatchSystemLinq()
    {
        int[] values = [1, 2, 3];
        Assert.Equal(values.SelectMany(static value => Enumerable.Range(0, value)),
            values.AsVelo().SelectMany(static value => Enumerable.Range(0, value)).ToArray());

        string[] expected = values.SelectMany(
            static value => Enumerable.Range(0, value),
            static (outer, inner) => $"{outer}:{inner}").ToArray();
        string[] actual = values.AsVelo().SelectMany(
            static value => Enumerable.Range(0, value),
            static (outer, inner) => $"{outer}:{inner}").ToArray();
        Assert.Equal(expected, actual);
        Assert.Empty(Array.Empty<int>().AsVelo().SelectMany(static value => new[] { value }).ToArray());

        int[] indexedExpected = values.SelectMany((value, index) => Enumerable.Range(value, index + 1)).ToArray();
        VeloSequence<int, IndexedSelectManySource<int, int, int, ArraySource<int>, ArrayEnumerator<int>>, IndexedSelectManyEnumerator<int, int, int, ArrayEnumerator<int>>> indexed = values.AsVelo().SelectMany((value, index) => Enumerable.Range(value, index + 1));
        Assert.Equal(indexedExpected, indexed.ToArray());
        Assert.Equal(indexedExpected, indexed.ToArray()); // each enumeration starts its index at zero
    }

    [Fact]
    public void OfTypeAndCast_MatchSystemLinq()
    {
        object?[] values = [1, "two", null, 3L, "four"];
        Assert.Equal(values.OfType<string>(), values.AsVelo().OfType<string>().ToArray());
        Assert.Equal(values.Cast<object?>(), values.AsVelo().Cast<object?>().ToArray());
        Assert.Throws<InvalidCastException>(() => values.AsVelo().Cast<int>().ToArray());
    }

    [Fact]
    public void SetOperators_MatchSystemLinqAndPreserveFirstOccurrenceOrder()
    {
        int[] first = [1, 2, 2, 3, 4, 1];
        int[] second = [3, 3, 4, 5];

        Assert.Equal(first.Except(second), first.AsVelo().Except(second).ToArray());
        Assert.Equal(first.Intersect(second), first.AsVelo().Intersect(second).ToArray());
        Assert.Equal(first.Union(second), first.AsVelo().Union(second).ToArray());
        Assert.Equal(first.DistinctBy(static value => value % 3), first.AsVelo().DistinctBy(static value => value % 3).ToArray());
        Assert.Equal(first.ExceptBy([1, 3], static value => value % 5), first.AsVelo().ExceptBy([1, 3], static value => value % 5).ToArray());
        Assert.Equal(first.IntersectBy([1, 3], static value => value % 5), first.AsVelo().IntersectBy([1, 3], static value => value % 5).ToArray());
        Assert.Equal(first.UnionBy(second, static value => value % 5), first.AsVelo().UnionBy(second, static value => value % 5).ToArray());
        Assert.Equal(new[] { "a", "B", "C" }, new[] { "a", "A", "B" }.AsVelo().Union(["b", "C"], StringComparer.OrdinalIgnoreCase).ToArray());
    }

    [Fact]
    public void SkipLastAndTakeLast_MatchSystemLinqForBoundaryCounts()
    {
        int[] values = [1, 2, 3, 4, 5];
        foreach (int count in new[] { -2, 0, 1, 3, 5, 9 })
        {
            Assert.Equal(values.SkipLast(count), values.AsVelo().SkipLast(count).ToArray());
            Assert.Equal(values.TakeLast(count), values.AsVelo().TakeLast(count).ToArray());
        }
        Assert.Empty(Array.Empty<int>().AsVelo().TakeLast(3).ToArray());
    }

    [Fact]
    public void EnumerableAdapterAndIndexOverloads_WorkForFromEndIndexes()
    {
        IEnumerable<int> enumerable = YieldValues();
        Assert.Equal([1, 2, 3, 4], enumerable.AsVelo().ToArray());
        Assert.Equal(4, enumerable.AsVelo().ElementAt(^1));
        Assert.Equal(3, enumerable.AsVelo().ElementAt(^2));
        Assert.Equal(-1, enumerable.AsVelo().ElementAtOrDefault(^5, -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => enumerable.AsVelo().ElementAt(^0));
    }

    [Fact]
    public void RangeRepeatAndEmpty_MatchSystemLinq()
    {
        Assert.Equal(Enumerable.Range(-3, 5), VeloExtensions.Range(-3, 5).ToArray());
        Assert.Equal(Enumerable.Repeat("velo", 4), VeloExtensions.Repeat("velo", 4).ToArray());
        Assert.Empty(VeloExtensions.Empty<int>().ToArray());
        Assert.Throws<ArgumentOutOfRangeException>(() => VeloExtensions.Range(0, -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => VeloExtensions.Range(int.MaxValue, 2));
        Assert.Throws<ArgumentOutOfRangeException>(() => VeloExtensions.Repeat(1, -1));
    }

    private static IEnumerable<int> YieldValues()
    {
        yield return 1;
        yield return 2;
        yield return 3;
        yield return 4;
    }
}
