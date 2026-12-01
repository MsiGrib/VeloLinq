using VeloLinq.Extensions;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Operators;
using VeloLinq.Structures.Sources;

namespace VeloLinq.Tests.Operators;

public class GroupingAndOrderingTests
{
    private sealed record Entry(string? Category, int Score, int Id);

    [Fact]
    public void OrderByAndThenBy_AreStableAndMatchSystemLinq()
    {
        Entry[] values =
        [
            new("b", 10, 0),
            new("a", 10, 1),
            new("a", 20, 2),
            new("b", 20, 3),
            new("a", 20, 4),
            new("b", 10, 5)
        ];

        int[] comparableValues = [3, 1, 2, 1];

        Entry[] expected = values.OrderBy(static item => item.Category)
            .ThenByDescending(static item => item.Score)
            .ThenBy(static item => item.Id)
            .ToArray();
        Entry[] actual = values.AsVelo().OrderBy(static item => item.Category)
            .ThenByDescending(static item => item.Score)
            .ThenBy(static item => item.Id)
            .ToArray();

        Assert.Equal(expected, actual);
        Assert.Equal(values.OrderByDescending(static item => item.Id), values.AsVelo().OrderByDescending(static item => item.Id).ToArray());
        Assert.Equal(
            comparableValues.Order().ToArray(),
            comparableValues.AsVelo().Order().ToArray());

        Assert.Equal(
            comparableValues.OrderDescending().ToArray(),
            comparableValues.AsVelo().OrderDescending().ToArray());
        Assert.Equal(values, values.AsVelo().OrderBy(static _ => 0).ToArray());

        int primaryCalls = 0;
        int secondaryCalls = 0;
        _ = values.AsVelo()
            .OrderBy(item => { primaryCalls++; return item.Category; })
            .ThenBy(item => { secondaryCalls++; return item.Id; })
            .ToArray();
        Assert.Equal(values.Length, primaryCalls);
        Assert.Equal(values.Length, secondaryCalls);
    }

    [Fact]
    public void GroupByAndToLookup_MatchSystemLinqIncludingNullKeys()
    {
        string?[] values = ["a", null, "b", "aa", null, "bb", "a"];

        (char? Key, string?[] Items)[] expected = values.GroupBy(static value => value?[0]).Select(static group => (group.Key, Items: group.ToArray())).ToArray();
        (char? Key, string?[] Items)[] actual = values.AsVelo().GroupBy(static value => value?[0]).Select(static group => (group.Key, Items: group.ToArray())).ToArray();
        Assert.Equal(expected.Length, actual.Length);
        for (int i = 0; i < expected.Length; i++)
        {
            Assert.Equal(expected[i].Key, actual[i].Key);
            Assert.Equal(expected[i].Items, actual[i].Items);
        }

        (char? key, int Count)[] expectedResultGroups = values.GroupBy(static value => value?[0], static (key, group) => (key, Count: group.Count())).ToArray();
        (char? key, int Count)[] actualResultGroups = values.AsVelo().GroupBy(static value => value?[0], static (key, group) => (key, Count: group.Count())).ToArray();
        Assert.Equal(expectedResultGroups, actualResultGroups);

        (char? key, int Sum)[] expectedElementGroups = values.GroupBy(static value => value?[0], static value => value?.Length ?? 0,
            static (key, group) => (key, Sum: group.Sum())).ToArray();
        (char? key, int Sum)[] actualElementGroups = values.AsVelo().GroupBy(static value => value?[0], static value => value?.Length ?? 0,
            static (key, group) => (key, Sum: group.Sum())).ToArray();
        Assert.Equal(expectedElementGroups, actualElementGroups);

        ILookup<char?, string?> systemLookup = values.ToLookup(static value => value?[0]);
        ILookup<char?, string?> veloLookup = values.AsVelo().ToLookup(static value => value?[0]);
        Assert.Equal(systemLookup.Count, veloLookup.Count);
        Assert.Equal(systemLookup[null], veloLookup[null]);
        Assert.Equal(systemLookup['a'], veloLookup['a']);
        Assert.Equal(systemLookup['b'], veloLookup['b']);
        Assert.True(veloLookup.Contains(null));
    }

    [Fact]
    public void JoinAndGroupJoin_MatchSystemLinq()
    {
        Entry[] outer =
        [
            new("a", 1, 1),
            new("b", 2, 2),
            new("c", 3, 3),
            new(null, 4, 4)
        ];
        Entry[] inner =
        [
            new("a", 10, 10),
            new("a", 11, 11),
            new("b", 12, 12),
            new(null, 13, 13)
        ];

        (int, int)[] expectedJoin = outer.Join(inner, static x => x.Category, static y => y.Category,
            static (x, y) => (x.Id, y.Id)).ToArray();
        (int, int)[] actualJoin = outer.AsVelo().Join(inner, static x => x.Category, static y => y.Category,
            static (x, y) => (x.Id, y.Id)).ToArray();
        Assert.Equal(expectedJoin, actualJoin);

        // .NET 11 tuple-returning Join overload (without an explicit result selector).
        (Entry Outer, Entry Inner)[] expectedJoinPairs = outer.Join(inner, static x => x.Category, static y => y.Category).ToArray();
        (Entry Outer, Entry Inner)[] actualJoinPairs = outer.AsVelo().Join(inner, static x => x.Category, static y => y.Category).ToArray();
        Assert.Equal(expectedJoinPairs, actualJoinPairs);
        (Entry Outer, Entry Inner)[] actualJoinPairsFromVeloInner = outer.AsVelo()
            .Join(inner.AsVelo(), static x => x.Category, static y => y.Category).ToArray();
        Assert.Equal(expectedJoinPairs, actualJoinPairsFromVeloInner);

        // .NET 11 GroupJoin overload without a result selector returns IGrouping<TOuter,TInner>.
        // Its Key is the complete outer element (not the join key).
        IGrouping<Entry, Entry>[] expectedGroupJoinPairs = outer.GroupJoin(inner, static x => x.Category, static y => y.Category).ToArray();
        IGrouping<Entry, Entry>[] actualGroupJoinPairs = outer.AsVelo().GroupJoin(inner, static x => x.Category, static y => y.Category).ToArray();
        Assert.Equal(expectedGroupJoinPairs.Length, actualGroupJoinPairs.Length);
        for (int i = 0; i < expectedGroupJoinPairs.Length; i++)
        {
            Assert.Equal(expectedGroupJoinPairs[i].Key, actualGroupJoinPairs[i].Key);
            Assert.Equal(expectedGroupJoinPairs[i].ToArray(), actualGroupJoinPairs[i].ToArray());
        }

        IGrouping<Entry, Entry>[] actualGroupJoinPairsFromVeloInner = outer.AsVelo()
            .GroupJoin(inner.AsVelo(), static x => x.Category, static y => y.Category).ToArray();
        Assert.Equal(expectedGroupJoinPairs.Length, actualGroupJoinPairsFromVeloInner.Length);
        for (int i = 0; i < expectedGroupJoinPairs.Length; i++)
        {
            Assert.Equal(expectedGroupJoinPairs[i].Key, actualGroupJoinPairsFromVeloInner[i].Key);
            Assert.Equal(expectedGroupJoinPairs[i].ToArray(), actualGroupJoinPairsFromVeloInner[i].ToArray());
        }

        (int Id, int[] Ids)[] expectedGroupJoin = outer.GroupJoin(inner, static x => x.Category, static y => y.Category,
            static (x, group) => (x.Id, Ids: group.Select(static item => item.Id).ToArray())).ToArray();
        (int Id, int[] Ids)[] actualGroupJoin = outer.AsVelo().GroupJoin(inner, static x => x.Category, static y => y.Category,
            static (x, group) => (x.Id, Ids: group.Select(static item => item.Id).ToArray())).ToArray();
        Assert.Equal(expectedGroupJoin.Length, actualGroupJoin.Length);
        for (int i = 0; i < expectedGroupJoin.Length; i++)
        {
            Assert.Equal(expectedGroupJoin[i].Id, actualGroupJoin[i].Id);
            Assert.Equal(expectedGroupJoin[i].Ids, actualGroupJoin[i].Ids);
        }

        (int Id, int[] Ids)[] actualGroupJoinFromVeloInner = outer.AsVelo().GroupJoin(inner.AsVelo(),
            static x => x.Category, static y => y.Category,
            static (x, group) => (x.Id, Ids: group.Select(static item => item.Id).ToArray())).ToArray();
        Assert.Equal(expectedGroupJoin.Length, actualGroupJoinFromVeloInner.Length);
        for (int i = 0; i < expectedGroupJoin.Length; i++)
        {
            Assert.Equal(expectedGroupJoin[i].Id, actualGroupJoinFromVeloInner[i].Id);
            Assert.Equal(expectedGroupJoin[i].Ids, actualGroupJoinFromVeloInner[i].Ids);
        }

        Assert.Empty(Array.Empty<int>().AsVelo().Join([1, 2], static x => x, static y => y, static (x, y) => x).ToArray());
    }

    [Fact]
    public void JoinDoesNotEnumerateInnerWhenOuterIsEmpty()
    {
        int enumerations = 0;
        IEnumerable<int> Inner()
        {
            enumerations++;
            yield return 1;
        }

        int[] joined = Array.Empty<int>().AsVelo()
            .Join(Inner(), static value => value, static value => value, static (left, right) => left)
            .ToArray();

        Assert.Empty(joined);
        Assert.Equal(0, enumerations);
    }
    [Fact]
    public void NonGenericEnumerable_AsVeloSupportsCastAndOfType()
    {
        System.Collections.ArrayList values = [1, "skip", 2, null, 3];

        Assert.Equal(System.Linq.Enumerable.OfType<int>(values), values.AsVelo().OfType<int>().ToArray());
        Assert.Equal(System.Linq.Enumerable.Cast<int>(values).Take(1), values.AsVelo().Cast<int>().Take(1).ToArray());
        Assert.Throws<InvalidCastException>(() => values.AsVelo().Cast<int>().ToArray());
        Assert.Throws<ArgumentNullException>(() => VeloExtensions.AsVelo((System.Collections.IEnumerable)null!));
    }

    [Fact]
    public void CountOnOrderByAndGroupByResult_DoesNotInvokeResultSelectors()
    {
        static IEnumerable<int> Values()
        {
            yield return 3;
            yield return 1;
            yield return 2;
            yield return 1;
        }

        int orderKeyCalls = 0;
        int groupResultCalls = 0;

        VeloSequence<int, OrderedSource<int, EnumerableSource<int>, EnumerableEnumerator<int>, OrderByComparer<int, int>>, OrderedEnumerator<int, EnumerableSource<int>, EnumerableEnumerator<int>, OrderByComparer<int, int>>> ordered = Values().AsVelo().OrderBy(value =>
        {
            orderKeyCalls++;
            return value;
        });

        Assert.Equal(4, ordered.Count());
        Assert.Equal(0, orderKeyCalls);

        VeloSequence<(int key, int Count), GroupByResultSource<int, int, int, (int key, int Count), EnumerableSource<int>, EnumerableEnumerator<int>>, GroupByResultEnumerator<int, int, int, (int key, int Count), EnumerableEnumerator<int>>> grouped = Values().AsVelo().GroupBy(
            static value => value % 2,
            (key, group) =>
            {
                groupResultCalls++;
                return (key, Count: group.Count());
            });

        Assert.Equal(2, grouped.Count());
        Assert.Equal(0, groupResultCalls);
    }

}
