using VeloLinq.Extensions;
using VeloLinq.Structures.Sources;

namespace VeloLinq.Tests.Operators;

public class LatestLinqOperatorsTests
{
    private sealed record Entry(string? Key, int Value);

    [Fact]
    public void CountBy_MatchesSystemLinqAndPreservesFirstKeyOrder()
    {
        // Keep this parity case non-null: System.Linq.CountBy rejects null dictionary keys.
        // VeloLinq's additional null-key behavior is covered in CountBy_GroupsNullKeys.
        string[] values = ["a", "b", "A", "a"];

        var expected = values.CountBy(static value => value, StringComparer.OrdinalIgnoreCase).ToArray();
        var actual = values.AsVelo().CountBy(static value => value, StringComparer.OrdinalIgnoreCase).ToArray();

        Assert.Equal(expected, actual);
        Assert.Equal(new KeyValuePair<string, int>("a", 3), actual[0]);
        Assert.Equal(new KeyValuePair<string, int>("b", 1), actual[1]);
        Assert.Empty(Array.Empty<int>().AsVelo().CountBy(static value => value).ToArray());
    }

    [Fact]
    public void AggregateBy_MatchesBothSeedOverloadsAndCallsSeedOncePerKey()
    {
        Entry[] values =
        [
            new("a", 2),
            new("b", 5),
            new("a", 3),
            new("A", 7),
            new("c", 11)
        ];

        var expectedConstant = values.AggregateBy(static item => item.Key, 0,
            static (sum, item) => sum + item.Value, StringComparer.OrdinalIgnoreCase).ToArray();
        var actualConstant = values.AsVelo().AggregateBy(static item => item.Key, 0,
            static (sum, item) => sum + item.Value, StringComparer.OrdinalIgnoreCase).ToArray();
        Assert.Equal(expectedConstant, actualConstant);

        int seedCalls = 0;
        var expectedFactory = values.AggregateBy(static item => item.Key,
            key => { seedCalls++; return key?.Length ?? -1; },
            static (sum, item) => sum + item.Value,
            StringComparer.OrdinalIgnoreCase).ToArray();
        Assert.Equal(3, seedCalls);

        seedCalls = 0;
        var actualFactory = values.AsVelo().AggregateBy(static item => item.Key,
            key => { seedCalls++; return key?.Length ?? -1; },
            static (sum, item) => sum + item.Value,
            StringComparer.OrdinalIgnoreCase).ToArray();
        Assert.Equal(expectedFactory, actualFactory);
        Assert.Equal(3, seedCalls);
    }

    [Fact]
    public void CountBy_GroupsNullKeys()
    {
        string?[] values = [null, "a", null, "A"];

        var actual = values.AsVelo()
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

        var actual = values.AsVelo()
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
            Assert.Equal(
                values.Take(range),
                values.AsVelo().Take(range).ToArray());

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
        var expectedTuple = first.Zip(second, third).ToArray();

        // VeloLinq: Zip для трёх VeloSequence.
        var actualTuple = first.AsVelo()
            .Zip(second.AsVelo(), third.AsVelo())
            .ToArray();

        Assert.Equal(expectedTuple, actualTuple);

        static string resultSelector(int a, string b, char c) => $"{a}:{b}:{c}";

        // System LINQ: применяем selector через Select после Zip.
        var expectedSelected = first
            .Zip(second, third)
            .Select(x => resultSelector(x.First, x.Second, x.Third))
            .ToArray();

        // VeloLinq: явно задаём generic-параметры для трёх VeloSequence.
        var actualSelected = VeloExtensions.Zip<
            int, string, char, string,
            ArraySource<int>, ArrayEnumerator<int>,
            ArraySource<string>, ArrayEnumerator<string>,
            ArraySource<char>, ArrayEnumerator<char>>(
                first.AsVelo(),
                second.AsVelo(),
                third.AsVelo(),
resultSelector)
            .ToArray();

        Assert.Equal(expectedSelected, actualSelected);

        // Проверяем перегрузку с обычными IEnumerable.
        IEnumerable<string> secondEnumerable = second;
        IEnumerable<char> thirdEnumerable = third;

        var actualEnumerableTuple = first.AsVelo()
            .Zip(secondEnumerable, thirdEnumerable)
            .ToArray();

        Assert.Equal(expectedTuple, actualEnumerableTuple);

        var actualEnumerableSelected = first.AsVelo()
            .Zip(secondEnumerable, thirdEnumerable, resultSelector)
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

        var expectedLeft = outer.LeftJoin(inner, static x => x.Key, static y => y.Key,
            static (x, y) => (Outer: x?.Value, Inner: y?.Value)).ToArray();
        var actualLeft = outer.AsVelo().LeftJoin(inner, static x => x.Key, static y => y.Key,
            static (x, y) => (Outer: (int?)x?.Value, Inner: (int?)y?.Value)).ToArray();
        Assert.Equal(expectedLeft, actualLeft);
        var actualLeftFromVeloInner = outer.AsVelo().LeftJoin(inner.AsVelo(),
            static x => x.Key, static y => y.Key,
            static (x, y) => (Outer: (int?)x?.Value, Inner: (int?)y?.Value)).ToArray();
        Assert.Equal(expectedLeft, actualLeftFromVeloInner);

        var expectedRight = outer.RightJoin(inner, static x => x.Key, static y => y.Key,
            static (x, y) => (Outer: x?.Value, Inner: y?.Value)).ToArray();
        var actualRight = outer.AsVelo().RightJoin(inner, static x => x.Key, static y => y.Key,
            static (x, y) => (Outer: (int?)x?.Value, Inner: (int?)y?.Value)).ToArray();
        Assert.Equal(expectedRight, actualRight);
        var actualRightFromVeloInner = outer.AsVelo().RightJoin(inner.AsVelo(),
            static x => x.Key, static y => y.Key,
            static (x, y) => (Outer: (int?)x?.Value, Inner: (int?)y?.Value)).ToArray();
        Assert.Equal(expectedRight, actualRightFromVeloInner);

        // .NET 11 tuple-returning outer-join overloads.
        var expectedLeftPairs = outer.LeftJoin(inner, static x => x.Key, static y => y.Key).ToArray();
        var actualLeftPairs = outer.AsVelo().LeftJoin(inner, static x => x.Key, static y => y.Key).ToArray();
        Assert.Equal(expectedLeftPairs, actualLeftPairs);
        var actualLeftPairsFromVeloInner = outer.AsVelo()
            .LeftJoin(inner.AsVelo(), static x => x.Key, static y => y.Key).ToArray();
        Assert.Equal(expectedLeftPairs, actualLeftPairsFromVeloInner);

        var expectedRightPairs = outer.RightJoin(inner, static x => x.Key, static y => y.Key).ToArray();
        var actualRightPairs = outer.AsVelo().RightJoin(inner, static x => x.Key, static y => y.Key).ToArray();
        Assert.Equal(expectedRightPairs, actualRightPairs);
        var actualRightPairsFromVeloInner = outer.AsVelo()
            .RightJoin(inner.AsVelo(), static x => x.Key, static y => y.Key).ToArray();
        Assert.Equal(expectedRightPairs, actualRightPairsFromVeloInner);
    }

    [Fact]
    public void FullJoin_MatchesSystemLinqAndEmitsUnmatchedNullKeyRows()
    {
        Entry[] outer = [new("a", 1), new("missing", 2), new(null, 3), new("a", 4)];
        Entry[] inner = [new("a", 10), new("a", 11), new("b", 12), new(null, 13)];

        var expected = outer.FullJoin(inner, static x => x.Key, static y => y.Key,
            static (x, y) => (Outer: x?.Value, Inner: y?.Value)).ToArray();
        var actual = outer.AsVelo().FullJoin(inner, static x => x.Key, static y => y.Key,
            static (x, y) => (Outer: (int?)x?.Value, Inner: (int?)y?.Value)).ToArray();

        Assert.Equal(expected, actual);
        var actualFromVeloInner = outer.AsVelo().FullJoin(inner.AsVelo(),
            static x => x.Key, static y => y.Key,
            static (x, y) => (Outer: (int?)x?.Value, Inner: (int?)y?.Value)).ToArray();
        Assert.Equal(expected, actualFromVeloInner);

        var expectedPairs = outer.FullJoin(inner, static x => x.Key, static y => y.Key).ToArray();
        var actualPairs = outer.AsVelo().FullJoin(inner, static x => x.Key, static y => y.Key).ToArray();
        Assert.Equal(expectedPairs, actualPairs);
        var actualPairsFromVeloInner = outer.AsVelo()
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
            Assert.Equal(
                values.Take(range),
                Values().AsVelo().Take(range).ToArray());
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
        var left = OuterValues().AsVelo().LeftJoin(
            Array.Empty<int>().AsVelo(),
            static value => value,
            static value => value,
            (outer, inner) => { leftSelectorCalls++; return outer + inner; });

        Assert.Equal(3, left.Count());
        Assert.Equal(0, leftSelectorCalls);

        int fullSelectorCalls = 0;
        var full = OuterValues().AsVelo().FullJoin(
            Array.Empty<int>().AsVelo(),
            static value => value,
            static value => value,
            (outer, inner) => { fullSelectorCalls++; return outer + inner; });

        Assert.Equal(3, full.Count());
        Assert.Equal(0, fullSelectorCalls);
    }

}
