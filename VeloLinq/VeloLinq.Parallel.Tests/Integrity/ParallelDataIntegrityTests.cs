using System.Collections;
using System.Collections.Concurrent;
using System.Xml.Linq;
using VeloLinq.Extensions;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Parallel.Abstractions;
using VeloLinq.Structures.Parallel.Operators;
using VeloLinq.Structures.Parallel.Sources;

namespace VeloLinq.Parallel.Tests.Integrity;

public sealed class ParallelDataIntegrityTests
{
    private sealed class TrackingEnumerable<T> : IEnumerable<T>
    {
        private readonly IReadOnlyList<T> _items;
        private int _disposeCalls;

        public int DisposeCalls => Volatile.Read(ref _disposeCalls);

        public TrackingEnumerable(IReadOnlyList<T> items)
            => _items = items;

        public IEnumerator<T> GetEnumerator()
            => new TrackingEnumerator(this);

        IEnumerator IEnumerable.GetEnumerator()
            => GetEnumerator();

        private sealed class TrackingEnumerator : IEnumerator<T>
        {
            private readonly TrackingEnumerable<T> _owner;
            private int _index = -1;

            public TrackingEnumerator(TrackingEnumerable<T> owner)
                => _owner = owner;

            public T Current => _owner._items[_index];

            object? IEnumerator.Current => Current;

            public bool MoveNext()
            {
                int next = _index + 1;
                if (next < _owner._items.Count)
                {
                    _index = next;
                    return true;
                }

                return false;
            }

            public void Reset()
                => _index = -1;

            public void Dispose()
                => Interlocked.Increment(ref _owner._disposeCalls);
        }
    }

    [Fact]
    public void ParallelOperators_NeverMutateSourceCollections()
    {
        int[] sourceArray = Enumerable.Range(1, 200).Reverse().ToArray();
        int[] arraySnapshot = [.. sourceArray];

        List<int> sourceList = [.. sourceArray];
        int[] listSnapshot = [.. sourceList];

        _ = sourceArray.AsVeloParallel().AsOrdered().Where(static x => x % 2 == 0).OrderBy(static x => x).ToArray();
        _ = sourceArray.AsVeloParallel().Distinct().ToList();
        _ = sourceArray.AsVeloParallel().GroupBy(static x => x % 5).ToArray();
        _ = sourceArray.AsVeloParallel().ToDictionary(static x => x, static x => x * 2);
        _ = sourceArray.AsVeloParallel().ToLookup(static x => x % 7);

        _ = sourceList.AsVeloParallel().AsOrdered().OrderByDescending(static x => x).ToArray();
        _ = sourceList.AsVeloParallel().Skip(10).Take(50).ToList();

        Assert.Equal(arraySnapshot, sourceArray);
        Assert.Equal(listSnapshot, sourceList);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(4)]
    [InlineData(8)]
    public void ParallelPipelines_PreserveAllElementsWithoutLossOrDuplication(int degreeOfParallelism)
    {
        int[] source = Enumerable.Range(1, 3_000).ToArray();

        int[] ordered = source
            .AsVeloParallel()
            .WithDegreeOfParallelism(degreeOfParallelism)
            .WithExecutionMode(ParallelExecutionMode.ForceParallelism)
            .AsOrdered()
            .Where(static x => x % 3 != 0)
            .Select(static x => x * 2)
            .ToArray();

        int[] expected = source.Where(static x => x % 3 != 0).Select(static x => x * 2).ToArray();
        Assert.Equal(expected, ordered);

        ConcurrentBag<int> bag = [];
        source
            .AsVeloParallel()
            .WithDegreeOfParallelism(degreeOfParallelism)
            .WithExecutionMode(ParallelExecutionMode.ForceParallelism)
            .Where(static x => x % 3 != 0)
            .Select(static x => x * 2)
            .ForAll(bag.Add);

        Assert.Equal(expected, bag.Order().ToArray());
    }

    [Fact]
    public void ParallelMergeOptions_AndReEnumeration_PreserveExactData()
    {
        int[] source = Enumerable.Range(1, 1_500).ToArray();
        int[] expected = source.Where(static (x, i) => (x + i) % 5 != 0).Select(static x => x + 10).ToArray();

        foreach (ParallelMergeOptions mergeOption in new[]
                 {
                     ParallelMergeOptions.Default,
                     ParallelMergeOptions.NotBuffered,
                     ParallelMergeOptions.AutoBuffered,
                     ParallelMergeOptions.FullyBuffered
                 })
        {
            VeloParallelSequence<int, ParallelSelectSource<int, int, ParallelIndexedWhereSource<int, ParallelArraySource<int>, ParallelArrayEnumerator<int>>, ParallelIndexedWhereEnumerator<int, ParallelArrayEnumerator<int>>, VeloSelector<int, int, DelegateSelector<int, int>>>, ParallelSelectEnumerator<int, int, ParallelIndexedWhereEnumerator<int, ParallelArrayEnumerator<int>>, VeloSelector<int, int, DelegateSelector<int, int>>>> query = source
                .AsVeloParallel()
                .WithMergeOptions(mergeOption)
                .WithExecutionMode(ParallelExecutionMode.ForceParallelism)
                .AsOrdered()
                .Where(static (x, i) => (x + i) % 5 != 0)
                .Select(static x => x + 10);

            for (int pass = 0; pass < 3; pass++)
            {
                Assert.Equal(expected, query.ToArray());
            }
        }
    }

    [Fact]
    public void SharedParallelQuery_ConcurrentExecutionsDoNotCorruptData()
    {
        int[] source = Enumerable.Range(1, 1_000).ToArray();
        VeloParallelSequence<int, ParallelOrderedSource<int, ParallelSelectSource<int, int, ParallelWhereSource<int, ParallelArraySource<int>, ParallelArrayEnumerator<int>, DelegatePredicate<int>>, ParallelWhereEnumerator<int, ParallelArrayEnumerator<int>, DelegatePredicate<int>>, VeloSelector<int, int, DelegateSelector<int, int>>>, ParallelSelectEnumerator<int, int, ParallelWhereEnumerator<int, ParallelArrayEnumerator<int>, DelegatePredicate<int>>, VeloSelector<int, int, DelegateSelector<int, int>>>, ParallelThenByBuilder<int, int, ParallelOrderByBuilder<int, int>>>, ParallelArrayEnumerator<int>> query = source
            .AsVeloParallel()
            .AsOrdered()
            .Where(static x => x % 2 == 0)
            .Select(static x => x * 3)
            .OrderByDescending(static x => x % 13)
            .ThenBy(static x => x);

        int[] expected = source
            .Where(static x => x % 2 == 0)
            .Select(static x => x * 3)
            .OrderByDescending(static x => x % 13)
            .ThenBy(static x => x)
            .ToArray();

        System.Threading.Tasks.Parallel.For(0, 12, _ =>
        {
            Assert.Equal(expected, query.ToArray());
        });
    }

    [Fact]
    public void EnumeratorDisposal_AlwaysRunsInParallelPaths()
    {
        int[] data = Enumerable.Range(1, 500).ToArray();

        TrackingEnumerable<int> full = new(data);
        Assert.Equal(data.Sum(), full.AsVeloParallel().Sum());
        Assert.True(full.DisposeCalls >= 1);

        TrackingEnumerable<int> first = new(data);
        Assert.Equal(1, first.AsVeloParallel().AsOrdered().First());
        Assert.True(first.DisposeCalls >= 1);

        using var cts = new CancellationTokenSource();
        cts.Cancel();
        TrackingEnumerable<int> canceled = new(data);
        Assert.Throws<OperationCanceledException>(() =>
            canceled.AsVeloParallel().WithCancellation(cts.Token).ToArray());
    }

    [Fact]
    public void CrossLinq_ObjectsXmlAndParallel_PreserveAllElements()
    {
        var doc = XDocument.Parse(
            """
            <orders>
              <order id="1" region="eu" amount="100" />
              <order id="2" region="us" amount="250" />
              <order id="3" region="eu" amount="150" />
              <order id="4" region="apac" amount="400" />
            </orders>
            """);

        int[] expectedIds = doc.Root!
            .Elements("order")
            .Where(static e => (int)e.Attribute("amount")! >= 150)
            .Select(static e => (int)e.Attribute("id")!)
            .OrderBy(static id => id)
            .ToArray();

        int[] actualIds = doc.Root!
            .VeloElements("order")
            .Where(static e => (int)e.Attribute("amount")! >= 150)
            .AsParallel()
            .AsOrdered()
            .Select(static e => (int)e.Attribute("id")!)
            .AsEnumerable()
            .AsVelo()
            .Order()
            .ToArray();

        Assert.Equal(expectedIds, actualIds);
    }
}
