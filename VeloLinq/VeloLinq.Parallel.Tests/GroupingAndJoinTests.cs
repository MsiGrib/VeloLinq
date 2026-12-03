using VeloLinq.Extensions;

namespace VeloLinq.Parallel.Tests;

public sealed class GroupingAndJoinTests
{
    [Fact]
    public void GroupBy_AllEightOverloads_IncludingNullKeys_MatchPlinq()
    {
        string?[] data = [null, "apple", "Apricot", "banana", "Blueberry", null, "cherry"];

        // 1. GroupBy(keySelector)
        (char? Key, string?[] Items)[] g1 = data.AsVeloParallel().AsOrdered()
            .GroupBy(static s => s?[0])
            .Select(static g => (g.Key, Items: g.ToArray()))
            .ToArray();
        Assert.Equal(6, g1.Length);
        Assert.Null(g1[0].Key);
        string?[] expectedNullGroup = [null, null];
        Assert.Equal(expectedNullGroup, g1[0].Items);

        // 2. GroupBy(keySelector, comparer)
        (string Key, int Count)[] g2 = data.Where(static s => s is not null).ToArray()
            .AsVeloParallel().AsOrdered()
            .GroupBy(static s => s![..1], StringComparer.OrdinalIgnoreCase)
            .Select(static g => (Key: g.Key.ToLowerInvariant(), Count: g.Count()))
            .ToArray();
        Assert.Equal([("a", 2), ("b", 2), ("c", 1)], g2);

        // 3. GroupBy(keySelector, elementSelector)
        int[] nums = Enumerable.Range(1, 1000).ToArray();
        (int Key, int Sum)[] g3 = nums.AsVeloParallel()
            .GroupBy(static x => x % 5, static x => x * 2)
            .Select(static g => (g.Key, Sum: g.Sum()))
            .OrderBy(static x => x.Key)
            .ToArray();
        (int Key, int Sum)[] e3 = nums.GroupBy(static x => x % 5, static x => x * 2)
            .Select(static g => (g.Key, Sum: g.Sum()))
            .OrderBy(static x => x.Key)
            .ToArray();
        Assert.Equal(e3, g3);

        // 4. GroupBy(keySelector, elementSelector, comparer)
        (string Key, int TotalLen)[] g4 = data.Where(static s => s is not null).ToArray()
            .AsVeloParallel().AsOrdered()
            .GroupBy(static s => s![..1], static s => s!.Length, StringComparer.OrdinalIgnoreCase)
            .Select(static g => (Key: g.Key.ToUpperInvariant(), TotalLen: g.Sum()))
            .ToArray();
        Assert.Equal([("A", 12), ("B", 15), ("C", 6)], g4);

        // 5. GroupBy(keySelector, resultSelector)
        (int Key, int Count)[] g5 = nums.AsVeloParallel()
            .GroupBy(static x => x % 4, static (k, grp) => (Key: k, Count: grp.Count()))
            .OrderBy(static x => x.Key)
            .ToArray();
        Assert.Equal(
            nums.GroupBy(static x => x % 4, static (k, grp) => (Key: k, Count: grp.Count())).OrderBy(static x => x.Key).ToArray(),
            g5);

        // 6. GroupBy(keySelector, resultSelector, comparer)
        (string Key, int Count)[] g6 = data.Where(static s => s is not null).ToArray()
            .AsVeloParallel().AsOrdered()
            .GroupBy(static s => s![..1], static (k, grp) => (Key: k.ToLowerInvariant(), Count: grp.Count()), StringComparer.OrdinalIgnoreCase)
            .ToArray();
        Assert.Equal([("a", 2), ("b", 2), ("c", 1)], g6);

        // 7. GroupBy(keySelector, elementSelector, resultSelector)
        (int Key, int Sum)[] g7 = nums.AsVeloParallel()
            .GroupBy(static x => x % 3, static x => x * 10, static (k, grp) => (Key: k, Sum: grp.Sum()))
            .OrderBy(static x => x.Key)
            .ToArray();
        Assert.Equal(
            nums.GroupBy(static x => x % 3, static x => x * 10, static (k, grp) => (Key: k, Sum: grp.Sum())).OrderBy(static x => x.Key).ToArray(),
            g7);

        // 8. GroupBy(keySelector, elementSelector, resultSelector, comparer)
        (string Key, int Sum)[] g8 = data.Where(static s => s is not null).ToArray()
            .AsVeloParallel().AsOrdered()
            .GroupBy(
                static s => s![..1],
                static s => s!.Length,
                static (k, grp) => (Key: k.ToLowerInvariant(), Sum: grp.Sum()),
                StringComparer.OrdinalIgnoreCase)
            .ToArray();
        Assert.Equal([("a", 12), ("b", 15), ("c", 6)], g8);
    }

    [Fact]
    public void Join_AllFourOverloads_AndNullKeys_MatchPlinq()
    {
        (string? Key, int Val)[] outer = [("a", 1), ("B", 2), (null, 99), ("c", 3)];
        (string? Key, string Tag)[] inner = [("A", "x"), ("b", "y"), (null, "z"), ("a", "w")];

        string[] j1 = outer.AsVeloParallel().AsOrdered()
            .Join(inner.AsVeloParallel().AsOrdered(), static o => o.Key, static i => i.Key, static (o, i) => $"{o.Val}:{i.Tag}")
            .ToArray();
        Assert.Equal(["1:w"], j1);

        string[] j2 = outer.AsVeloParallel().AsOrdered()
            .Join(inner.AsVeloParallel().AsOrdered(), static o => o.Key, static i => i.Key,
                static (o, i) => $"{o.Val}:{i.Tag}", StringComparer.OrdinalIgnoreCase)
            .ToArray();
        Assert.Equal(["1:x", "1:w", "2:y"], j2);

        int[] j3 = Enumerable.Range(1, 1000).ToArray().AsVeloParallel()
            .Join((IEnumerable<int>)Enumerable.Range(500, 1000).ToArray(),
                static o => o, static i => i, static (o, i) => o + i)
            .OrderBy(static x => x)
            .ToArray();
        Assert.Equal(Enumerable.Range(500, 501).Select(static x => x * 2).ToArray(), j3);

        string[] j4 = outer.AsVeloParallel().AsOrdered()
            .Join((IEnumerable<(string? Key, string Tag)>)inner, static o => o.Key, static i => i.Key,
                static (o, i) => $"{o.Val}:{i.Tag}", StringComparer.OrdinalIgnoreCase)
            .ToArray();
        Assert.Equal(["1:x", "1:w", "2:y"], j4);
    }

    [Fact]
    public void GroupJoin_AllFourOverloads_MatchPlinq()
    {
        (string? Key, int Val)[] outer = [("a", 1), ("B", 2), (null, 99), ("d", 4)];
        (string? Key, string Tag)[] inner = [("A", "x"), ("b", "y"), (null, "z"), ("a", "w")];

        string[] gj1 = outer.AsVeloParallel().AsOrdered()
            .GroupJoin(inner.AsVeloParallel(), static o => o.Key, static i => i.Key,
                static (o, grp) => $"{o.Val}:{grp.Count()}")
            .ToArray();
        Assert.Equal(["1:1", "2:0", "99:0", "4:0"], gj1);

        string[] gj2 = outer.AsVeloParallel().AsOrdered()
            .GroupJoin(inner.AsVeloParallel(), static o => o.Key, static i => i.Key,
                static (o, grp) => $"{o.Val}:{string.Join(',', grp.Select(static x => x.Tag))}",
                StringComparer.OrdinalIgnoreCase)
            .ToArray();
        Assert.Equal(["1:x,w", "2:y", "99:", "4:"], gj2);

        string[] gj3 = outer.AsVeloParallel().AsOrdered()
            .GroupJoin((IEnumerable<(string? Key, string Tag)>)inner, static o => o.Key, static i => i.Key,
                static (o, grp) => $"{o.Val}:{grp.Count()}")
            .ToArray();
        Assert.Equal(["1:1", "2:0", "99:0", "4:0"], gj3);

        string[] gj4 = outer.AsVeloParallel().AsOrdered()
            .GroupJoin((IEnumerable<(string? Key, string Tag)>)inner, static o => o.Key, static i => i.Key,
                static (o, grp) => $"{o.Val}:{grp.Count()}", StringComparer.OrdinalIgnoreCase)
            .ToArray();
        Assert.Equal(["1:2", "2:1", "99:0", "4:0"], gj4);
    }

    [Fact]
    public void ToDictionaryAndToLookup_AllEightOverloads_MatchPlinq()
    {
        (string Key, int Value)[] items = [("a", 1), ("B", 2), ("c", 3)];
        (string Key, int Value)[] dups = [("a", 1), ("A", 2), ("b", 3)];

        var d1 = items.AsVeloParallel().ToDictionary(static x => x.Key);
        Assert.Equal(2, d1["B"].Value);

        var d2 = items.AsVeloParallel()
            .ToDictionary(static x => x.Key, StringComparer.OrdinalIgnoreCase);
        Assert.Equal(2, d2["b"].Value);

        var d3 = items.AsVeloParallel()
            .ToDictionary(static x => x.Key, static x => x.Value * 10);
        Assert.Equal(30, d3["c"]);

        var d4 = items.AsVeloParallel()
            .ToDictionary(static x => x.Key, static x => x.Value * 10, StringComparer.OrdinalIgnoreCase);
        Assert.Equal(20, d4["b"]);

        ILookup<string, (string Key, int Value)> l1 = dups.AsVeloParallel().ToLookup(static x => x.Key);
        Assert.Equal(3, l1.Count);

        ILookup<string, (string Key, int Value)> l2 = dups.AsVeloParallel()
            .ToLookup(static x => x.Key, StringComparer.OrdinalIgnoreCase);
        Assert.Equal(2, l2.Count);
        Assert.Equal(2, l2["a"].Count());

        ILookup<string, int> l3 = dups.AsVeloParallel()
            .ToLookup(static x => x.Key, static x => x.Value * 10);
        Assert.Equal([10], l3["a"]);

        ILookup<string, int> l4 = dups.AsVeloParallel()
            .ToLookup(static x => x.Key, static x => x.Value * 10, StringComparer.OrdinalIgnoreCase);
        Assert.Equal(30, l4["A"].Sum());
    }
}
