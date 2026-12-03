using VeloLinq.Extensions;

namespace VeloLinq.Parallel.Tests;

public sealed class SetAndOrderingTests
{
    [Fact]
    public void Distinct_BothOverloads_OrderedAndUnordered_IncludeNulls_MatchPlinq()
    {
        int[] nums = Enumerable.Range(0, 3000).Select(static i => i % 250).ToArray();

        int[] unordered = nums.AsVeloParallel()
            .WithExecutionMode(ParallelExecutionMode.ForceParallelism)
            .Distinct()
            .ToArray();
        Assert.Equal(nums.Distinct().OrderBy(static x => x), unordered.OrderBy(static x => x));

        int[] ordered = nums.AsVeloParallel()
            .WithExecutionMode(ParallelExecutionMode.ForceParallelism)
            .AsOrdered()
            .Distinct()
            .ToArray();
        Assert.Equal(nums.Distinct().ToArray(), ordered);

        string?[] strings = ["a", "A", null, "b", "B", null, "c"];
        string?[] cmpOrdered = strings.AsVeloParallel().AsOrdered().Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
        string?[] expectedStrings = ["a", null, "b", "c"];
        Assert.Equal(expectedStrings, cmpOrdered);
    }

    [Fact]
    public void Union_AllFourOverloads_MatchPlinq()
    {
        int[] a = Enumerable.Range(0, 1500).Select(static i => i % 300).ToArray();
        int[] b = Enumerable.Range(150, 1500).Select(static i => i % 400).ToArray();

        int[] u1 = a.AsVeloParallel().Union(b.AsVeloParallel()).ToArray();
        Assert.Equal(a.Union(b).OrderBy(static x => x), u1.OrderBy(static x => x));

        int[] u2 = a.AsVeloParallel().AsOrdered().Union(b.AsVeloParallel().AsOrdered(), EqualityComparer<int>.Default).ToArray();
        Assert.Equal(a.Union(b).ToArray(), u2);

        int[] u3 = a.AsVeloParallel().AsOrdered().Union((IEnumerable<int>)b).ToArray();
        Assert.Equal(a.Union(b).ToArray(), u3);

        string[] s1 = ["a", "b"];
        string[] s2 = ["A", "c"];
        string[] u4 = s1.AsVeloParallel().AsOrdered().Union((IEnumerable<string>)s2, StringComparer.OrdinalIgnoreCase).ToArray();
        Assert.Equal(["a", "b", "c"], u4);
    }

    [Fact]
    public void Intersect_AllFourOverloads_MatchPlinq()
    {
        int[] a = Enumerable.Range(0, 2000).Select(static i => i % 500).ToArray();
        int[] b = Enumerable.Range(250, 1000).ToArray();

        int[] i1 = a.AsVeloParallel().Intersect(b.AsVeloParallel()).ToArray();
        Assert.Equal(a.Intersect(b).OrderBy(static x => x), i1.OrderBy(static x => x));

        int[] i2 = a.AsVeloParallel().AsOrdered().Intersect(b.AsVeloParallel().AsOrdered(), EqualityComparer<int>.Default).ToArray();
        Assert.Equal(a.Intersect(b).ToArray(), i2);

        int[] i3 = a.AsVeloParallel().AsOrdered().Intersect((IEnumerable<int>)b).ToArray();
        Assert.Equal(a.Intersect(b).ToArray(), i3);

        string[] s1 = ["A", "b", "c"];
        string[] s2 = ["a", "C"];
        string[] i4 = s1.AsVeloParallel().AsOrdered().Intersect((IEnumerable<string>)s2, StringComparer.OrdinalIgnoreCase).ToArray();
        Assert.Equal(["A", "c"], i4);
    }

    [Fact]
    public void Except_AllFourOverloads_MatchPlinq()
    {
        int[] a = Enumerable.Range(0, 2000).Select(static i => i % 500).ToArray();
        int[] b = Enumerable.Range(0, 250).ToArray();

        int[] e1 = a.AsVeloParallel().Except(b.AsVeloParallel()).ToArray();
        Assert.Equal(a.Except(b).OrderBy(static x => x), e1.OrderBy(static x => x));

        int[] e2 = a.AsVeloParallel().AsOrdered().Except(b.AsVeloParallel().AsOrdered(), EqualityComparer<int>.Default).ToArray();
        Assert.Equal(a.Except(b).ToArray(), e2);

        int[] e3 = a.AsVeloParallel().AsOrdered().Except((IEnumerable<int>)b).ToArray();
        Assert.Equal(a.Except(b).ToArray(), e3);

        string[] s1 = ["A", "b", "c"];
        string[] s2 = ["a", "C"];
        string[] e4 = s1.AsVeloParallel().AsOrdered().Except((IEnumerable<string>)s2, StringComparer.OrdinalIgnoreCase).ToArray();
        Assert.Equal(["b"], e4);
    }

    [Fact]
    public void OrderBy_OrderByDescending_ThenBy_ThenByDescending_AllEightOverloads_AreStableAndMatchLinq()
    {
        var rng = new Random(42);
        (int Id, int Group, string Key, int Score)[] items = Enumerable.Range(0, 4000)
            .Select(i => (Id: i, Group: rng.Next(0, 20), Key: $"k{rng.Next(0, 15)}", Score: rng.Next(0, 100)))
            .ToArray();

        (int Id, int Group, string Key, int Score)[] expected = items
            .OrderBy(static x => x.Group)
            .ThenByDescending(static x => x.Key, StringComparer.Ordinal)
            .ThenBy(static x => x.Score)
            .ThenByDescending(static x => x.Id)
            .ToArray();

        (int Id, int Group, string Key, int Score)[] actual = items.AsVeloParallel()
            .WithExecutionMode(ParallelExecutionMode.ForceParallelism)
            .OrderBy(static x => x.Group)
            .ThenByDescending(static x => x.Key, StringComparer.Ordinal)
            .ThenBy(static x => x.Score)
            .ThenByDescending(static x => x.Id)
            .ToArray();

        Assert.Equal(expected, actual);

        (int Id, int Group, string Key, int Score)[] expected2 = items
            .OrderByDescending(static x => x.Key, StringComparer.OrdinalIgnoreCase)
            .ThenBy(static x => x.Score, Comparer<int>.Default)
            .ToArray();

        (int Id, int Group, string Key, int Score)[] actual2 = items.AsVeloParallel()
            .OrderByDescending(static x => x.Key, StringComparer.OrdinalIgnoreCase)
            .ThenBy(static x => x.Score, Comparer<int>.Default)
            .ToArray();

        Assert.Equal(expected2, actual2);

        (int Id, int Group, string Key, int Score)[] actualDesc = items.AsVeloParallel()
            .OrderBy(static x => x.Group, Comparer<int>.Default)
            .ThenByDescending(static x => x.Score)
            .ToArray();

        Assert.Equal(
            items.OrderBy(static x => x.Group, Comparer<int>.Default).ThenByDescending(static x => x.Score).ToArray(),
            actualDesc);

        (int Id, int Group, string Key, int Score)[] actualOrderDesc = items.AsVeloParallel().OrderByDescending(static x => x.Score).ToArray();
        Assert.Equal(items.OrderByDescending(static x => x.Score).ToArray(), actualOrderDesc);
    }
}
