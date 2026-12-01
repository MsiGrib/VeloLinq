using VeloLinq.Extensions;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Operators;
using VeloLinq.Structures.Sources;

namespace VeloLinq.Tests.Operators;

public class LatestLinqOperatorsTests
{
    private sealed record Entry(string? Key, int Value);
    private sealed record NonNullEntry(string Key, int Value);

    [Fact]
    public void CountBy_MatchesSystemLinqAndPreservesFirstKeyOrder()
    {
        // Keep this parity case non-null: System.Linq.CountBy rejects null dictionary keys.
        // VeloLinq's additional null-key behavior is covered in CountBy_GroupsNullKeys.
        string[] values = ["a", "b", "A", "a"];

        KeyValuePair<string, int>[] expected = values.CountBy(static value => value, StringComparer.OrdinalIgnoreCase).ToArray();
        KeyValuePair<string, int>[] actual = values.AsVelo().CountBy(static value => value, StringComparer.OrdinalIgnoreCase).ToArray();

        Assert.Equal(expected, actual);
        Assert.Equal(new KeyValuePair<string, int>("a", 3), actual[0]);
        Assert.Equal(new KeyValuePair<string, int>("b", 1), actual[1]);
        Assert.Empty(Array.Empty<int>().AsVelo().CountBy(static value => value).ToArray());
    }

    [Fact]
    public void AggregateBy_MatchesBothSeedOverloadsAndCallsSeedOncePerKey()
    {
        NonNullEntry[] values =
        [
            new("a", 2),
            new("b", 5),
            new("a", 3),
            new("A", 7),
            new("c", 11)
        ];

        KeyValuePair<string, int>[] expectedConstant = values.AggregateBy(static item => item.Key, 0,
            static (sum, item) => sum + item.Value, StringComparer.OrdinalIgnoreCase).ToArray();
        KeyValuePair<string, int>[] actualConstant = values.AsVelo().AggregateBy(static item => item.Key, 0,
            static (sum, item) => sum + item.Value, StringComparer.OrdinalIgnoreCase).ToArray();
        Assert.Equal(expectedConstant, actualConstant);

        int seedCalls = 0;
        KeyValuePair<string, int>[] expectedFactory = values.AggregateBy(static item => item.Key,
            key => { seedCalls++; return key.Length; },
            static (sum, item) => sum + item.Value,
            StringComparer.OrdinalIgnoreCase).ToArray();
        Assert.Equal(3, seedCalls);

        seedCalls = 0;
        KeyValuePair<string, int>[] actualFactory = values.AsVelo().AggregateBy(static item => item.Key,
            key => { seedCalls++; return key.Length; },
            static (sum, item) => sum + item.Value,
            StringComparer.OrdinalIgnoreCase).ToArray();
        Assert.Equal(expectedFactory, actualFactory);
        Assert.Equal(3, seedCalls);
    }

    [Fact]
    public void CountBy_GroupsNullKeys()
    {
        string?[] values = [null, "a", null, "A"];

        KeyValuePair<string?, int>[] actual = values.AsVelo()
            .CountBy(static value => value, StringComparer.OrdinalIgnoreCase)
            .ToArray();

        Assert.Equal(2, actual.Length);
        Assert.Equal(new KeyValuePair<string?, int>(null, 2), actual[0]);
        Assert.Equal(new KeyValuePair<string?, int>("a", 2), actual[1]);
    }

    [Fact]
    public void AggregateBy_GroupsNullKeys()
    {
        Entry[] values = [new(null, 4), new("a", 2), new(null, 7)];

        KeyValuePair<string?, int>[] actual = values.AsVelo()
            .AggregateBy(static item => item.Key, 0,
                static (sum, item) => sum + item.Value)
            .ToArray();

        Assert.Equal(2, actual.Length);
        Assert.Equal(new KeyValuePair<string?, int>(null, 11), actual[0]);
        Assert.Equal(new KeyValuePair<string?, int>("a", 2), actual[1]);
    }

    [Fact]
    public void TakeRange_MatchesSystemLinqForStartAndEndIndexes()
    {
        int[] values = [.. Enumerable.Range(0, 12)];

        // Use a conventional array initializer: inside a C# collection expression,
        // a leading range such as ..4 can be parsed as a spread element.
        var ranges = new Range[]
        {
            2..7,
            ..4,
            5..,
            2..^2,
            ^5..^1,
            ^4..,
            ^0..^0,
            ^7..^9,
            20..30,
            10..^20
        };

        foreach (Range range in ranges)
        {
            Assert.Equal(
                values.Take(range),
                values.AsVelo().Take(range).ToArray());
        }

        Assert.Empty(
            Array.Empty<int>().AsVelo().Take(^0..^0).ToArray());
    }

    [Fact]
    public void ZipThree_MatchesSystemLinqAndStopsAtShortestSequence()
    {
        int[] first = [1, 2, 3, 4];
        string[] second = ["a", "b", "c"];
        char[] third = ['x', 'y'];

        // System LINQ: Zip для трёх последовательностей возвращает кортежи.
        (int First, string Second, char Third)[] expectedTuple = first.Zip(second, third).ToArray();

        // VeloLinq: Zip для трёх VeloSequence.
        (int First, string Second, char Third)[] actualTuple = first.AsVelo()
            .Zip(second.AsVelo(), third.AsVelo())
            .ToArray();

        Assert.Equal(expectedTuple, actualTuple);

        static string ResultSelector(int a, string b, char c) => $"{a}:{b}:{c}";

        // System LINQ: применяем selector через Select после Zip.
        string[] expectedSelected = first
            .Zip(second, third)
            .Select(x => ResultSelector(x.First, x.Second, x.Third))
            .ToArray();

        // VeloLinq: явно задаём generic-параметры для трёх VeloSequence.
        string[] actualSelected = VeloExtensions.Zip<
            int, string, char, string,
            ArraySource<int>, ArrayEnumerator<int>,
            ArraySource<string>, ArrayEnumerator<string>,
            ArraySource<char>, ArrayEnumerator<char>>(
                first.AsVelo(),
                second.AsVelo(),
                third.AsVelo(),
                ResultSelector)
            .ToArray();

        Assert.Equal(expectedSelected, actualSelected);

        // Проверяем перегрузку с обычными IEnumerable.
        IEnumerable<string> secondEnumerable = second;
        IEnumerable<char> thirdEnumerable = third;

        (int First, string Second, char Third)[] actualEnumerableTuple = first.AsVelo()
            .Zip(secondEnumerable, thirdEnumerable)
            .ToArray();

        Assert.Equal(expectedTuple, actualEnumerableTuple);

        string[] actualEnumerableSelected = first.AsVelo()
            .Zip(secondEnumerable, thirdEnumerable, ResultSelector)
            .ToArray();

        Assert.Equal(expectedSelected, actualEnumerableSelected);
    }

    [Fact]
    public void LeftJoinAndRightJoin_MatchSystemLinqIncludingNullKeys()
    {
        Entry[] outer =
        [
            new("a", 1),
            new("missing", 2),
            new(null, 3),
            new("a", 4)
        ];
        Entry[] inner =
        [
            new("a", 10),
            new("a", 11),
            new("b", 12),
            new(null, 13)
        ];

        (int? Outer, int? Inner)[] expectedLeft = outer.LeftJoin(inner, static x => x.Key, static y => y.Key,
            static (x, y) => (Outer: x?.Value, Inner: y?.Value)).ToArray();
        (int? Outer, int? Inner)[] actualLeft = outer.AsVelo().LeftJoin(inner, static x => x.Key, static y => y.Key,
            static (x, y) => (Outer: (int?)x?.Value, Inner: (int?)y?.Value)).ToArray();
        Assert.Equal(expectedLeft, actualLeft);
        (int? Outer, int? Inner)[] actualLeftFromVeloInner = outer.AsVelo().LeftJoin(inner.AsVelo(),
            static x => x.Key, static y => y.Key,
            static (x, y) => (Outer: (int?)x?.Value, Inner: (int?)y?.Value)).ToArray();
        Assert.Equal(expectedLeft, actualLeftFromVeloInner);

        (int? Outer, int? Inner)[] expectedRight = outer.RightJoin(inner, static x => x.Key, static y => y.Key,
            static (x, y) => (Outer: x?.Value, Inner: y?.Value)).ToArray();
        (int? Outer, int? Inner)[] actualRight = outer.AsVelo().RightJoin(inner, static x => x.Key, static y => y.Key,
            static (x, y) => (Outer: (int?)x?.Value, Inner: (int?)y?.Value)).ToArray();
        Assert.Equal(expectedRight, actualRight);
        (int? Outer, int? Inner)[] actualRightFromVeloInner = outer.AsVelo().RightJoin(inner.AsVelo(),
            static x => x.Key, static y => y.Key,
            static (x, y) => (Outer: (int?)x?.Value, Inner: (int?)y?.Value)).ToArray();
        Assert.Equal(expectedRight, actualRightFromVeloInner);

        // .NET 11 tuple-returning outer-join overloads.
        (Entry Outer, Entry? Inner)[] expectedLeftPairs = outer.LeftJoin(inner, static x => x.Key, static y => y.Key).ToArray();
        (Entry Outer, Entry? Inner)[] actualLeftPairs = outer.AsVelo().LeftJoin(inner, static x => x.Key, static y => y.Key).ToArray();
        Assert.Equal(expectedLeftPairs, actualLeftPairs);
        (Entry Outer, Entry? Inner)[] actualLeftPairsFromVeloInner = outer.AsVelo()
            .LeftJoin(inner.AsVelo(), static x => x.Key, static y => y.Key).ToArray();
        Assert.Equal(expectedLeftPairs, actualLeftPairsFromVeloInner);

        (Entry? Outer, Entry Inner)[] expectedRightPairs = outer.RightJoin(inner, static x => x.Key, static y => y.Key).ToArray();
        (Entry? Outer, Entry Inner)[] actualRightPairs = outer.AsVelo().RightJoin(inner, static x => x.Key, static y => y.Key).ToArray();
        Assert.Equal(expectedRightPairs, actualRightPairs);
        (Entry? Outer, Entry Inner)[] actualRightPairsFromVeloInner = outer.AsVelo()
            .RightJoin(inner.AsVelo(), static x => x.Key, static y => y.Key).ToArray();
        Assert.Equal(expectedRightPairs, actualRightPairsFromVeloInner);
    }

    [Fact]
    public void FullJoin_MatchesSystemLinqAndEmitsUnmatchedNullKeyRows()
    {
        Entry[] outer = [new("a", 1), new("missing", 2), new(null, 3), new("a", 4)];
        Entry[] inner = [new("a", 10), new("a", 11), new("b", 12), new(null, 13)];

        (int? Outer, int? Inner)[] expected = outer.FullJoin(inner, static x => x.Key, static y => y.Key,
            static (x, y) => (Outer: x?.Value, Inner: y?.Value)).ToArray();
        (int? Outer, int? Inner)[] actual = outer.AsVelo().FullJoin(inner, static x => x.Key, static y => y.Key,
            static (x, y) => (Outer: (int?)x?.Value, Inner: (int?)y?.Value)).ToArray();

        Assert.Equal(expected, actual);
        (int? Outer, int? Inner)[] actualFromVeloInner = outer.AsVelo().FullJoin(inner.AsVelo(),
            static x => x.Key, static y => y.Key,
            static (x, y) => (Outer: (int?)x?.Value, Inner: (int?)y?.Value)).ToArray();
        Assert.Equal(expected, actualFromVeloInner);

        (Entry? Outer, Entry? Inner)[] expectedPairs = outer.FullJoin(inner, static x => x.Key, static y => y.Key).ToArray();
        (Entry? Outer, Entry? Inner)[] actualPairs = outer.AsVelo().FullJoin(inner, static x => x.Key, static y => y.Key).ToArray();
        Assert.Equal(expectedPairs, actualPairs);
        (Entry? Outer, Entry? Inner)[] actualPairsFromVeloInner = outer.AsVelo()
            .FullJoin(inner.AsVelo(), static x => x.Key, static y => y.Key).ToArray();
        Assert.Equal(expectedPairs, actualPairsFromVeloInner);
    }

    [Fact]
    public void IndexShuffleAndNumericFactories_MatchSystemLinqSemantics()
    {
        int[] values = [4, 7, 9, 12];
        Assert.Equal(values.Index(), values.AsVelo().Index().ToArray());

        int[] shuffled = values.AsVelo().Shuffle().ToArray();
        Assert.Equal(values.Order(), shuffled.Order());

        Assert.Equal([1, 3, 5, 7], VeloExtensions.Sequence(1, 7, 2).ToArray());
        Assert.Equal([5, 3, 1, -1], VeloExtensions.Sequence(5, -1, -2).ToArray());
        Assert.Equal([2], VeloExtensions.Sequence(2, 2, 0).ToArray());
        Assert.Throws<ArgumentOutOfRangeException>(() => VeloExtensions.Sequence(1, 5, -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => VeloExtensions.Sequence(1, 5, 0));

        Assert.Equal([10, 7, 4, 1, -2], VeloExtensions.InfiniteSequence(10, -3).Take(5).ToArray());
    }

    [Fact]
    public void TakeRange_UsesUnknownLengthEnumerableAndClampsOutOfRangeIndexes()
    {
        static IEnumerable<int> Values()
        {
            for (int i = 0; i < 9; i++)
                yield return i;
        }

        int[] values = [.. Values()];

        var ranges = new Range[]
        {
            ..^2,
            ^6..^2,
            ^20..^10,
            3..^20,
            ^4..3,
            20..^0
        };

        foreach (Range range in ranges)
        {
            Assert.Equal(
                values.Take(range),
                Values().AsVelo().Take(range).ToArray());
        }
    }

    [Fact]
    public void OuterJoinCounts_DoNotInvokeResultSelectorWhenOneSideIsKnownEmpty()
    {
        static IEnumerable<int> OuterValues()
        {
            yield return 1;
            yield return 2;
            yield return 3;
        }

        int leftSelectorCalls = 0;
        VeloSequence<int, OuterJoinSource<int, int, int, int, EnumerableSource<int>, EnumerableEnumerator<int>, ArraySource<int>, ArrayEnumerator<int>>, OuterJoinEnumerator<int, int, int, int, EnumerableEnumerator<int>, ArraySource<int>, ArrayEnumerator<int>>> left = OuterValues().AsVelo().LeftJoin(
            Array.Empty<int>().AsVelo(),
            static value => value,
            static value => value,
            (outer, inner) => { leftSelectorCalls++; return outer + inner; });

        Assert.Equal(3, left.Count());
        Assert.Equal(0, leftSelectorCalls);

        int fullSelectorCalls = 0;
        VeloSequence<int, FullJoinSource<int, int, int, int, EnumerableSource<int>, EnumerableEnumerator<int>, ArraySource<int>, ArrayEnumerator<int>>, FullJoinEnumerator<int, int, int, int, EnumerableEnumerator<int>, ArraySource<int>, ArrayEnumerator<int>>> full = OuterValues().AsVelo().FullJoin(
            Array.Empty<int>().AsVelo(),
            static value => value,
            static value => value,
            (outer, inner) => { fullSelectorCalls++; return outer + inner; });

        Assert.Equal(3, full.Count());
        Assert.Equal(0, fullSelectorCalls);
    }

}
