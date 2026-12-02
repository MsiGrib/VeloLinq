using System.Collections.Concurrent;
using VeloLinq.Extensions;
using VeloLinq.Parallel.Tests.Shared;

namespace VeloLinq.Parallel.Tests;

public sealed class TerminalsAndAggregatesTests
{
    [Fact]
    public void ForAll_Count_LongCount_Any_All_Contains_AllOverloads_MatchPlinq()
    {
        int[] data = Enumerable.Range(1, 2000).ToArray();
        var bag = new ConcurrentBag<int>();

        data.AsVeloParallel()
            .WithExecutionMode(ParallelExecutionMode.ForceParallelism)
            .ForAll(x => bag.Add(x));
        Assert.Equal(2000, bag.Count);
        Assert.Equal(data, bag.OrderBy(static x => x).ToArray());

        Assert.Equal(2000, data.AsVeloParallel().Count());
        Assert.Equal(1000, data.AsVeloParallel().Count(static x => x % 2 == 0));
        Assert.Equal(1000, data.AsVeloParallel().Count(new IsEvenPredicate()));

        Assert.Equal(2000L, data.AsVeloParallel().LongCount());
        Assert.Equal(1000L, data.AsVeloParallel().LongCount(static x => x % 2 == 0));
        Assert.Equal(1000L, data.AsVeloParallel().LongCount(new IsEvenPredicate()));

        Assert.True(data.AsVeloParallel().Any());
        Assert.False(VeloParallel.Empty<int>().Any());
        Assert.True(data.AsVeloParallel().Any(static x => x == 1500));
        Assert.True(data.AsVeloParallel().Any(new GreaterThanTenPredicate()));
        Assert.False(data.AsVeloParallel().Any(static x => x > 5000));

        Assert.True(data.AsVeloParallel().All(static x => x > 0));
        Assert.True(data.AsVeloParallel().All(new IsPositivePredicate()));
        Assert.False(data.AsVeloParallel().All(new IsEvenPredicate()));
        Assert.True(VeloParallel.Empty<int>().All(static _ => false));

        Assert.True(data.AsVeloParallel().Contains(1234));
        Assert.False(data.AsVeloParallel().Contains(9999));

        string[] strs = ["Alpha", "Beta"];
        Assert.True(strs.AsVeloParallel().Contains("alpha", StringComparer.OrdinalIgnoreCase));
        Assert.False(strs.AsVeloParallel().Contains("alpha", StringComparer.Ordinal));
    }

    [Fact]
    public void First_Last_Single_ElementAt_AndOrDefaultOverloads_MatchPlinq()
    {
        int[] data = Enumerable.Range(1, 1500).ToArray();

        Assert.Equal(1, data.AsVeloParallel().AsOrdered().First());
        Assert.Equal(2, data.AsVeloParallel().AsOrdered().First(static x => x % 2 == 0));
        Assert.Equal(2, data.AsVeloParallel().AsOrdered().First(new IsEvenPredicate()));
        Assert.Throws<InvalidOperationException>(() => VeloParallel.Empty<int>().First());
        Assert.Throws<InvalidOperationException>(() => data.AsVeloParallel().First(static x => x < 0));

        Assert.Equal(0, VeloParallel.Empty<int>().FirstOrDefault());
        Assert.Equal(11, data.AsVeloParallel().AsOrdered().FirstOrDefault(new GreaterThanTenPredicate()));
        Assert.Equal(0, data.AsVeloParallel().FirstOrDefault(static x => x < 0));

        Assert.Equal(1500, data.AsVeloParallel().AsOrdered().Last());
        Assert.Equal(1500, data.AsVeloParallel().AsOrdered().Last(static x => x % 2 == 0));
        Assert.Equal(1500, data.AsVeloParallel().AsOrdered().Last(new IsEvenPredicate()));
        Assert.Throws<InvalidOperationException>(() => VeloParallel.Empty<int>().Last());
        Assert.Throws<InvalidOperationException>(() => data.AsVeloParallel().Last(static x => x < 0));

        Assert.Equal(0, VeloParallel.Empty<int>().LastOrDefault());
        Assert.Equal(1500, data.AsVeloParallel().AsOrdered().LastOrDefault(new IsEvenPredicate()));
        Assert.Equal(0, data.AsVeloParallel().LastOrDefault(static x => x < 0));

        Assert.Equal(42, new[] { 42 }.AsVeloParallel().Single());
        Assert.Equal(777, data.AsVeloParallel().Single(static x => x == 777));
        Assert.Equal(2, new[] { 1, 2, 3 }.AsVeloParallel().Single(new IsEvenPredicate()));
        Assert.Throws<InvalidOperationException>(() => VeloParallel.Empty<int>().Single());
        Assert.Throws<InvalidOperationException>(() => data.AsVeloParallel().Single());
        Assert.Throws<InvalidOperationException>(() => data.AsVeloParallel().Single(static x => x > 10));

        Assert.Equal(0, VeloParallel.Empty<int>().SingleOrDefault());
        Assert.Equal(2, new[] { 1, 2, 3 }.AsVeloParallel().SingleOrDefault(new IsEvenPredicate()));
        Assert.Equal(0, data.AsVeloParallel().SingleOrDefault(static x => x < 0));
        Assert.Throws<InvalidOperationException>(() => data.AsVeloParallel().SingleOrDefault());

        Assert.Equal(501, data.AsVeloParallel().AsOrdered().ElementAt(500));
        Assert.Equal(501, data.AsVeloParallel().AsOrdered().ElementAtOrDefault(500));
        Assert.Equal(0, data.AsVeloParallel().AsOrdered().ElementAtOrDefault(-1));
        Assert.Equal(0, data.AsVeloParallel().AsOrdered().ElementAtOrDefault(5000));
        Assert.Throws<ArgumentOutOfRangeException>(() => data.AsVeloParallel().ElementAt(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => data.AsVeloParallel().ElementAt(5000));
    }

    [Fact]
    public void SequenceEqual_AllFourOverloads_MatchPlinq()
    {
        int[] a = Enumerable.Range(1, 1200).ToArray();
        int[] b = Enumerable.Range(1, 1200).ToArray();
        int[] c = Enumerable.Range(1, 1199).Append(9999).ToArray();

        Assert.True(a.AsVeloParallel().SequenceEqual(b.AsVeloParallel()));
        Assert.False(a.AsVeloParallel().SequenceEqual(c.AsVeloParallel()));
        Assert.True(a.AsVeloParallel().SequenceEqual(b.AsVeloParallel(), EqualityComparer<int>.Default));
        Assert.True(a.AsVeloParallel().SequenceEqual((IEnumerable<int>)b));

        string[] s1 = ["a", "B"];
        string[] s2 = ["A", "b"];
        Assert.True(s1.AsVeloParallel().SequenceEqual((IEnumerable<string>)s2, StringComparer.OrdinalIgnoreCase));
        Assert.False(s1.AsVeloParallel().SequenceEqual((IEnumerable<string>)s2, StringComparer.Ordinal));
    }

    [Fact]
    public void Aggregate_AllFiveOverloads_AndToList_MatchPlinq()
    {
        int[] data = Enumerable.Range(1, 1000).ToArray();
        long expectedSum = 500_500L;

        // 1. Aggregate(func)
        Assert.Equal(data.Aggregate(static (a, b) => a + b),
            data.AsVeloParallel().WithExecutionMode(ParallelExecutionMode.ForceParallelism)
                .Aggregate(static (a, b) => a + b));
        Assert.Throws<InvalidOperationException>(() => VeloParallel.Empty<int>().Aggregate(static (a, b) => a + b));

        // 2. Aggregate(seed, func)
        Assert.Equal(expectedSum + 10,
            data.AsVeloParallel().Aggregate(10L, static (acc, x) => acc + x));

        // 3. Aggregate(seed, func, resultSelector)
        Assert.Equal((expectedSum + 10).ToString(),
            data.AsVeloParallel().Aggregate(10L, static (acc, x) => acc + x, static acc => acc.ToString()));

        // 4. Aggregate(seed, update, combine, resultSelector)
        Assert.Equal(expectedSum * 2,
            data.AsVeloParallel()
                .WithExecutionMode(ParallelExecutionMode.ForceParallelism)
                .Aggregate(0L, static (acc, x) => acc + x, static (a, b) => a + b, static acc => acc * 2));
        Assert.Equal(20,
            VeloParallel.Empty<int>().Aggregate(10, static (a, x) => a + x, static (a, b) => a + b, static a => a * 2));

        // 5. Aggregate(seedFactory, update, combine, resultSelector)
        Assert.Equal(expectedSum + 100,
            data.AsVeloParallel()
                .WithExecutionMode(ParallelExecutionMode.ForceParallelism)
                .Aggregate(static () => 0L, static (acc, x) => acc + x, static (a, b) => a + b, static acc => acc + 100));

        List<int> list = data.AsVeloParallel().AsOrdered().ToList();
        Assert.Equal(data, list);
    }
}
