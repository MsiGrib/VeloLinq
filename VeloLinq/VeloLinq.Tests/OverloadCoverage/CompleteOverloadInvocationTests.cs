using VeloLinq.Extensions;
using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Tests.Shared;

namespace VeloLinq.Tests.OverloadCoverage;

/// <summary>
/// Explicitly invokes every public method and overload family on VeloExtensions,
/// VeloSequence, and VeloSpanSequence that is not covered by specialized suites.
/// </summary>
public sealed class CompleteOverloadInvocationTests
{
    private readonly struct GreaterThanTwo : IPredicate<int>
    {
        public bool Invoke(int value)
            => value > 2;
    }

    private readonly struct LessThanFour : IPredicate<int>
    {
        public bool Invoke(int value)
            => value < 4;
    }

    private readonly struct ToDecimalSelector : ISelector<int, decimal>
    {
        public decimal Invoke(int value)
            => value * 1.5m;
    }

    [Fact]
    public void FilteringAndProjection_AllOverloadsWorkAndMatchLinq()
    {
        int[] values = [1, 2, 3, 4, 5];

        // Where: struct, Func, indexed Func
        Assert.Equal([3, 4, 5], values.AsVelo().Where(new GreaterThanTwo()).ToArray());
        Assert.Equal([3, 4, 5], values.AsVelo().Where(static x => x > 2).ToArray());
        Assert.Equal([1, 3, 5], values.AsVelo().Where(static (_, i) => i % 2 == 0).ToArray());

        // Select: VeloSelector, ISelector, Func, indexed Func
        ISelector<int, int> interfaceSelector = new MultiplyByTwo();
        Assert.Equal([2, 4, 6, 8, 10], values.AsVelo().Select(VeloSelector.Create<int, int, MultiplyByTwo>(new MultiplyByTwo())).ToArray());
        Assert.Equal([2, 4, 6, 8, 10], values.AsVelo().Select(interfaceSelector).ToArray());
        Assert.Equal([3, 6, 9, 12, 15], values.AsVelo().Select(static x => x * 3).ToArray());
        Assert.Equal([0, 2, 6, 12, 20], values.AsVelo().Select(static (x, i) => x * i).ToArray());

        // SelectMany: all 4 overloads (including indexed + resultSelector)
        Assert.Equal([1, 10, 2, 20], new[] { 1, 2 }.AsVelo().SelectMany(static x => new[] { x, x * 10 }).ToArray());
        Assert.Equal([0, 1, 1, 2], new[] { 1, 2 }.AsVelo().SelectMany(static (x, i) => new[] { i, x }).ToArray());
        Assert.Equal(["1:10", "2:20"], new[] { 1, 2 }.AsVelo().SelectMany(static x => new[] { x * 10 }, static (o, c) => $"{o}:{c}").ToArray());
        Assert.Equal(["1:0", "2:1"], new[] { 1, 2 }.AsVelo().SelectMany(static (_, i) => new[] { i }, static (o, c) => $"{o}:{c}").ToArray());
    }

    [Fact]
    public void PartitioningCombiningAndSet_AllOverloadsWorkAndMatchLinq()
    {
        int[] values = [1, 2, 3, 4, 5];

        // SkipWhile & TakeWhile: struct, Func, indexed Func
        Assert.Equal([4, 5], values.AsVelo().SkipWhile(new LessThanFour()).ToArray());
        Assert.Equal([4, 5], values.AsVelo().SkipWhile(static x => x < 4).ToArray());
        Assert.Equal([3, 4, 5], values.AsVelo().SkipWhile(static (_, i) => i < 2).ToArray());

        Assert.Equal([1, 2, 3], values.AsVelo().TakeWhile(new LessThanFour()).ToArray());
        Assert.Equal([1, 2, 3], values.AsVelo().TakeWhile(static x => x < 4).ToArray());
        Assert.Equal([1, 2], values.AsVelo().TakeWhile(static (_, i) => i < 2).ToArray());

        // Append, Prepend, Concat (Velo+Velo & Velo+IEnumerable), DefaultIfEmpty
        Assert.Equal([1, 2, 3, 4, 5, 9], values.AsVelo().Append(9).ToArray());
        Assert.Equal([0, 1, 2, 3, 4, 5], values.AsVelo().Prepend(0).ToArray());
        Assert.Equal([1, 2, 3, 4, 5, 6, 7], values.AsVelo().Concat(new[] { 6, 7 }.AsVelo()).ToArray());
        Assert.Equal([1, 2, 3, 4, 5, 6, 7], values.AsVelo().Concat((IEnumerable<int>)[6, 7]).ToArray());
        Assert.Equal([99], Array.Empty<int>().AsVelo().DefaultIfEmpty(99).ToArray());
        Assert.Equal([1, 2, 3, 4, 5], values.AsVelo().DefaultIfEmpty(99).ToArray());

        // Union (Velo+Velo & Velo+IEnumerable with comparer)
        string[] s1 = ["a", "B"];
        string[] s2 = ["b", "c"];
        Assert.Equal(["a", "B", "c"], s1.AsVelo().Union(s2.AsVelo(), StringComparer.OrdinalIgnoreCase).ToArray());
        Assert.Equal(["a", "B", "c"], s1.AsVelo().Union((IEnumerable<string>)s2, StringComparer.OrdinalIgnoreCase).ToArray());

        // Contains with comparer & SequenceEqual with comparer across all 3 overloads
        Assert.True(s1.AsVelo().Contains("b", StringComparer.OrdinalIgnoreCase));
        Assert.False(s1.AsVelo().Contains("b", StringComparer.Ordinal));
        Assert.True(s1.AsVelo().SequenceEqual((IEnumerable<string>)["A", "b"], StringComparer.OrdinalIgnoreCase));
        Assert.True(s1.AsVelo().SequenceEqual(new[] { "A", "b" }.AsVelo(), StringComparer.OrdinalIgnoreCase));
        Assert.True(s1.AsSpan().AsVelo().SequenceEqual(["A", "b"], StringComparer.OrdinalIgnoreCase));

        // ToHashSet with comparer (VeloSequence & VeloSpanSequence)
        var seqSet = s1.AsVelo().ToHashSet(StringComparer.OrdinalIgnoreCase);
        var spanSet = s1.AsSpan().AsVelo().ToHashSet(StringComparer.OrdinalIgnoreCase);
        bool seqContainsUpperA = seqSet.Contains("A");
        bool spanContainsUpperA = spanSet.Contains("A");
        Assert.True(seqContainsUpperA);
        Assert.True(spanContainsUpperA);
    }

    [Fact]
    public void Zip_AllEightOverloadsWorkAndMatchSystemLinq()
    {
        int[] a = [1, 2, 3];
        string[] b = ["x", "y"];
        char[] c = ['!', '?'];

        Assert.Equal(a.Zip(b), a.AsVelo().Zip(b.AsVelo()).ToArray());
        Assert.Equal(a.Zip(b), a.AsVelo().Zip((IEnumerable<string>)b).ToArray());
        Assert.Equal(a.Zip(b, static (x, y) => $"{x}{y}"), a.AsVelo().Zip(b.AsVelo(), static (x, y) => $"{x}{y}").ToArray());
        Assert.Equal(a.Zip(b, static (x, y) => $"{x}{y}"), a.AsVelo().Zip((IEnumerable<string>)b, static (x, y) => $"{x}{y}").ToArray());

        Assert.Equal(a.Zip(b, c), a.AsVelo().Zip(b.AsVelo(), c.AsVelo()).ToArray());
        Assert.Equal(a.Zip(b, c), a.AsVelo().Zip((IEnumerable<string>)b, (IEnumerable<char>)c).ToArray());
        Assert.Equal(
            a.Zip(b, c).Select(static t => $"{t.First}:{t.Second}:{t.Third}"),
            a.AsVelo().Zip(b.AsVelo(), c.AsVelo(), static (x, y, z) => $"{x}:{y}:{z}").ToArray());
        Assert.Equal(
            a.Zip(b, c).Select(static t => $"{t.First}:{t.Second}:{t.Third}"),
            a.AsVelo().Zip((IEnumerable<string>)b, (IEnumerable<char>)c, static (x, y, z) => $"{x}:{y}:{z}").ToArray());
    }

    [Fact]
    public void OrderingGroupingJoinsAndComparers_AllOverloadsWork()
    {
        string[] words = ["b", "A", "c", "a"];
        Assert.Equal(words.Order(StringComparer.OrdinalIgnoreCase), words.AsVelo().Order(StringComparer.OrdinalIgnoreCase).ToArray());
        Assert.Equal(words.OrderDescending(StringComparer.OrdinalIgnoreCase), words.AsVelo().OrderDescending(StringComparer.OrdinalIgnoreCase).ToArray());

        (string Key, int Num)[] items = [("b", 2), ("a", 1), ("A", 2), ("a", 0)];
        Assert.Equal(
            items.OrderBy(static x => x.Key, StringComparer.OrdinalIgnoreCase).ThenByDescending(static x => x.Num),
            items.AsVelo().OrderBy(static x => x.Key, StringComparer.OrdinalIgnoreCase).ThenByDescending(static x => x.Num).ToArray());
        Assert.Equal(
            items.OrderByDescending(static x => x.Key, StringComparer.OrdinalIgnoreCase).ThenBy(static x => x.Num),
            items.AsVelo().OrderByDescending(static x => x.Key, StringComparer.OrdinalIgnoreCase).ThenBy(static x => x.Num).ToArray());

        // GroupBy with comparer across all 4 overloads
        Assert.Equal(2, items.AsVelo().GroupBy(static x => x.Key, StringComparer.OrdinalIgnoreCase).Count());
        Assert.Equal(2, items.AsVelo().GroupBy(static x => x.Key, static x => x.Num, StringComparer.OrdinalIgnoreCase).Count());
        Assert.Equal(
            items.GroupBy(static x => x.Key, static (k, g) => $"{k}:{g.Count()}", StringComparer.OrdinalIgnoreCase),
            items.AsVelo().GroupBy(static x => x.Key, static (k, g) => $"{k}:{g.Count()}", StringComparer.OrdinalIgnoreCase).ToArray());
        Assert.Equal(
            items.GroupBy(static x => x.Key, static x => x.Num, static (k, g) => $"{k}:{g.Sum()}", StringComparer.OrdinalIgnoreCase),
            items.AsVelo().GroupBy(static x => x.Key, static x => x.Num, static (k, g) => $"{k}:{g.Sum()}", StringComparer.OrdinalIgnoreCase).ToArray());

        // ToLookup both overloads with comparer
        ILookup<string, int> lookup = items.AsVelo().ToLookup(static x => x.Key, static x => x.Num, StringComparer.OrdinalIgnoreCase);
        Assert.Equal([1, 2, 0], lookup["A"]);

        // MinBy / MaxBy with comparer (VeloSequence & VeloSpanSequence)
        Assert.Equal(("b", 2), items.AsVelo().MaxBy(static x => x.Key, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(("a", 1), items.AsVelo().MinBy(static x => x.Key, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(("b", 2), items.AsSpan().AsVelo().MaxBy(static x => x.Key, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(("a", 1), items.AsSpan().AsVelo().MinBy(static x => x.Key, StringComparer.OrdinalIgnoreCase));
    }

    [Fact]
    public void NumericTerminalsAndSpanOverloads_AllOverloadsWork()
    {
        int[] nums = [1, 2, 3, 4];
        ISelector<int, decimal> interfaceDecimalSelector = new ToDecimalSelector();
        var structDecimalSelector = VeloSelector.Create<int, decimal, ToDecimalSelector>(new ToDecimalSelector());

        // Sum overloads (VeloSequence + VeloSpanSequence)
        Assert.Equal(15m, nums.AsVelo().Sum(structDecimalSelector));
        Assert.Equal(15m, nums.AsVelo().Sum(interfaceDecimalSelector));
        Assert.Equal(15m, nums.AsSpan().AsVelo().Sum(structDecimalSelector));
        Assert.Equal(15m, nums.AsSpan().AsVelo().Sum(interfaceDecimalSelector));

        // Average non-nullable source + selector overloads on VeloSequence
        Assert.Equal(2.5, nums.AsVelo().Average());
        Assert.Equal(2.5, new long[] { 1, 2, 3, 4 }.AsVelo().Average());
        Assert.Equal(2.5f, new float[] { 1, 2, 3, 4 }.AsVelo().Average());
        Assert.Equal(2.5, new double[] { 1, 2, 3, 4 }.AsVelo().Average());
        Assert.Equal(2.5m, new decimal[] { 1, 2, 3, 4 }.AsVelo().Average());

        Assert.Equal(2.5, nums.AsVelo().Average(static x => x));
        Assert.Equal(2.5, nums.AsVelo().Average(static x => (long)x));
        Assert.Equal(2.5f, nums.AsVelo().Average(static x => (float)x));
        Assert.Equal(2.5, nums.AsVelo().Average(static x => (double)x));
        Assert.Equal(2.5m, nums.AsVelo().Average(static x => (decimal)x));

        // Span ToDictionary (2 & 3 arg with comparer) & Span Contains
        ReadOnlySpan<string> keys = ["a", "b"];
        var dict1 = keys.AsVelo().ToDictionary(static k => k, StringComparer.OrdinalIgnoreCase);
        var dict2 = keys.AsVelo().ToDictionary(static k => k, static k => k.Length, StringComparer.OrdinalIgnoreCase);
        Assert.Equal("a", dict1["A"]);
        Assert.Equal(1, dict2["B"]);
        Assert.True(keys.AsVelo().Contains("a"));
        Assert.False(keys.AsVelo().Contains("z"));
    }

    [Fact]
    public void JoinsElementAtAndStructPredicates_AllOverloadsWork()
    {
        int[] nums = [1, 2, 3, 4];
        int[] empty = [];

        // Struct IPredicate<T> overloads on VeloSequence terminals
        Assert.True(nums.AsVelo().Any(new GreaterThanTwo()));
        Assert.False(nums.AsVelo().All(new GreaterThanTwo()));
        Assert.Equal(2, nums.AsVelo().Count(new GreaterThanTwo()));
        Assert.Equal(2L, nums.AsVelo().LongCount(new GreaterThanTwo()));
        Assert.Equal(3, nums.AsVelo().First(new GreaterThanTwo()));
        Assert.Equal(-1, empty.AsVelo().FirstOrDefault(new GreaterThanTwo(), -1));
        Assert.Equal(4, nums.AsVelo().Last(new GreaterThanTwo()));
        Assert.Equal(-1, empty.AsVelo().LastOrDefault(new GreaterThanTwo(), -1));
        Assert.Equal(3, new[] { 1, 3 }.AsVelo().Single(new GreaterThanTwo()));
        Assert.Equal(-1, empty.AsVelo().SingleOrDefault(new GreaterThanTwo(), -1));

        // ElementAt & ElementAtOrDefault (int & Index)
        Assert.Equal(2, nums.AsVelo().ElementAt(1));
        Assert.Equal(4, nums.AsVelo().ElementAt(^1));
        Assert.Equal(-1, nums.AsVelo().ElementAtOrDefault(99, -1));
        Assert.Equal(-1, nums.AsVelo().ElementAtOrDefault(^99, -1));
        Assert.Equal(2, nums.AsSpan().AsVelo().ElementAt(1));
        Assert.Equal(-1, nums.AsSpan().AsVelo().ElementAtOrDefault(99, -1));

        // All Join / GroupJoin / LeftJoin / RightJoin / FullJoin overloads with comparer
        string[] outer = ["a", "b"];
        string[] inner = ["A", "c"];
        StringComparer cmp = StringComparer.OrdinalIgnoreCase;

        Assert.Equal([("a", "A")], outer.AsVelo().Join(inner.AsVelo(), static x => x, static y => y, cmp).ToArray());
        Assert.Equal([("a", "A")], outer.AsVelo().Join((IEnumerable<string>)inner, static x => x, static y => y, cmp).ToArray());
        Assert.Equal(["a:A"], outer.AsVelo().Join(inner.AsVelo(), static x => x, static y => y, static (x, y) => $"{x}:{y}", cmp).ToArray());
        Assert.Equal(["a:A"], outer.AsVelo().Join((IEnumerable<string>)inner, static x => x, static y => y, static (x, y) => $"{x}:{y}", cmp).ToArray());

        Assert.Equal(2, outer.AsVelo().GroupJoin(inner.AsVelo(), static x => x, static y => y, cmp).Count());
        Assert.Equal(2, outer.AsVelo().GroupJoin((IEnumerable<string>)inner, static x => x, static y => y, cmp).Count());
        Assert.Equal(["a:1", "b:0"], outer.AsVelo().GroupJoin(inner.AsVelo(), static x => x, static y => y, static (x, ys) => $"{x}:{ys.Count()}", cmp).ToArray());
        Assert.Equal(["a:1", "b:0"], outer.AsVelo().GroupJoin((IEnumerable<string>)inner, static x => x, static y => y, static (x, ys) => $"{x}:{ys.Count()}", cmp).ToArray());

        Assert.Equal([("a", "A"), ("b", null)], outer.AsVelo().LeftJoin(inner.AsVelo(), static x => x, static y => y, cmp).ToArray());
        Assert.Equal([("a", "A"), ("b", null)], outer.AsVelo().LeftJoin((IEnumerable<string>)inner, static x => x, static y => y, cmp).ToArray());
        Assert.Equal(["a:A", "b:"], outer.AsVelo().LeftJoin(inner.AsVelo(), static x => x, static y => y, static (x, y) => $"{x}:{y}", cmp).ToArray());
        Assert.Equal(["a:A", "b:"], outer.AsVelo().LeftJoin((IEnumerable<string>)inner, static x => x, static y => y, static (x, y) => $"{x}:{y}", cmp).ToArray());

        Assert.Equal([("a", "A"), (null, "c")], outer.AsVelo().RightJoin(inner.AsVelo(), static x => x, static y => y, cmp).ToArray());
        Assert.Equal([("a", "A"), (null, "c")], outer.AsVelo().RightJoin((IEnumerable<string>)inner, static x => x, static y => y, cmp).ToArray());
        Assert.Equal(["a:A", ":c"], outer.AsVelo().RightJoin(inner.AsVelo(), static x => x, static y => y, static (x, y) => $"{x}:{y}", cmp).ToArray());
        Assert.Equal(["a:A", ":c"], outer.AsVelo().RightJoin((IEnumerable<string>)inner, static x => x, static y => y, static (x, y) => $"{x}:{y}", cmp).ToArray());

        Assert.Equal([("a", "A"), ("b", null), (null, "c")], outer.AsVelo().FullJoin(inner.AsVelo(), static x => x, static y => y, cmp).ToArray());
        Assert.Equal([("a", "A"), ("b", null), (null, "c")], outer.AsVelo().FullJoin((IEnumerable<string>)inner, static x => x, static y => y, cmp).ToArray());
        Assert.Equal(["a:A", "b:", ":c"], outer.AsVelo().FullJoin(inner.AsVelo(), static x => x, static y => y, static (x, y) => $"{x}:{y}", cmp).ToArray());
        Assert.Equal(["a:A", "b:", ":c"], outer.AsVelo().FullJoin((IEnumerable<string>)inner, static x => x, static y => y, static (x, y) => $"{x}:{y}", cmp).ToArray());
    }
}
