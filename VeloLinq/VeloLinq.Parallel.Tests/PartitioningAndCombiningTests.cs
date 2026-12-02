using VeloLinq.Extensions;
using VeloLinq.Parallel.Tests.Shared;

namespace VeloLinq.Parallel.Tests;

public sealed class PartitioningAndCombiningTests
{
    [Fact]
    public void SkipAndTake_SliceableAndNonSliceable_MatchPlinq()
    {
        int[] data = Enumerable.Range(0, 2000).ToArray();

        Assert.Equal(data.Skip(150).Take(300).ToArray(),
            data.AsVeloParallel().AsOrdered().Skip(150).Take(300).ToArray());

        Assert.Equal(data, data.AsVeloParallel().AsOrdered().Skip(-5).ToArray());
        Assert.Empty(data.AsVeloParallel().AsOrdered().Take(-5).ToArray());
        Assert.Empty(data.AsVeloParallel().AsOrdered().Skip(5000).ToArray());

        // Non-sliceable (after Where)
        Assert.Equal(
            data.Where(static x => x % 2 == 0).Skip(20).Take(50).ToArray(),
            data.AsVeloParallel().AsOrdered()
                .WithExecutionMode(ParallelExecutionMode.ForceParallelism)
                .Where(static x => x % 2 == 0)
                .Skip(20)
                .Take(50)
                .ToArray());

        // Infinite stream terminated by Take
        int[] firstFive = Infinite().AsVeloParallel().AsOrdered().Take(5).ToArray();
        Assert.Equal([0, 1, 2, 3, 4], firstFive);
    }

    [Fact]
    public void SkipWhileAndTakeWhile_AllOverloads_MatchPlinq()
    {
        int[] data = [1, 2, 3, 4, 5, 1, 2];

        Assert.Equal([4, 5, 1, 2],
            data.AsVeloParallel().AsOrdered().SkipWhile(static x => x < 4).ToArray());

        Assert.Equal([1, 2, 3],
            data.AsVeloParallel().AsOrdered().TakeWhile(static x => x < 4).ToArray());

        Assert.Equal([3, 4, 5, 1, 2],
            data.AsVeloParallel().AsOrdered().SkipWhile(static (x, i) => i < 2).ToArray());

        Assert.Equal([1, 2, 3, 4],
            data.AsVeloParallel().AsOrdered().TakeWhile(static (x, i) => i < 4).ToArray());

        int[] big = Enumerable.Range(1, 2000).ToArray();
        Assert.Equal(
            big.SkipWhile(static x => x <= 10).ToArray(),
            big.AsVeloParallel().AsOrdered().SkipWhile(static x => x <= 10).ToArray());

        Assert.Equal(
            big.Where(static x => x > 10).SkipWhile(static x => (x & 1) == 0).ToArray(),
            big.AsVeloParallel().AsOrdered().Where(static x => x > 10).SkipWhile(new IsEvenPredicate()).ToArray());

        Assert.Equal(
            big.TakeWhile(static x => x <= 10).ToArray(),
            big.AsVeloParallel().AsOrdered().TakeWhile(static x => x <= 10).ToArray());

        Assert.Equal([2, 4, 6],
            new[] { 2, 4, 6, 7, 8 }.AsVeloParallel().AsOrdered().TakeWhile(new IsEvenPredicate()).ToArray());
    }

    [Fact]
    public void Concat_BothOverloads_MatchPlinq()
    {
        int[] a = Enumerable.Range(1, 1000).ToArray();
        int[] b = Enumerable.Range(1001, 1000).ToArray();

        Assert.Equal(a.Concat(b).ToArray(),
            a.AsVeloParallel().AsOrdered().Concat(b.AsVeloParallel().AsOrdered()).ToArray());

        Assert.Equal(a.Concat(b).ToArray(),
            a.AsVeloParallel().AsOrdered().Concat((IEnumerable<int>)b).ToArray());

        // Non-sliceable concat
        Assert.Equal(
            a.Where(static x => x % 2 == 0).Concat(b.Where(static x => x % 3 == 0)).ToArray(),
            a.AsVeloParallel().AsOrdered().Where(static x => x % 2 == 0)
                .Concat(b.AsVeloParallel().AsOrdered().Where(static x => x % 3 == 0))
                .ToArray());
    }

    [Fact]
    public void DefaultIfEmpty_BothOverloads_MatchPlinq()
    {
        int[] empty = [];
        int[] nonEmpty = Enumerable.Range(1, 1500).ToArray();

        Assert.Equal([0], empty.AsVeloParallel().DefaultIfEmpty().ToArray());
        Assert.Equal([42], empty.AsVeloParallel().DefaultIfEmpty(42).ToArray());

        Assert.Equal(nonEmpty, nonEmpty.AsVeloParallel().AsOrdered().DefaultIfEmpty().ToArray());
        Assert.Equal(nonEmpty, nonEmpty.AsVeloParallel().AsOrdered().DefaultIfEmpty(42).ToArray());

        Assert.Equal([99],
            nonEmpty.AsVeloParallel().Where(static x => x < 0).DefaultIfEmpty(99).ToArray());
    }

    [Fact]
    public void Reverse_SliceableAndFiltered_MatchPlinq()
    {
        int[] data = Enumerable.Range(1, 2500).ToArray();

        Assert.Equal(data.Reverse().ToArray(),
            data.AsVeloParallel().AsOrdered().Reverse().ToArray());

        Assert.Equal(
            data.Where(static x => x % 5 == 0).Reverse().ToArray(),
            data.AsVeloParallel().AsOrdered().Where(static x => x % 5 == 0).Reverse().ToArray());
    }

    [Fact]
    public void Zip_BothOverloads_MatchPlinq()
    {
        int[] a = Enumerable.Range(1, 1500).ToArray();
        int[] b = Enumerable.Range(100, 1200).ToArray();

        Assert.Equal(
            a.Zip(b, static (x, y) => x + y).ToArray(),
            a.AsVeloParallel().AsOrdered().Zip(b.AsVeloParallel().AsOrdered(), static (x, y) => x + y).ToArray());

        Assert.Equal(
            a.Zip(b, static (x, y) => x * y).ToArray(),
            a.AsVeloParallel().AsOrdered().Zip((IEnumerable<int>)b, static (x, y) => x * y).ToArray());

        // Non-sliceable Zip
        Assert.Equal(
            a.Where(static x => x % 2 == 0).Zip(b.Where(static y => y % 3 == 0), static (x, y) => x + y).ToArray(),
            a.AsVeloParallel().AsOrdered().Where(static x => x % 2 == 0)
                .Zip(b.AsVeloParallel().AsOrdered().Where(static y => y % 3 == 0), static (x, y) => x + y)
                .ToArray());
    }

    private static IEnumerable<int> Infinite()
    {
        int i = 0;
        while (true)
            yield return i++;
    }
}
