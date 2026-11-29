using VeloLinq.Extensions;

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

        var expected = values.GroupBy(static value => value?[0]).Select(static group => (group.Key, Items: group.ToArray())).ToArray();
        var actual = values.AsVelo().GroupBy(static value => value?[0]).Select(static group => (group.Key, Items: group.ToArray())).ToArray();
        Assert.Equal(expected.Length, actual.Length);
        for (int i = 0; i < expected.Length; i++)
        {
            Assert.Equal(expected[i].Key, actual[i].Key);
            Assert.Equal(expected[i].Items, actual[i].Items);
        }

        var expectedResultGroups = values.GroupBy(static value => value?[0], static (key, group) => (key, Count: group.Count())).ToArray();
        var actualResultGroups = values.AsVelo().GroupBy(static value => value?[0], static (key, group) => (key, Count: group.Count())).ToArray();
        Assert.Equal(expectedResultGroups, actualResultGroups);

        var expectedElementGroups = values.GroupBy(static value => value?[0], static value => value?.Length ?? 0,
            static (key, group) => (key, Sum: group.Sum())).ToArray();
        var actualElementGroups = values.AsVelo().GroupBy(static value => value?[0], static value => value?.Length ?? 0,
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

        var expectedJoin = outer.Join(inner, static x => x.Category, static y => y.Category,
            static (x, y) => (x.Id, y.Id)).ToArray();
        var actualJoin = outer.AsVelo().Join(inner, static x => x.Category, static y => y.Category,
            static (x, y) => (x.Id, y.Id)).ToArray();
        Assert.Equal(expectedJoin, actualJoin);

        var expectedGroupJoin = outer.GroupJoin(inner, static x => x.Category, static y => y.Category,
            static (x, group) => (x.Id, Ids: group.Select(static item => item.Id).ToArray())).ToArray();
        var actualGroupJoin = outer.AsVelo().GroupJoin(inner, static x => x.Category, static y => y.Category,
            static (x, group) => (x.Id, Ids: group.Select(static item => item.Id).ToArray())).ToArray();
        Assert.Equal(expectedGroupJoin.Length, actualGroupJoin.Length);
        for (int i = 0; i < expectedGroupJoin.Length; i++)
        {
            Assert.Equal(expectedGroupJoin[i].Id, actualGroupJoin[i].Id);
            Assert.Equal(expectedGroupJoin[i].Ids, actualGroupJoin[i].Ids);
        }

        Assert.Empty(Array.Empty<int>().AsVelo().Join(new[] { 1, 2 }, static x => x, static y => y, static (x, y) => x).ToArray());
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
    public void CountOnOrderByAndGroupByResult_DoesNotInvokeResultSelectors()
    {
        IEnumerable<int> Values()
        {
            yield return 3;
            yield return 1;
            yield return 2;
            yield return 1;
        }

        int orderKeyCalls = 0;
        int groupResultCalls = 0;

        var ordered = Values().AsVelo().OrderBy(value =>
        {
            orderKeyCalls++;
            return value;
        });

        Assert.Equal(4, ordered.Count());
        Assert.Equal(0, orderKeyCalls);

        var grouped = Values().AsVelo().GroupBy(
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
