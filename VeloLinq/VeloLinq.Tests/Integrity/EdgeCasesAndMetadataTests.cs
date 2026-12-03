using VeloLinq.Extensions;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Operators;
using VeloLinq.Structures.Sources;
using VeloLinq.Tests.Shared;

namespace VeloLinq.Tests.Integrity;

public sealed class EdgeCasesAndMetadataTests
{
    [Fact]
    public void SequenceInfo_InvariantsHoldAcrossComplexOperatorChains()
    {
        int[] data = Enumerable.Range(1, 50).ToArray();
        int[] second = Enumerable.Range(40, 20).ToArray();

        static void AssertInfo(SequenceInfo info, int actualCount)
        {
            if (info.ExactCount is int exact)
            {
                Assert.Equal(actualCount, exact);
            }

            if (info.UpperBound is int bound)
            {
                Assert.True(bound >= actualCount, $"UpperBound {bound} < actualCount {actualCount}");
            }

            if (info.IsKnownEmpty)
            {
                Assert.Equal(0, actualCount);
            }
        }

        VeloSequence<int, SelectSource<int, int, WhereSource<int, ArraySource<int>, ArrayEnumerator<int>, DelegatePredicate<int>>, WhereEnumerator<int, ArrayEnumerator<int>, DelegatePredicate<int>>, VeloSelector<int, int, DelegateSelector<int, int>>>, SelectEnumerator<int, int, WhereEnumerator<int, ArrayEnumerator<int>, DelegatePredicate<int>>, VeloSelector<int, int, DelegateSelector<int, int>>>> q1 = data.AsVelo().Where(static x => x % 2 == 0).Select(static x => x * 3);
        AssertInfo(q1.Info, q1.ToArray().Length);

        VeloSequence<int, PrependSource<int, AppendSource<int, TakeSource<int, SkipSource<int, ArraySource<int>, ArrayEnumerator<int>>, SkipEnumerator<int, ArrayEnumerator<int>>>, TakeEnumerator<int, SkipEnumerator<int, ArrayEnumerator<int>>>>, AppendEnumerator<int, TakeEnumerator<int, SkipEnumerator<int, ArrayEnumerator<int>>>>>, PrependEnumerator<int, AppendEnumerator<int, TakeEnumerator<int, SkipEnumerator<int, ArrayEnumerator<int>>>>>> q2 = data.AsVelo().Skip(10).Take(15).Append(99).Prepend(0);
        AssertInfo(q2.Info, q2.ToArray().Length);

        VeloSequence<int, ReverseSource<int, DistinctSource<int, ConcatSource<int, ArraySource<int>, ArrayEnumerator<int>, ArraySource<int>, ArrayEnumerator<int>>, ConcatEnumerator<int, ArrayEnumerator<int>, ArraySource<int>, ArrayEnumerator<int>>>, DistinctEnumerator<int, ConcatEnumerator<int, ArrayEnumerator<int>, ArraySource<int>, ArrayEnumerator<int>>>>, ReverseEnumerator<int, DistinctSource<int, ConcatSource<int, ArraySource<int>, ArrayEnumerator<int>, ArraySource<int>, ArrayEnumerator<int>>, ConcatEnumerator<int, ArrayEnumerator<int>, ArraySource<int>, ArrayEnumerator<int>>>, DistinctEnumerator<int, ConcatEnumerator<int, ArrayEnumerator<int>, ArraySource<int>, ArrayEnumerator<int>>>>> q3 = data.AsVelo().Concat(second.AsVelo()).Distinct().Reverse();
        AssertInfo(q3.Info, q3.ToArray().Length);

        VeloSequence<int[], ChunkSource<int, TakeRangeSource<int, ArraySource<int>, ArrayEnumerator<int>>, TakeRangeEnumerator<int, ArrayEnumerator<int>>>, ChunkEnumerator<int, TakeRangeEnumerator<int, ArrayEnumerator<int>>>> q4 = data.AsVelo().Take(5..^5).Chunk(7);
        AssertInfo(q4.Info, q4.ToArray().Length);

        VeloSequence<int, DefaultIfEmptySource<int, ArraySource<int>, ArrayEnumerator<int>>, DefaultIfEmptyEnumerator<int, ArrayEnumerator<int>>> q5 = Array.Empty<int>().AsVelo().DefaultIfEmpty(42);
        AssertInfo(q5.Info, q5.ToArray().Length);

        VeloSequence<(int First, int Second), ZipSource<int, int, (int First, int Second), ArraySource<int>, ArrayEnumerator<int>, ArraySource<int>, ArrayEnumerator<int>, ZipDelegateSelector<int, int, (int First, int Second)>>, ZipEnumerator<int, int, (int First, int Second), ArrayEnumerator<int>, ArrayEnumerator<int>, ZipDelegateSelector<int, int, (int First, int Second)>>> q6 = data.AsVelo().Zip(second.AsVelo());
        AssertInfo(q6.Info, q6.ToArray().Length);

        VeloSequence<int, DefaultIfEmptySource<int, WhereSource<int, ArraySource<int>, ArrayEnumerator<int>, DelegatePredicate<int>>, WhereEnumerator<int, ArrayEnumerator<int>, DelegatePredicate<int>>>, DefaultIfEmptyEnumerator<int, WhereEnumerator<int, ArrayEnumerator<int>, DelegatePredicate<int>>>> q7 = data.AsVelo().Where(static x => x > 1000).DefaultIfEmpty(1);
        AssertInfo(q7.Info, q7.ToArray().Length);
    }

    [Fact]
    public void ArrayPoolToArrayPath_DoesNotLeakStaleElementsForLargeFilteredSequences()
    {
        // Unknown ExactCount + UpperBound > 16 forces ArrayPool<T>.Shared growth & return.
        int[] numbers = Enumerable.Range(0, 1_500).ToArray();
        string[] expected = numbers.Where(static x => x % 3 == 0).Select(static x => $"item-{x}").ToArray();
        string[] actual = numbers.AsVelo().Where(static x => x % 3 == 0).Select(static x => $"item-{x}").ToArray();

        Assert.Equal(expected, actual);

        // Empty unknown-length filtered sequence
        string[] emptyActual = numbers.AsVelo().Where(static x => x < 0).Select(static x => $"item-{x}").ToArray();
        Assert.Empty(emptyActual);
    }

    [Fact]
    public void SpanEmptyAndChainedPipelines_MatchSystemLinq()
    {
        ReadOnlySpan<int> empty = [];
        VeloSpanSequence<int, SpanSource<int>, SpanEnumerator<int>> emptySeq = empty.AsVelo();

        Assert.Equal(0, emptySeq.Count());
        Assert.Equal(0L, emptySeq.LongCount());
        Assert.False(emptySeq.Any());
        Assert.False(emptySeq.Any(new IsEven()));
        Assert.True(emptySeq.All(new IsEven()));
        Assert.False(emptySeq.Contains(1));
        Assert.Equal(0, emptySeq.Sum());
        Assert.Equal(-1, emptySeq.FirstOrDefault(-1));
        Assert.Equal(-1, emptySeq.LastOrDefault(-1));
        Assert.Equal(-1, emptySeq.SingleOrDefault(-1));
        Assert.Equal(-1, emptySeq.ElementAtOrDefault(0, -1));
        Assert.Empty(emptySeq.ToArray());
        Assert.Empty(emptySeq.ToList());
        Assert.Empty(emptySeq.ToHashSet());
        Assert.Empty(emptySeq.ToDictionary(static x => x));

        Assert.Throws<InvalidOperationException>(() => ReadOnlySpan<int>.Empty.AsVelo().First());
        Assert.Throws<InvalidOperationException>(() => ReadOnlySpan<int>.Empty.AsVelo().Last());
        Assert.Throws<InvalidOperationException>(() => ReadOnlySpan<int>.Empty.AsVelo().Single());
        Assert.Throws<InvalidOperationException>(() => ReadOnlySpan<int>.Empty.AsVelo().Min());
        Assert.Throws<InvalidOperationException>(() => ReadOnlySpan<int>.Empty.AsVelo().Max());
        Assert.Throws<InvalidOperationException>(() => ReadOnlySpan<int>.Empty.AsVelo().Average());
        Assert.Throws<InvalidOperationException>(() => ReadOnlySpan<int>.Empty.AsVelo().MinBy(static x => x));
        Assert.Throws<InvalidOperationException>(() => ReadOnlySpan<int>.Empty.AsVelo().MaxBy(static x => x));
        Assert.Throws<InvalidOperationException>(() => ReadOnlySpan<int>.Empty.AsVelo().Aggregate(static (a, b) => a + b));

        ReadOnlySpan<int> data = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10];
        int[] chained = data
            .AsVelo()
            .Where(static x => x > 2)
            .Select(static x => x * 10)
            .Skip(1)
            .Take(4)
            .Where(static x => x % 20 == 0)
            .ToArray();

        Assert.Equal([40, 60], chained);

        int chainedSum = data
            .AsVelo()
            .Where(static x => x % 2 == 0)
            .Select(static x => x * 3)
            .Skip(1)
            .Take(3)
            .Sum();

        Assert.Equal(6 + 12 + 18 + 24 - 6, chainedSum);
    }

    [Fact]
    public void SpanWithNullableStrings_HandlesNullsCorrectly()
    {
        ReadOnlySpan<string?> values = [null, "pear", "apple", null];
        VeloSpanSequence<string?, SpanSource<string?>, SpanEnumerator<string?>> seq = values.AsVelo();

        Assert.True(seq.Contains(null));
        Assert.Equal("apple", seq.Min());
        Assert.Equal("pear", seq.Max());
        Assert.Equal("pear", seq.MinBy(static s => s?.Length));
        Assert.Equal("apple", seq.MaxBy(static s => s?.Length));
        string?[] expectedNonNull = ["pear", "apple"];
        Assert.Equal(expectedNonNull, seq.Where(static s => s is not null).ToArray());
    }

    [Fact]
    public void NullAndOutOfRangeArguments_ThrowExpectedExceptions()
    {
        int[] data = [1, 2, 3];
        VeloSequence<int, ArraySource<int>, ArrayEnumerator<int>> seq = data.AsVelo();

        Assert.Throws<ArgumentNullException>(() => ((int[]?)null!).AsVelo());
        Assert.Throws<ArgumentNullException>(() => ((List<int>?)null!).AsVelo());
        Assert.Throws<ArgumentNullException>(() => ((IEnumerable<int>?)null!).AsVelo());
        Assert.Throws<ArgumentNullException>(() => ((System.Collections.IEnumerable?)null!).AsVelo());

        Assert.Throws<ArgumentNullException>(() => seq.Where((Func<int, bool>)null!));
        Assert.Throws<ArgumentNullException>(() => seq.Select((Func<int, int>)null!));
        Assert.Throws<ArgumentNullException>(() => seq.SelectMany((Func<int, IEnumerable<int>>)null!));
        Assert.Throws<ArgumentNullException>(() => seq.OrderBy((Func<int, int>)null!));
        Assert.Throws<ArgumentNullException>(() => seq.GroupBy((Func<int, int>)null!));
        Assert.Throws<ArgumentNullException>(() => seq.CountBy((Func<int, int>)null!));
        Assert.Throws<ArgumentNullException>(() => seq.AggregateBy((Func<int, int>)null!, 0, static (a, b) => a + b));
        Assert.Throws<ArgumentNullException>(() => seq.DistinctBy((Func<int, int>)null!));
        Assert.Throws<ArgumentNullException>(() => seq.Union((IEnumerable<int>)null!));
        Assert.Throws<ArgumentNullException>(() => seq.Intersect((IEnumerable<int>)null!));
        Assert.Throws<ArgumentNullException>(() => seq.Except((IEnumerable<int>)null!));
        Assert.Throws<ArgumentNullException>(() => seq.Concat((IEnumerable<int>)null!));
        Assert.Throws<ArgumentNullException>(() => seq.ToDictionary((Func<int, int>)null!));
        Assert.Throws<ArgumentNullException>(() => seq.ToLookup((Func<int, int>)null!));

        Assert.Throws<ArgumentOutOfRangeException>(() => seq.Skip(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => seq.Take(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => seq.Chunk(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => seq.Chunk(-3));
        Assert.Throws<ArgumentOutOfRangeException>(() => VeloExtensions.Sequence(1, 5, -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => VeloExtensions.Sequence(5, 1, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => VeloExtensions.Sequence(1, 5, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => VeloExtensions.Sequence(double.NaN, 5.0, 1.0));
    }
}
