using System.Collections;
using VeloLinq.Extensions;
using VeloLinq.Interfaces;
using VeloLinq.Parallel.Tests.Shared;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Parallel.Tests;

public sealed class FilteringAndProjectionTests
{
    [Fact]
    public void Where_AllOverloads_SliceableAndStream_MatchPlinq()
    {
        int[] data = Enumerable.Range(0, 5000).ToArray();

        // Func<T, bool>
        int[] r1 = data.AsVeloParallel().AsOrdered().Where(static x => x % 5 == 0).ToArray();
        Assert.Equal(data.Where(static x => x % 5 == 0).ToArray(), r1);

        // IPredicate<T>
        int[] r2 = data.AsVeloParallel().AsOrdered().Where(new IsEvenPredicate()).ToArray();
        Assert.Equal(data.Where(static x => (x & 1) == 0).ToArray(), r2);

        // Func<T, int, bool> directly on sliceable source
        int[] r3 = data.AsVeloParallel().AsOrdered().Where(static (x, i) => i % 7 == 0 && x > 10).ToArray();
        Assert.Equal(data.Where(static (x, i) => i % 7 == 0 && x > 10).ToArray(), r3);

        // Func<T, int, bool> after non-index-preserving Where
        int[] r4 = data.AsVeloParallel().AsOrdered()
            .Where(static x => x % 2 == 0)
            .Where(static (x, i) => i % 3 == 0)
            .ToArray();
        Assert.Equal(data.Where(static x => x % 2 == 0).Where(static (x, i) => i % 3 == 0).ToArray(), r4);

        // Streaming IEnumerable ordered
        int[] r5 = Stream(0, 1500).AsVeloParallel().AsOrdered()
            .WithExecutionMode(ParallelExecutionMode.ForceParallelism)
            .Where(static x => x % 4 == 0)
            .ToArray();
        Assert.Equal(Enumerable.Range(0, 1500).Where(static x => x % 4 == 0).ToArray(), r5);
    }

    [Fact]
    public void Select_AllOverloads_SliceableAndStream_MatchPlinq()
    {
        int[] data = Enumerable.Range(1, 3000).ToArray();
        var structSel = VeloSelector.Create<int, int, MultiplyByTwoSelector>(new MultiplyByTwoSelector());
        ISelector<int, int> ifaceSel = new ReferenceMultiplyByThreeSelector();

        Assert.Equal(data.Select(static x => x + 1).ToArray(),
            data.AsVeloParallel().AsOrdered().Select(static x => x + 1).ToArray());

        Assert.Equal(data.Select(static x => x * 2).ToArray(),
            data.AsVeloParallel().AsOrdered().Select(structSel).ToArray());

        Assert.Equal(data.Select(static x => x * 3).ToArray(),
            data.AsVeloParallel().AsOrdered().Select(ifaceSel).ToArray());

        Assert.Equal(data.Select(static (x, i) => x + i * 10).ToArray(),
            data.AsVeloParallel().AsOrdered().Select(static (x, i) => x + i * 10).ToArray());

        Assert.Equal(
            data.Where(static x => x % 2 == 0).Select(static (x, i) => x + i).ToArray(),
            data.AsVeloParallel().AsOrdered()
                .Where(static x => x % 2 == 0)
                .Select(static (x, i) => x + i)
                .ToArray());

        Assert.Equal(
            Enumerable.Range(1, 1200).Select(static x => x * 2).ToArray(),
            Stream(1, 1200).AsVeloParallel().AsOrdered()
                .WithExecutionMode(ParallelExecutionMode.ForceParallelism)
                .Select(structSel)
                .ToArray());
    }

    [Fact]
    public void SelectMany_AllFourOverloads_MatchPlinq()
    {
        int[] data = Enumerable.Range(1, 600).ToArray();

        // 1. Func<T, IEnumerable<TResult>>
        int[] sm1 = data.AsVeloParallel().AsOrdered()
            .WithExecutionMode(ParallelExecutionMode.ForceParallelism)
            .SelectMany(static x => new[] { x, x * 10 })
            .ToArray();
        Assert.Equal(data.SelectMany(static x => new[] { x, x * 10 }).ToArray(), sm1);

        // 2. Func<T, int, IEnumerable<TResult>>
        int[] sm2 = data.AsVeloParallel().AsOrdered()
            .WithExecutionMode(ParallelExecutionMode.ForceParallelism)
            .SelectMany(static (x, idx) => new[] { x + idx })
            .ToArray();
        Assert.Equal(data.SelectMany(static (x, idx) => new[] { x + idx }).ToArray(), sm2);

        // 3. Func<T, IEnumerable<TCollection>>, Func<T, TCollection, TResult>
        int[] sm3 = data.AsVeloParallel().AsOrdered()
            .WithExecutionMode(ParallelExecutionMode.ForceParallelism)
            .SelectMany(static x => new[] { 1, 2 }, static (outer, inner) => outer * 100 + inner)
            .ToArray();
        Assert.Equal(
            data.SelectMany(static x => new[] { 1, 2 }, static (outer, inner) => outer * 100 + inner).ToArray(),
            sm3);

        // 4. Func<T, int, IEnumerable<TCollection>>, Func<T, TCollection, TResult>
        int[] sm4 = data.AsVeloParallel().AsOrdered()
            .WithExecutionMode(ParallelExecutionMode.ForceParallelism)
            .Where(static x => x % 2 == 0)
            .SelectMany(static (x, idx) => new[] { idx, idx + 1 }, static (outer, inner) => outer + inner)
            .ToArray();
        Assert.Equal(
            data.Where(static x => x % 2 == 0)
                .SelectMany(static (x, idx) => new[] { idx, idx + 1 }, static (outer, inner) => outer + inner)
                .ToArray(),
            sm4);
    }

    [Fact]
    public void CastAndOfType_WorkOnGenericAndNonGenericQueries()
    {
        object?[] mixed = [1, "hello", 2, null, 3, "world"];

        int[] ofType = mixed.AsVeloParallel().AsOrdered().OfType<int>().ToArray();
        Assert.Equal([1, 2, 3], ofType);

        string[] strings = ((IEnumerable)mixed).AsVeloParallel().AsOrdered().OfType<string>().ToArray();
        Assert.Equal(["hello", "world"], strings);

        object?[] ints = Enumerable.Range(1, 1000).Select(static x => (object?)x).ToArray();
        int[] cast = ints.AsVeloParallel().AsOrdered().Cast<int>().ToArray();
        Assert.Equal(Enumerable.Range(1, 1000).ToArray(), cast);

        Assert.Throws<AggregateException>(() =>
            ((IEnumerable)mixed).AsVeloParallel().Cast<int>().ToArray());
    }

    private static IEnumerable<int> Stream(int start, int count)
    {
        for (int i = 0; i < count; i++)
            yield return start + i;
    }
}
