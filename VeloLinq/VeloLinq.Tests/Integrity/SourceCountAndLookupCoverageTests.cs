using System.Collections;
using VeloLinq.Extensions;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Sources;

namespace VeloLinq.Tests.Integrity;

public sealed class SourceCountAndLookupCoverageTests
{
    private sealed class NonCollectionEnumerable(params object?[] items) : IEnumerable
    {
        public IEnumerator GetEnumerator()
        {
            foreach (object? item in items)
            {
                yield return item;
            }
        }
    }

    private static IEnumerable<int> YieldInts(params int[] items)
    {
        foreach (int item in items)
        {
            yield return item;
        }
    }

    [Fact]
    public void VeloLookup_FullInterfaceEnumerationMissingKeysAndNullKeys_MatchSystemLinq()
    {
        (string? Key, int Value)[] data = [("a", 1), ("A", 2), (null, 3), ("b", 4)];
        ILookup<string?, int> sys = data.ToLookup(static x => x.Key, static x => x.Value, StringComparer.OrdinalIgnoreCase);
        ILookup<string?, int> velo = data.AsVelo().ToLookup(static x => x.Key, static x => x.Value, StringComparer.OrdinalIgnoreCase);

        Assert.Equal(sys.Count, velo.Count);
        Assert.True(velo.Contains("A"));
        Assert.True(velo.Contains(null));
        Assert.False(velo.Contains("missing"));
        Assert.Empty(velo["missing"]);

        List<(string? Key, int[] Values)> sysGroups = [];
        foreach (IGrouping<string?, int> g in sys)
        {
            sysGroups.Add((g.Key, g.ToArray()));
        }

        List<(string? Key, int[] Values)> veloGroups = [];
        foreach (IGrouping<string?, int> g in velo)
        {
            veloGroups.Add((g.Key, g.ToArray()));
        }

        Assert.Equal(sysGroups.Count, veloGroups.Count);
        for (int i = 0; i < sysGroups.Count; i++)
        {
            Assert.Equal(sysGroups[i].Key, veloGroups[i].Key);
            Assert.Equal(sysGroups[i].Values, veloGroups[i].Values);
        }

        // Non-generic IEnumerable.GetEnumerator() on lookup
        int nonGenericCount = 0;
        IEnumerator nonGenericEnum = ((IEnumerable)velo).GetEnumerator();
        while (nonGenericEnum.MoveNext())
        {
            nonGenericCount++;
        }

        Assert.Equal(sys.Count, nonGenericCount);
    }

    [Fact]
    public void NonGenericNonCollectionEnumerable_AsVelo_CountAndInfoWork()
    {
        NonCollectionEnumerable nonCollection = new(1, "two", 3, null);
        VeloSequence<object?, NonGenericEnumerableSource, NonGenericEnumerableEnumerator> seq = nonCollection.AsVelo();

        Assert.Null(seq.Info.ExactCount);
        Assert.Equal(4, seq.Count());
        Assert.Equal([1, 3], seq.OfType<int>().ToArray());
    }

    [Fact]
    public void UncountedSources_AndFilteredSpans_ComputeAccurateCount()
    {
        IEnumerable<int> uncounted = YieldInts(1, 2, 2, 3, 4, 5);
        IEnumerable<int> uncountedSecond = YieldInts(5, 6);

        Assert.Equal(6, uncounted.AsVelo().Count());
        Assert.Equal(8, uncounted.AsVelo().Concat(uncountedSecond).Count());
        Assert.Equal(4, uncounted.AsVelo().Skip(2).Count());
        Assert.Equal(3, uncounted.AsVelo().Take(3).Count());
        Assert.Equal(5, uncounted.AsVelo().Distinct().Count());
        Assert.Equal(7, uncounted.AsVelo().Append(9).Count());
        Assert.Equal(7, uncounted.AsVelo().Prepend(0).Count());
        Assert.Equal(6, uncounted.AsVelo().DefaultIfEmpty(0).Count());
        Assert.Equal(1, YieldInts().AsVelo().DefaultIfEmpty(99).Count());
        Assert.Equal(2, uncounted.AsVelo().Zip(uncountedSecond).Count());
        Assert.Equal(2, uncounted.AsVelo().Zip(uncountedSecond, YieldInts(7, 8, 9)).Count());
        Assert.Equal(3, uncounted.AsVelo().SkipWhile(static x => x < 3).Count());
        Assert.Equal(3, uncounted.AsVelo().Where(static x => x >= 3).OfType<int>().Count());

        // Span filtered + Skip/Take Count()
        ReadOnlySpan<int> span = [1, 2, 3, 4, 5, 6];
        Assert.Equal(3, span.AsVelo().Where(static x => x % 2 == 0).Count());
        Assert.Equal(2, span.AsVelo().Where(static x => x % 2 == 0).Skip(1).Count());
        Assert.Equal(2, span.AsVelo().Where(static x => x % 2 == 0).Take(2).Count());
    }
}
