using System.Collections.Concurrent;
using VeloLinq.Extensions;
using VeloLinq.Structures.Parallel.Abstractions;
using VeloLinq.Structures.Parallel.Sources;

namespace VeloLinq.Parallel.Tests.Integrity;

public sealed class ParallelEdgeCasesAndExceptionsTests
{
    [Fact]
    public void EmptyParallelSequence_AllOperatorsProduceEmptyOrExpectedResults()
    {
        VeloParallelSequence<int, ParallelArraySource<int>, ParallelArrayEnumerator<int>> empty = VeloParallel.Empty<int>();

        Assert.Empty(empty.Where(static x => x > 0).ToArray());
        Assert.Empty(empty.Select(static x => x * 2).ToArray());
        Assert.Empty(empty.SelectMany(static x => new[] { x, x + 1 }).ToArray());
        Assert.Empty(empty.Skip(5).Take(5).ToArray());
        Assert.Empty(empty.Distinct().ToArray());
        Assert.Empty(empty.Reverse().ToArray());
        Assert.Empty(empty.OrderBy(static x => x).ToArray());
        Assert.Empty(empty.GroupBy(static x => x).ToArray());
        Assert.Empty(empty.Join(VeloParallel.Range(1, 5), static x => x, static y => y, static (x, y) => x + y).ToArray());
        Assert.Empty(empty.Intersect(VeloParallel.Range(1, 5)).ToArray());
        Assert.Empty(empty.Except(VeloParallel.Range(1, 5)).ToArray());
        Assert.Equal([1, 2], empty.Union(VeloParallel.Range(1, 2)).OrderBy(static x => x).ToArray());
        Assert.Equal([1, 2], empty.Concat(VeloParallel.Range(1, 2)).AsOrdered().ToArray());
        Assert.Equal([42], empty.DefaultIfEmpty(42).ToArray());

        Assert.Equal(0, empty.Count());
        Assert.Equal(0L, empty.LongCount());
        Assert.False(empty.Any());
        Assert.True(empty.All(static _ => false));
        Assert.False(empty.Contains(0));
        Assert.Equal(0, empty.Sum());
        Assert.Empty(empty.ToList());
        Assert.Empty(empty.ToDictionary(static x => x));
        Assert.Equal(0, empty.ToLookup(static x => x).Count);

        Assert.Throws<InvalidOperationException>(() => empty.Min());
        Assert.Throws<InvalidOperationException>(() => empty.Max());
        Assert.Throws<InvalidOperationException>(() => empty.Average());
        Assert.Throws<InvalidOperationException>(() => empty.Aggregate(static (a, b) => a + b));
    }

    [Fact]
    public void AsSequential_AsUnordered_AndForAll_BehaveLikePlinq()
    {
        int[] data = Enumerable.Range(1, 1_000).ToArray();

        // AsSequential preserves order from AsOrdered()
        int[] sequentialResult = data
            .AsVeloParallel()
            .AsOrdered()
            .Where(static x => x % 2 == 0)
            .AsSequential()
            .Take(5)
            .ToArray();

        Assert.Equal([2, 4, 6, 8, 10], sequentialResult);

        // AsUnordered after OrderBy still yields exact multiset
        int[] unorderedAfterOrder = data
            .AsVeloParallel()
            .OrderBy(static x => x)
            .AsUnordered()
            .Where(static x => x <= 10)
            .ToArray();

        Assert.Equal(Enumerable.Range(1, 10), unorderedAfterOrder.Order());

        // ForAll on empty and single-element
        int emptyCalls = 0;
        VeloParallel.Empty<int>().ForAll(_ => Interlocked.Increment(ref emptyCalls));
        Assert.Equal(0, emptyCalls);

        ConcurrentBag<int> singleBag = [];
        new[] { 99 }.AsVeloParallel().ForAll(singleBag.Add);
        Assert.Equal([99], singleBag.ToArray());
    }

    [Fact]
    public void ExceptionsInsideParallelWorkers_PropagateCleanlyWithoutDeadlock()
    {
        int[] data = Enumerable.Range(1, 2_000).ToArray();

        Assert.ThrowsAny<Exception>(() =>
            data.AsVeloParallel()
                .WithDegreeOfParallelism(4)
                .WithExecutionMode(ParallelExecutionMode.ForceParallelism)
                .Where(static x => x == 500 ? throw new InvalidOperationException("worker-fail") : true)
                .ToArray());

        Assert.ThrowsAny<Exception>(() =>
            data.AsVeloParallel()
                .WithDegreeOfParallelism(4)
                .WithExecutionMode(ParallelExecutionMode.ForceParallelism)
                .Select(static x => x == 750 ? throw new InvalidOperationException("select-fail") : x)
                .Sum());

        Assert.ThrowsAny<Exception>(() =>
            data.AsVeloParallel()
                .WithDegreeOfParallelism(4)
                .WithExecutionMode(ParallelExecutionMode.ForceParallelism)
                .ForAll(static x =>
                {
                    if (x == 900)
                    {
                        throw new InvalidOperationException("forall-fail");
                    }
                }));
    }

    [Fact]
    public void NullArguments_ThrowArgumentNullException()
    {
        int[] data = [1, 2, 3];
        VeloParallelSequence<int, ParallelArraySource<int>, ParallelArrayEnumerator<int>> pq = data.AsVeloParallel();

        Assert.Throws<ArgumentNullException>(() => ((int[]?)null!).AsVeloParallel());
        Assert.Throws<ArgumentNullException>(() => ((List<int>?)null!).AsVeloParallel());
        Assert.Throws<ArgumentNullException>(() => ((IEnumerable<int>?)null!).AsVeloParallel());
        Assert.Throws<ArgumentNullException>(() => pq.Where((Func<int, bool>)null!));
        Assert.Throws<ArgumentNullException>(() => pq.Select((Func<int, int>)null!));
        Assert.Throws<ArgumentNullException>(() => pq.SelectMany((Func<int, IEnumerable<int>>)null!));
        Assert.Throws<ArgumentNullException>(() => pq.OrderBy((Func<int, int>)null!));
        Assert.Throws<ArgumentNullException>(() => pq.GroupBy((Func<int, int>)null!));
        Assert.Throws<ArgumentNullException>(() => pq.ForAll(null!));
    }
}
