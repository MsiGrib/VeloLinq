using System.Collections;
using System.Collections.Concurrent;
using VeloLinq.Extensions;
using VeloLinq.Structures.Parallel.Abstractions;
using VeloLinq.Structures.Parallel.Sources;

namespace VeloLinq.Parallel.Tests;

public sealed class SourcesAndConfigTests
{
    [Fact]
    public void EntryPoints_ArrayListEnumerableNonGenericPartitionerVeloSequence_WorkAndMatchLinq()
    {
        int[] array = [1, 2, 3, 4, 5, 6];
        List<int> list = [.. array];
        IEnumerable<int> stream = Generate(1, 6);
        IEnumerable nonGeneric = new ArrayList { 1, 2, 3, 4, 5, 6 };
        Partitioner<int> partitioner = Partitioner.Create(array, loadBalance: true);
        OrderablePartitioner<int> orderablePartitioner = Partitioner.Create(array, loadBalance: false);

        Assert.Equal(21, array.AsVeloParallel().Sum());
        Assert.Equal(21, list.AsVeloParallel().Sum());
        Assert.Equal(21, stream.AsVeloParallel().Sum());
        Assert.Equal([1, 2, 3, 4, 5, 6], nonGeneric.AsVeloParallel().AsOrdered().Cast<int>().ToArray());
        Assert.Equal(21, partitioner.AsVeloParallel().Sum());
        Assert.Equal(21, orderablePartitioner.AsVeloParallel().Sum());
        Assert.Equal(21, array.AsVelo().AsParallel().Sum());
        Assert.Equal(21, list.AsVelo().AsParallel().Sum());
        Assert.Equal(21, VeloExtensions.Range(1, 6).AsParallel().Sum());
        Assert.Equal(30, VeloExtensions.Repeat(5, 6).AsParallel().Sum());
        Assert.Equal(12, stream.AsVelo().Where(static x => x % 2 == 0).AsVeloParallel().Sum());
    }

    [Fact]
    public void Factories_RangeRepeatEmpty_MatchParallelEnumerable()
    {
        Assert.Equal(
            ParallelEnumerable.Range(10, 50).AsOrdered().ToArray(),
            VeloParallel.Range(10, 50).AsOrdered().ToArray());

        Assert.Equal(
            ParallelEnumerable.Repeat("hi", 15).ToArray(),
            VeloParallel.Repeat("hi", 15).ToArray());

        Assert.Empty(VeloParallel.Empty<double>().ToArray());

        Assert.Throws<ArgumentOutOfRangeException>(() => VeloParallel.Range(0, -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => VeloParallel.Range(int.MaxValue, 2));
        Assert.Throws<ArgumentOutOfRangeException>(() => VeloParallel.Repeat(1, -1));
    }

    [Fact]
    public void ConfigurationOperators_ValidationAndBehavior_MatchPlinq()
    {
        int[] data = Enumerable.Range(1, 2000).ToArray();

        Assert.Throws<ArgumentOutOfRangeException>(() => data.AsVeloParallel().WithDegreeOfParallelism(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => data.AsVeloParallel().WithDegreeOfParallelism(513));
        Assert.Throws<InvalidOperationException>(() =>
            data.AsVeloParallel().WithDegreeOfParallelism(2).WithDegreeOfParallelism(4));

        Assert.Throws<ArgumentException>(() =>
            data.AsVeloParallel().WithExecutionMode((ParallelExecutionMode)99));
        Assert.Throws<InvalidOperationException>(() =>
            data.AsVeloParallel().WithExecutionMode(ParallelExecutionMode.Default)
                .WithExecutionMode(ParallelExecutionMode.ForceParallelism));

        Assert.Throws<ArgumentException>(() =>
            data.AsVeloParallel().WithMergeOptions((ParallelMergeOptions)99));
        Assert.Throws<InvalidOperationException>(() =>
            data.AsVeloParallel().WithMergeOptions(ParallelMergeOptions.NotBuffered)
                .WithMergeOptions(ParallelMergeOptions.FullyBuffered));

        int[] ordered = data.AsVeloParallel()
            .WithDegreeOfParallelism(4)
            .WithExecutionMode(ParallelExecutionMode.ForceParallelism)
            .WithMergeOptions(ParallelMergeOptions.AutoBuffered)
            .AsOrdered()
            .Where(static x => x % 2 == 0)
            .ToArray();

        Assert.Equal(data.Where(static x => x % 2 == 0).ToArray(), ordered);

        int[] unordered = data.AsVeloParallel()
            .AsOrdered()
            .Where(static x => x % 2 == 0)
            .AsUnordered()
            .ToArray();

        Assert.Equal(1000, unordered.Length);
        Assert.Equal(data.Where(static x => x % 2 == 0).OrderBy(static x => x), unordered.OrderBy(static x => x));
    }

    [Fact]
    public void WithCancellation_CanceledToken_ThrowsOperationCanceledException()
    {
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        int[] data = Enumerable.Range(1, 5000).ToArray();

        Assert.Throws<OperationCanceledException>(() =>
            data.AsVeloParallel()
                .WithCancellation(cts.Token)
                .WithExecutionMode(ParallelExecutionMode.ForceParallelism)
                .Select(static x => x * 2)
                .ToArray());

        Assert.Throws<OperationCanceledException>(() =>
            Generate(1, 5000).AsVeloParallel()
                .WithCancellation(cts.Token)
                .Sum());
    }

    [Fact]
    public void AsSequentialAndAsEnumerable_ReturnExpectedElements()
    {
        int[] data = Enumerable.Range(1, 200).ToArray();

        int[] seq = data.AsVeloParallel()
            .AsOrdered()
            .Where(static x => x % 3 == 0)
            .AsSequential()
            .Take(5)
            .ToArray();

        Assert.Equal([3, 6, 9, 12, 15], seq);

        int[] enumResult = data.AsVeloParallel()
            .AsOrdered()
            .Select(static x => x * 2)
            .AsEnumerable()
            .Take(4)
            .ToArray();

        Assert.Equal([2, 4, 6, 8], enumResult);
    }

    [Fact]
    public void NullSourceArguments_ThrowArgumentNullException()
    {
        int[]? nullArray = null;
        List<int>? nullList = null;
        IEnumerable<int>? nullEnum = null;
        IEnumerable? nullNonGen = null;
        Partitioner<int>? nullPart = null;

        Assert.Throws<ArgumentNullException>(() => nullArray!.AsVeloParallel());
        Assert.Throws<ArgumentNullException>(() => nullList!.AsVeloParallel());
        Assert.Throws<ArgumentNullException>(() => nullEnum!.AsVeloParallel());
        Assert.Throws<ArgumentNullException>(() => nullNonGen!.AsVeloParallel());
        Assert.Throws<ArgumentNullException>(() => nullPart!.AsVeloParallel());
    }

    [Fact]
    public void OrderablePartitioner_AsOrdered_WithWhereAndForceParallelism_PreservesOrder()
    {
        int[] data = Enumerable.Range(1, 2000).ToArray();
        int[] expected = data.Where(static x => x % 3 == 0).ToArray();

        OrderablePartitioner<int> builtInLoadBalanced = Partitioner.Create(data, loadBalance: true);
        int[] builtInResult = builtInLoadBalanced.AsVeloParallel()
            .AsOrdered()
            .WithExecutionMode(ParallelExecutionMode.ForceParallelism)
            .WithDegreeOfParallelism(4)
            .Where(static x => x % 3 == 0)
            .ToArray();

        Assert.Equal(expected, builtInResult);

        var custom = new CustomIndexOrderablePartitioner(data);
        int[] customResult = custom.AsVeloParallel()
            .AsOrdered()
            .WithExecutionMode(ParallelExecutionMode.ForceParallelism)
            .WithDegreeOfParallelism(4)
            .Where(static x => x % 3 == 0)
            .ToArray();

        Assert.Equal(expected, customResult);
    }

    [Fact]
    public void Foreach_OnCanceledVeloParallelSequence_ThrowsOperationCanceledException()
    {
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        int[] data = Enumerable.Range(1, 512).ToArray();
        VeloParallelSequence<int, ParallelArraySource<int>, ParallelArrayEnumerator<int>> query = data.AsVeloParallel().WithCancellation(cts.Token);

        Assert.Throws<OperationCanceledException>(() =>
        {
            foreach (int _ in query)
            {
            }
        });
    }

    [Fact]
    public void ToDictionary_WithDuplicateKeys_ThrowsArgumentException()
    {
        int[] duplicates = [1, 2, 1];

        Assert.Throws<ArgumentException>(() => duplicates.AsVeloParallel().ToDictionary(static x => x));
    }

    private sealed class CustomIndexOrderablePartitioner(int[] source)
        : OrderablePartitioner<int>(keysOrderedInEachPartition: true, keysOrderedAcrossPartitions: false, keysNormalized: true)
    {
        public override bool SupportsDynamicPartitions => false;

        public override IList<IEnumerator<KeyValuePair<long, int>>> GetOrderablePartitions(int partitionCount)
        {
            if (partitionCount <= 0)
                throw new ArgumentOutOfRangeException(nameof(partitionCount));

            var result = new IEnumerator<KeyValuePair<long, int>>[partitionCount];
            for (int p = 0; p < partitionCount; p++)
                result[p] = PartitionSlice(p, partitionCount);

            return result;
        }

        private IEnumerator<KeyValuePair<long, int>> PartitionSlice(int offset, int stride)
        {
            for (int i = offset; i < source.Length; i += stride)
                yield return new KeyValuePair<long, int>(i, source[i]);
        }
    }

    private static IEnumerable<int> Generate(int start, int count)
    {
        for (int i = 0; i < count; i++)
            yield return start + i;
    }
}
