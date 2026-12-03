using System.Collections;
using VeloLinq.Extensions;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Operators;
using VeloLinq.Structures.Sources;
using VeloLinq.Tests.Shared;

namespace VeloLinq.Tests.Integrity;

public sealed class DataIntegrityTests
{
    private sealed record Person(int Id, string? Department, int Score);

    private sealed class TrackingEnumerable<T> : IEnumerable<T>
    {
        private readonly IReadOnlyList<T> _items;
        private readonly int? _throwAtIndex;

        public int GetEnumeratorCalls { get; private set; }

        public int MoveNextCalls { get; private set; }

        public int DisposeCalls { get; private set; }

        public TrackingEnumerable(IReadOnlyList<T> items, int? throwAtIndex = null)
        {
            _items = items;
            _throwAtIndex = throwAtIndex;
        }

        public IEnumerator<T> GetEnumerator()
        {
            GetEnumeratorCalls++;
            return new TrackingEnumerator(this);
        }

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
                _owner.MoveNextCalls++;
                int next = _index + 1;
                if (_owner._throwAtIndex == next)
                {
                    throw new InvalidOperationException("Simulated source failure.");
                }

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
                => _owner.DisposeCalls++;
        }
    }

    [Fact]
    public void Operators_NeverMutateSourceArrayOrList()
    {
        int[] originalArray = [5, 1, 4, 2, 3, 2, 5, 0];
        int[] arraySnapshot = [.. originalArray];

        List<int> originalList = [5, 1, 4, 2, 3, 2, 5, 0];
        int[] listSnapshot = [.. originalList];

        _ = originalArray.AsVelo().Order().ToArray();
        _ = originalArray.AsVelo().OrderDescending().ToArray();
        _ = originalArray.AsVelo().OrderBy(static x => x % 3).ThenByDescending(static x => x).ToArray();
        _ = originalArray.AsVelo().Reverse().ToArray();
        _ = originalArray.AsVelo().Shuffle().ToArray();
        _ = originalArray.AsVelo().Distinct().ToArray();
        _ = originalArray.AsVelo().DistinctBy(static x => x % 3).ToArray();
        _ = originalArray.AsVelo().Union([9, 10]).ToArray();
        _ = originalArray.AsVelo().Intersect([2, 5]).ToArray();
        _ = originalArray.AsVelo().Except([1, 4]).ToArray();
        _ = originalArray.AsVelo().Skip(2).Take(4).ToArray();
        _ = originalArray.AsVelo().Take(1..^1).ToArray();
        _ = originalArray.AsVelo().SkipLast(2).ToArray();
        _ = originalArray.AsVelo().TakeLast(3).ToArray();
        _ = originalArray.AsVelo().Chunk(3).ToArray();
        _ = originalArray.AsVelo().GroupBy(static x => x % 2).ToArray();
        _ = originalArray.AsVelo().CountBy(static x => x % 3).ToArray();
        _ = originalArray.AsVelo().AggregateBy(static x => x % 3, 0, static (acc, x) => acc + x).ToArray();
        _ = originalArray.AsVelo().ToList();
        _ = originalArray.AsVelo().ToHashSet();

        _ = originalList.AsVelo().Order().ToArray();
        _ = originalList.AsVelo().Reverse().ToArray();
        _ = originalList.AsVelo().Shuffle().ToArray();
        _ = originalList.AsVelo().Distinct().ToArray();
        _ = originalList.AsVelo().Take(1..^1).ToArray();
        _ = originalList.AsVelo().ToList();

        Assert.Equal(arraySnapshot, originalArray);
        Assert.Equal(listSnapshot, originalList);
    }

    [Fact]
    public void Pipelines_AreIdempotentAcrossMultipleEnumerations()
    {
        Person[] people =
        [
            new(1, "Eng", 50),
            new(2, "Ops", 30),
            new(3, "Eng", 70),
            new(4, null, 40),
            new(5, "Ops", 30),
            new(6, null, 60)
        ];

        VeloSequence<Person, WhereSource<Person, ArraySource<Person>, ArrayEnumerator<Person>, IndexedDelegatePredicate<Person>>, WhereEnumerator<Person, ArrayEnumerator<Person>, IndexedDelegatePredicate<Person>>> whereIndexed = people.AsVelo().Where(static (_, idx) => idx % 2 == 0);
        VeloSequence<string, SelectSource<Person, string, ArraySource<Person>, ArrayEnumerator<Person>, IndexedDelegateSelector<Person, string>>, SelectEnumerator<Person, string, ArrayEnumerator<Person>, IndexedDelegateSelector<Person, string>>> selectIndexed = people.AsVelo().Select(static (p, idx) => $"{idx}:{p.Id}");
        VeloSequence<Person, SkipWhileSource<Person, ArraySource<Person>, ArrayEnumerator<Person>, IndexedDelegatePredicate<Person>>, SkipWhileEnumerator<Person, ArrayEnumerator<Person>, IndexedDelegatePredicate<Person>>> skipWhileIndexed = people.AsVelo().SkipWhile(static (_, idx) => idx < 2);
        VeloSequence<Person, TakeWhileSource<Person, ArraySource<Person>, ArrayEnumerator<Person>, IndexedDelegatePredicate<Person>>, TakeWhileEnumerator<Person, ArrayEnumerator<Person>, IndexedDelegatePredicate<Person>>> takeWhileIndexed = people.AsVelo().TakeWhile(static (_, idx) => idx < 3);
        VeloSequence<Person, TakeRangeSource<Person, ArraySource<Person>, ArrayEnumerator<Person>>, TakeRangeEnumerator<Person, ArrayEnumerator<Person>>> rangeQuery = people.AsVelo().Take(1..^1);
        VeloSequence<Person, SkipLastSource<Person, ArraySource<Person>, ArrayEnumerator<Person>>, SkipLastEnumerator<Person, ArrayEnumerator<Person>>> skipLastQuery = people.AsVelo().SkipLast(2);
        VeloSequence<Person, TakeLastSource<Person, ArraySource<Person>, ArrayEnumerator<Person>>, TakeLastEnumerator<Person, ArrayEnumerator<Person>>> takeLastQuery = people.AsVelo().TakeLast(2);
        VeloSequence<Person, OrderedSource<Person, ArraySource<Person>, ArrayEnumerator<Person>, ThenByComparer<Person, int, OrderByComparer<Person, string?>>>, OrderedEnumerator<Person, ArraySource<Person>, ArrayEnumerator<Person>, ThenByComparer<Person, int, OrderByComparer<Person, string?>>>> orderedQuery = people.AsVelo().OrderBy(static p => p.Department).ThenByDescending(static p => p.Score);
        VeloSequence<int, GroupByResultSource<Person, string?, Person, int, ArraySource<Person>, ArrayEnumerator<Person>>, GroupByResultEnumerator<Person, string?, Person, int, ArrayEnumerator<Person>>> groupQuery = people.AsVelo().GroupBy(static p => p.Department, static (_, g) => g.Count());
        VeloSequence<KeyValuePair<string?, int>, AggregateBySource<Person, string?, int, ArraySource<Person>, ArrayEnumerator<Person>>, AggregateByEnumerator<Person, string?, int, ArrayEnumerator<Person>>> countByQuery = people.AsVelo().CountBy(static p => p.Department);
        VeloSequence<KeyValuePair<string?, int>, AggregateBySource<Person, string?, int, ArraySource<Person>, ArrayEnumerator<Person>>, AggregateByEnumerator<Person, string?, int, ArrayEnumerator<Person>>> aggregateByQuery = people.AsVelo().AggregateBy(static p => p.Department, 0, static (sum, p) => sum + p.Score);
        VeloSequence<Person, ReverseSource<Person, ArraySource<Person>, ArrayEnumerator<Person>>, ReverseEnumerator<Person, ArraySource<Person>, ArrayEnumerator<Person>>> reverseQuery = people.AsVelo().Reverse();
        VeloSequence<string?, DistinctSource<string?, ArraySource<string?>, ArrayEnumerator<string?>>, DistinctEnumerator<string?, ArrayEnumerator<string?>>> distinctQuery = new string?[] { "Eng", "Ops", "Eng", null, "Ops", null }.AsVelo().Distinct();

        for (int pass = 0; pass < 3; pass++)
        {
            Assert.Equal(people.Where(static (_, idx) => idx % 2 == 0), whereIndexed.ToArray());
            Assert.Equal(people.Select(static (p, idx) => $"{idx}:{p.Id}"), selectIndexed.ToArray());
            Assert.Equal(people.SkipWhile(static (_, idx) => idx < 2), skipWhileIndexed.ToArray());
            Assert.Equal(people.TakeWhile(static (_, idx) => idx < 3), takeWhileIndexed.ToArray());
            Assert.Equal(people.Take(1..^1), rangeQuery.ToArray());
            Assert.Equal(people.SkipLast(2), skipLastQuery.ToArray());
            Assert.Equal(people.TakeLast(2), takeLastQuery.ToArray());
            Assert.Equal(people.OrderBy(static p => p.Department).ThenByDescending(static p => p.Score), orderedQuery.ToArray());
            Assert.Equal(people.GroupBy(static p => p.Department, static (_, g) => g.Count()), groupQuery.ToArray());
            Assert.Equal(
                [new KeyValuePair<string?, int>("Eng", 2), new KeyValuePair<string?, int>("Ops", 2), new KeyValuePair<string?, int>(null, 2)],
                countByQuery.ToArray());
            Assert.Equal(
                [new KeyValuePair<string?, int>("Eng", 120), new KeyValuePair<string?, int>("Ops", 60), new KeyValuePair<string?, int>(null, 100)],
                aggregateByQuery.ToArray());
            Assert.Equal(people.Reverse(), reverseQuery.ToArray());
            Assert.Equal(people.Select(static p => p.Department).Distinct(), distinctQuery.ToArray());
        }
    }

    [Fact]
    public void Shuffle_PreservesExactMultisetWithoutLosingOrDuplicatingElements()
    {
        int[] source = [1, 2, 2, 3, 3, 3, 4, 5, 5, 6];
        VeloSequence<int, ShuffleSource<int, ArraySource<int>, ArrayEnumerator<int>>, ShuffleEnumerator<int, ArrayEnumerator<int>>> shuffledQuery = source.AsVelo().Shuffle();

        for (int pass = 0; pass < 5; pass++)
        {
            int[] result = shuffledQuery.ToArray();
            Assert.Equal(source.Length, result.Length);
            Assert.Equal(source.Order(), result.Order());
        }
    }

    [Fact]
    public void DeferredExecution_ReflectsListMutationsBeforeEnumeration()
    {
        List<int> list = [1, 2, 3];
        VeloSequence<int, SelectSource<int, int, WhereSource<int, ListSource<int>, ListEnumerator<int>, DelegatePredicate<int>>, WhereEnumerator<int, ListEnumerator<int>, DelegatePredicate<int>>, VeloSelector<int, int, DelegateSelector<int, int>>>, SelectEnumerator<int, int, WhereEnumerator<int, ListEnumerator<int>, DelegatePredicate<int>>, VeloSelector<int, int, DelegateSelector<int, int>>>> veloQuery = list.AsVelo().Where(static x => x % 2 == 1).Select(static x => x * 10);
        IEnumerable<int> linqQuery = list.Where(static x => x % 2 == 1).Select(static x => x * 10);

        list.Add(4);
        list.Add(5);
        list[0] = 7;

        Assert.Equal(linqQuery.ToArray(), veloQuery.ToArray());
        Assert.Equal([70, 30, 50], veloQuery.ToArray());
    }

    [Fact]
    public void EnumeratorDisposal_AlwaysRunsOnCompletionEarlyExitAndException()
    {
        int[] data = [1, 2, 3, 4, 5, 6];

        TrackingEnumerable<int> full = new(data);
        Assert.Equal(data, full.AsVelo().ToArray());
        Assert.Equal(1, full.DisposeCalls);

        TrackingEnumerable<int> first = new(data);
        Assert.Equal(1, first.AsVelo().First());
        Assert.Equal(1, first.MoveNextCalls);
        Assert.Equal(1, first.DisposeCalls);

        TrackingEnumerable<int> any = new(data);
        Assert.True(any.AsVelo().Any(static x => x == 2));
        Assert.Equal(2, any.MoveNextCalls);
        Assert.Equal(1, any.DisposeCalls);

        TrackingEnumerable<int> all = new(data);
        Assert.False(all.AsVelo().All(static x => x < 3));
        Assert.Equal(3, all.MoveNextCalls);
        Assert.Equal(1, all.DisposeCalls);

        TrackingEnumerable<int> takeZero = new(data);
        Assert.Empty(takeZero.AsVelo().Take(0).ToArray());
        Assert.Equal(0, takeZero.GetEnumeratorCalls);
        Assert.Equal(0, takeZero.MoveNextCalls);
        Assert.Equal(0, takeZero.DisposeCalls);

        TrackingEnumerable<int> takeZeroDirect = new(data);
        using (TakeEnumerator<int, EnumerableEnumerator<int>> takeZeroEnumerator = takeZeroDirect.AsVelo().Take(0).GetEnumerator())
        {
            Assert.False(takeZeroEnumerator.MoveNext());
        }

        Assert.Equal(1, takeZeroDirect.GetEnumeratorCalls);
        Assert.Equal(0, takeZeroDirect.MoveNextCalls);
        Assert.Equal(1, takeZeroDirect.DisposeCalls);

        TrackingEnumerable<int> takeTwo = new(data);
        Assert.Equal([1, 2], takeTwo.AsVelo().Take(2).ToArray());
        Assert.Equal(2, takeTwo.MoveNextCalls);
        Assert.Equal(1, takeTwo.DisposeCalls);

        TrackingEnumerable<int> takeWhile = new(data);
        Assert.Equal([1, 2], takeWhile.AsVelo().TakeWhile(static x => x < 3).ToArray());
        Assert.Equal(3, takeWhile.MoveNextCalls);
        Assert.Equal(1, takeWhile.DisposeCalls);

        TrackingEnumerable<int> elementAt = new(data);
        Assert.Equal(3, elementAt.AsVelo().ElementAt(2));
        Assert.Equal(3, elementAt.MoveNextCalls);
        Assert.Equal(1, elementAt.DisposeCalls);

        TrackingEnumerable<int> singleThrows = new(data);
        Assert.Throws<InvalidOperationException>(() => singleThrows.AsVelo().Single());
        Assert.Equal(2, singleThrows.MoveNextCalls);
        Assert.Equal(1, singleThrows.DisposeCalls);

        TrackingEnumerable<int> predicateThrows = new(data);
        Assert.Throws<InvalidOperationException>(() =>
            predicateThrows.AsVelo().Where(static x => x == 3 ? throw new InvalidOperationException("boom") : true).ToArray());
        Assert.Equal(1, predicateThrows.DisposeCalls);

        TrackingEnumerable<int> sourceThrows = new(data, throwAtIndex: 2);
        Assert.Throws<InvalidOperationException>(() => sourceThrows.AsVelo().Select(static x => x * 2).ToArray());
        Assert.Equal(1, sourceThrows.DisposeCalls);

        TrackingEnumerable<int> asEnumerableBreak = new(data);
        foreach (int item in asEnumerableBreak.AsVelo().AsEnumerable())
        {
            if (item == 2)
            {
                break;
            }
        }
        Assert.Equal(1, asEnumerableBreak.DisposeCalls);
    }

    [Fact]
    public void LazySelectorsAndPredicates_AreNotOverEvaluated()
    {
        int[] data = [1, 2, 3, 4, 5, 6];
        InvocationCounter predicateCalls = new();
        InvocationCounter selectorCalls = new();

        int firstEven = data
            .AsVelo()
            .Select(VeloSelector.Create<int, int, CountingSelector>(new CountingSelector(selectorCalls)))
            .Where(new CountingPredicate(predicateCalls))
            .Take(2)
            .Last();

        Assert.Equal(2, firstEven);
        Assert.Equal(2, selectorCalls.Count);
        Assert.Equal(2, predicateCalls.Count);
    }

    [Fact]
    public void ReferenceIdentity_IsPreservedThroughAllOperators()
    {
        Person alice = new(1, "Eng", 10);
        Person bob = new(2, "Ops", 20);
        Person charlie = new(3, "Eng", 30);
        Person[] people = [alice, bob, charlie];

        Person[] filtered = people.AsVelo().Where(static p => p.Department == "Eng").OrderByDescending(static p => p.Score).ToArray();
        Assert.Same(charlie, filtered[0]);
        Assert.Same(alice, filtered[1]);

        Person?[] nullablePeople = people;
        Person? first = nullablePeople.AsVelo().FirstOrDefault(static p => p is not null && p.Id == 2);
        Assert.Same(bob, first);

        ILookup<string?, Person> lookup = people.AsVelo().ToLookup(static p => p.Department);
        Assert.Same(alice, lookup["Eng"].First());
        Assert.Same(charlie, lookup["Eng"].Last());
    }

    [Fact]
    public void Chunk_PreservesAllElementsAndOrderWithoutLoss()
    {
        for (int length = 0; length <= 25; length++)
        {
            int[] data = Enumerable.Range(1, length).ToArray();
            for (int size = 1; size <= 7; size++)
            {
                int[][] expected = data.Chunk(size).ToArray();
                int[][] actual = data.AsVelo().Chunk(size).ToArray();

                Assert.Equal(expected.Length, actual.Length);
                for (int i = 0; i < expected.Length; i++)
                {
                    Assert.Equal(expected[i], actual[i]);
                }

                Assert.Equal(data, actual.SelectMany(static c => c).ToArray());
            }
        }
    }

    [Fact]
    public void ConcurrentReadOnlyEnumeration_ProducesIdenticalResultsAcrossThreads()
    {
        int[] source = Enumerable.Range(1, 500).ToArray();
        VeloSequence<int, OrderedSource<int, SelectSource<int, int, WhereSource<int, ArraySource<int>, ArrayEnumerator<int>, DelegatePredicate<int>>, WhereEnumerator<int, ArrayEnumerator<int>, DelegatePredicate<int>>, IndexedDelegateSelector<int, int>>, SelectEnumerator<int, int, WhereEnumerator<int, ArrayEnumerator<int>, DelegatePredicate<int>>, IndexedDelegateSelector<int, int>>, ThenByComparer<int, int, OrderByComparer<int, int>>>, OrderedEnumerator<int, SelectSource<int, int, WhereSource<int, ArraySource<int>, ArrayEnumerator<int>, DelegatePredicate<int>>, WhereEnumerator<int, ArrayEnumerator<int>, DelegatePredicate<int>>, IndexedDelegateSelector<int, int>>, SelectEnumerator<int, int, WhereEnumerator<int, ArrayEnumerator<int>, DelegatePredicate<int>>, IndexedDelegateSelector<int, int>>, ThenByComparer<int, int, OrderByComparer<int, int>>>> query = source
            .AsVelo()
            .Where(static x => x % 3 != 0)
            .Select(static (x, idx) => (x * 2) + idx)
            .OrderByDescending(static x => x % 17)
            .ThenBy(static x => x);

        int[] expected = source
            .Where(static x => x % 3 != 0)
            .Select(static (x, idx) => (x * 2) + idx)
            .OrderByDescending(static x => x % 17)
            .ThenBy(static x => x)
            .ToArray();

        ILookup<int, int> sharedLookup = source.AsVelo().ToLookup(static x => x % 7);

        Parallel.For(0, 32, _ =>
        {
            int[] actual = query.ToArray();
            Assert.Equal(expected, actual);
            Assert.Equal(source.Where(static x => x % 7 == 3), sharedLookup[3]);
        });
    }

    [Fact]
    public void NumericBoundariesAndOverflow_MatchSystemLinq()
    {
        int[] maxInts = [int.MaxValue, 1];
        Assert.Throws<OverflowException>(() => maxInts.AsVelo().Sum());
        Assert.Throws<OverflowException>(() => maxInts.AsVelo().Sum(static x => x));
        Assert.Throws<OverflowException>(() => maxInts.AsSpan().AsVelo().Sum());

        long[] maxLongs = [long.MaxValue, 1L];
        Assert.Throws<OverflowException>(() => maxLongs.AsVelo().Sum());
        Assert.Throws<OverflowException>(() => maxLongs.AsVelo().Average());

        decimal[] maxDecimals = [decimal.MaxValue, 1m];
        Assert.Throws<OverflowException>(() => maxDecimals.AsVelo().Sum());
        Assert.Throws<OverflowException>(() => maxDecimals.AsVelo().Average());

        double[] withNaN = [3.0, double.NaN, 1.0];
        Assert.True(double.IsNaN(withNaN.AsVelo().Min()));
        Assert.Equal(Enumerable.Max(withNaN), withNaN.AsVelo().Max());
        Assert.True(double.IsNaN(new[] { double.NaN, double.NaN }.AsVelo().Max()));
        Assert.True(double.IsNaN(withNaN.AsVelo().Sum()));
        Assert.True(double.IsNaN(withNaN.AsVelo().Average()));

        float[] floatWithNaN = [3.0f, float.NaN, 1.0f];
        Assert.True(float.IsNaN(floatWithNaN.AsVelo().Min()));
        Assert.Equal(Enumerable.Max(floatWithNaN), floatWithNaN.AsVelo().Max());
        Assert.True(float.IsNaN(new[] { float.NaN, float.NaN }.AsVelo().Max()));
    }

    [Fact]
    public void AssumeSortedAscending_ReturnsMinimumWithoutFullScan()
    {
        int[] sorted = [5, 10, 20, 30];
        InvocationCounter counter = new();

        int min = sorted
            .AsVelo()
            .Select(VeloSelector.Create<int, int, CountingSelector>(new CountingSelector(counter)))
            .AssumeSortedAscending()
            .Min();

        Assert.Equal(5, min);
        Assert.Equal(1, counter.Count);
    }
}
