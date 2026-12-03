using System.Collections.Concurrent;
using VeloLinq.Extensions;
using VeloLinq.Parallel.Tests.Shared;

namespace VeloLinq.Parallel.Tests.Integrity;

public sealed class ParallelSequentialFallbackAndUncountedTests
{
    private static IEnumerable<int> YieldRange(int start, int count)
    {
        for (int i = 0; i < count; i++)
        {
            yield return start + i;
        }
    }

    [Fact]
    public void SmallInputs_AndSingleDegreeOfParallelism_ExerciseSequentialPaths()
    {
        int[] small = [3, 1, 4, 1, 5, 9];
        int[] smallEmpty = [];

        // Small inputs (< threshold) with Default execution mode trigger *SequentialAction paths
        Assert.Equal(3, small.AsVeloParallel().AsOrdered().First());
        Assert.Equal(4, small.AsVeloParallel().AsOrdered().First(static x => x % 2 == 0));
        Assert.Equal(9, small.AsVeloParallel().AsOrdered().Last());
        Assert.Equal(4, small.AsVeloParallel().AsOrdered().Last(static x => x % 2 == 0));
        Assert.Equal(4, small.AsVeloParallel().AsOrdered().ElementAt(2));
        Assert.Equal(42, new[] { 42 }.AsVeloParallel().Single());
        Assert.True(small.AsVeloParallel().Any());
        Assert.True(small.AsVeloParallel().Any(static x => x == 5));
        Assert.False(small.AsVeloParallel().All(static x => x > 2));
        Assert.Equal(6, small.AsVeloParallel().Count());
        Assert.Equal(6L, small.AsVeloParallel().LongCount());
        Assert.True(small.AsVeloParallel().SequenceEqual(small.AsVeloParallel()));
        Assert.Equal(23, small.AsVeloParallel().Sum());
        Assert.Equal(23.0 / 6.0, small.AsVeloParallel().Average(), 10);
        Assert.Equal(1, small.AsVeloParallel().Min());
        Assert.Equal(9, small.AsVeloParallel().Max());
        Assert.Equal(23, small.AsVeloParallel().Aggregate(static (a, b) => a + b));
        Assert.Equal(33, small.AsVeloParallel().Aggregate(10, static (a, b) => a + b));
        Assert.Equal("33", small.AsVeloParallel().Aggregate(10, static (a, b) => a + b, static s => s.ToString()));
        Assert.Equal(23, small.AsVeloParallel().Aggregate(() => 0, static (a, b) => a + b, static (a, b) => a + b, static s => s));

        ConcurrentBag<int> bag = [];
        small.AsVeloParallel().WithDegreeOfParallelism(1).ForAll(bag.Add);
        Assert.Equal(small.Order(), bag.Order());

        // Decimal / double / nullable small sequential paths
        decimal[] decimals = [1.5m, 2.5m, 3.0m];
        Assert.Equal(7.0m, decimals.AsVeloParallel().Sum());
        Assert.Equal(7.0m / 3.0m, decimals.AsVeloParallel().Average());

        double?[] nullableDoubles = [1.0, null, 3.0];
        Assert.Equal(4.0, nullableDoubles.AsVeloParallel().Sum());
        Assert.Equal(2.0, nullableDoubles.AsVeloParallel().Average());

        decimal?[] nullableDecimals = [1.5m, null, 2.5m];
        Assert.Equal(4.0m, nullableDecimals.AsVeloParallel().Sum());
        Assert.Equal(2.0m, nullableDecimals.AsVeloParallel().Average());

        Assert.Empty(smallEmpty.AsVeloParallel().ToArray());
    }

    [Fact]
    public void UncountedEnumerable_AndUnorderedTerminals_ExercisePartitionPaths()
    {
        IEnumerable<int> stream = YieldRange(1, 300);

        Assert.Equal(300, stream.AsVeloParallel().WithExecutionMode(ParallelExecutionMode.ForceParallelism).Count());
        Assert.True(YieldRange(1, 300).AsVeloParallel().WithExecutionMode(ParallelExecutionMode.ForceParallelism).Any(static x => x == 250));
        Assert.False(YieldRange(1, 300).AsVeloParallel().WithExecutionMode(ParallelExecutionMode.ForceParallelism).All(static x => x < 200));

        // Unordered First/FirstOrDefault/Last/LastOrDefault/Single/ElementAt
        int[] data = Enumerable.Range(1, 2_000).ToArray();
        int firstUnordered = data.AsVeloParallel().WithExecutionMode(ParallelExecutionMode.ForceParallelism).First();
        Assert.InRange(firstUnordered, 1, 2_000);

        int firstPredUnordered = data.AsVeloParallel().WithExecutionMode(ParallelExecutionMode.ForceParallelism).First(new IsEvenPredicate());
        Assert.Equal(0, firstPredUnordered % 2);

        int lastUnordered = data.AsVeloParallel().WithExecutionMode(ParallelExecutionMode.ForceParallelism).Last();
        Assert.InRange(lastUnordered, 1, 2_000);

        Assert.Equal(0, Array.Empty<int>().AsVeloParallel().FirstOrDefault());
        Assert.Equal(0, Array.Empty<int>().AsVeloParallel().LastOrDefault());

        // Grouping & Join on small and uncounted sources
        IGrouping<int, int>[] groupedSmall = YieldRange(1, 10).AsVeloParallel().GroupBy(static x => x % 3).ToArray();
        Assert.Equal(3, groupedSmall.Length);

        int[] joinedSmall = YieldRange(1, 6).AsVeloParallel()
            .Join(YieldRange(4, 6).AsVeloParallel(), static x => x, static y => y, static (x, y) => x + y)
            .OrderBy(static x => x)
            .ToArray();
        Assert.Equal([8, 10, 12], joinedSmall);
    }
}
