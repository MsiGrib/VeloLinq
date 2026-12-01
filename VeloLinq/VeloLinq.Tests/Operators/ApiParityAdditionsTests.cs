using VeloLinq.Extensions;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Sources;

namespace VeloLinq.Tests.Operators;

public sealed class ApiParityAdditionsTests
{
    private sealed record NumericRow(
        int? Int32,
        long? Int64,
        float? Single,
        double? Double,
        decimal? Decimal);

    [Fact]
    public void AsEnumerable_ExposesDeferredIEnumerable()
    {
        int enumerations = 0;
        IEnumerable<int> Source()
        {
            enumerations++;
            yield return 1;
            yield return 2;
            yield return 3;
        }

        VeloSequence<int, EnumerableSource<int>, EnumerableEnumerator<int>> velo = Source().AsVelo();
        IEnumerable<int> enumerable = velo.AsEnumerable();

        Assert.Equal(0, enumerations);
        Assert.Equal([1, 2, 3], enumerable.ToArray());
        Assert.Equal(1, enumerations);
    }

    [Fact]
    public void Sum_NullableInt32SourceOverloadMatchesSystemLinq()
    {
        int?[] values = [1, null, 2, 3];
        Assert.Equal(Enumerable.Sum(values), values.AsVelo().Sum());
        Assert.Equal(6, values.AsVelo().Sum());
    }

    [Fact]
    public void Sum_NullableInt64SourceOverloadMatchesSystemLinq()
    {
        long?[] values = [1L, null, 2L, 3L];
        Assert.Equal(Enumerable.Sum(values), values.AsVelo().Sum());
    }

    [Fact]
    public void Sum_NullableSingleSourceOverloadMatchesSystemLinq()
    {
        float?[] values = [1f, null, 2.5f];
        Assert.Equal(Enumerable.Sum(values), values.AsVelo().Sum());
    }

    [Fact]
    public void Sum_NullableDoubleSourceOverloadMatchesSystemLinq()
    {
        double?[] values = [1d, null, 2.5d];
        Assert.Equal(Enumerable.Sum(values), values.AsVelo().Sum());
    }

    [Fact]
    public void Sum_NullableDecimalSourceOverloadMatchesSystemLinq()
    {
        decimal?[] values = [1m, null, 2.5m];
        Assert.Equal(Enumerable.Sum(values), values.AsVelo().Sum());
    }

    [Fact]
    public void Sum_NullableInt32SelectorOverloadMatchesSystemLinq()
    {
        NumericRow[] rows = [new(1, 1, 1, 1, 1), new(null, null, null, null, null), new(3, 3, 3, 3, 3)];
        Assert.Equal(Enumerable.Sum(rows, static x => x.Int32), rows.AsVelo().Sum(static x => x.Int32));
    }

    [Fact]
    public void Sum_NullableInt64SelectorOverloadMatchesSystemLinq()
    {
        NumericRow[] rows = [new(1, 1, 1, 1, 1), new(null, null, null, null, null), new(3, 3, 3, 3, 3)];
        Assert.Equal(Enumerable.Sum(rows, static x => x.Int64), rows.AsVelo().Sum(static x => x.Int64));
    }

    [Fact]
    public void Sum_NullableSingleSelectorOverloadMatchesSystemLinq()
    {
        NumericRow[] rows = [new(1, 1, 1, 1, 1), new(null, null, null, null, null), new(3, 3, 3, 3, 3)];
        Assert.Equal(Enumerable.Sum(rows, static x => x.Single), rows.AsVelo().Sum(static x => x.Single));
    }

    [Fact]
    public void Sum_NullableDoubleSelectorOverloadMatchesSystemLinq()
    {
        NumericRow[] rows = [new(1, 1, 1, 1, 1), new(null, null, null, null, null), new(3, 3, 3, 3, 3)];
        Assert.Equal(Enumerable.Sum(rows, static x => x.Double), rows.AsVelo().Sum(static x => x.Double));
    }

    [Fact]
    public void Sum_NullableDecimalSelectorOverloadMatchesSystemLinq()
    {
        NumericRow[] rows = [new(1, 1, 1, 1, 1), new(null, null, null, null, null), new(3, 3, 3, 3, 3)];
        Assert.Equal(Enumerable.Sum(rows, static x => x.Decimal), rows.AsVelo().Sum(static x => x.Decimal));
    }

    [Fact]
    public void Average_NullableInt32SourceOverloadMatchesSystemLinq()
    {
        int?[] values = [1, null, 2, 3];
        Assert.Equal(Enumerable.Average(values), values.AsVelo().Average());
    }

    [Fact]
    public void Average_NullableInt64SourceOverloadMatchesSystemLinq()
    {
        long?[] values = [1L, null, 2L, 3L];
        Assert.Equal(Enumerable.Average(values), values.AsVelo().Average());
    }

    [Fact]
    public void Average_NullableSingleSourceOverloadMatchesSystemLinq()
    {
        float?[] values = [1f, null, 2.5f];
        Assert.Equal(Enumerable.Average(values), values.AsVelo().Average());
    }

    [Fact]
    public void Average_NullableDoubleSourceOverloadMatchesSystemLinq()
    {
        double?[] values = [1d, null, 2.5d];
        Assert.Equal(Enumerable.Average(values), values.AsVelo().Average());
    }

    [Fact]
    public void Average_NullableDecimalSourceOverloadMatchesSystemLinq()
    {
        decimal?[] values = [1m, null, 2.5m];
        Assert.Equal(Enumerable.Average(values), values.AsVelo().Average());
    }

    [Fact]
    public void Average_NullableInt32SelectorOverloadMatchesSystemLinq()
    {
        NumericRow[] rows = [new(1, 1, 1, 1, 1), new(null, null, null, null, null), new(3, 3, 3, 3, 3)];
        Assert.Equal(Enumerable.Average(rows, static x => x.Int32), rows.AsVelo().Average(static x => x.Int32));
    }

    [Fact]
    public void Average_NullableInt64SelectorOverloadMatchesSystemLinq()
    {
        NumericRow[] rows = [new(1, 1, 1, 1, 1), new(null, null, null, null, null), new(3, 3, 3, 3, 3)];
        Assert.Equal(Enumerable.Average(rows, static x => x.Int64), rows.AsVelo().Average(static x => x.Int64));
    }

    [Fact]
    public void Average_NullableSingleSelectorOverloadMatchesSystemLinq()
    {
        NumericRow[] rows = [new(1, 1, 1, 1, 1), new(null, null, null, null, null), new(3, 3, 3, 3, 3)];
        Assert.Equal(Enumerable.Average(rows, static x => x.Single), rows.AsVelo().Average(static x => x.Single));
    }

    [Fact]
    public void Average_NullableDoubleSelectorOverloadMatchesSystemLinq()
    {
        NumericRow[] rows = [new(1, 1, 1, 1, 1), new(null, null, null, null, null), new(3, 3, 3, 3, 3)];
        Assert.Equal(Enumerable.Average(rows, static x => x.Double), rows.AsVelo().Average(static x => x.Double));
    }

    [Fact]
    public void Average_NullableDecimalSelectorOverloadMatchesSystemLinq()
    {
        NumericRow[] rows = [new(1, 1, 1, 1, 1), new(null, null, null, null, null), new(3, 3, 3, 3, 3)];
        Assert.Equal(Enumerable.Average(rows, static x => x.Decimal), rows.AsVelo().Average(static x => x.Decimal));
    }

    [Fact]
    public void NullableAggregates_HandleEmptyAndAllNullSourcesLikeSystemLinq()
    {
        int?[] empty = [];
        int?[] allNull = [null, null];

        Assert.Equal(Enumerable.Sum(empty), empty.AsVelo().Sum());
        Assert.Equal(Enumerable.Sum(allNull), allNull.AsVelo().Sum());
        Assert.Null(empty.AsVelo().Average());
        Assert.Null(allNull.AsVelo().Average());
    }

    [Fact]
    public void NullableSum_UsesCheckedIntegerArithmetic()
    {
        int?[] values = [int.MaxValue, 1];
        Assert.Throws<OverflowException>(() => values.AsVelo().Sum());
    }

    [Fact]
    public void NullableAverage_UsesCheckedIntegralAccumulatorWhereRequired()
    {
        int?[] values = [int.MaxValue, int.MaxValue, int.MaxValue];
        Assert.Equal(Enumerable.Average(values), values.AsVelo().Average());
    }

    [Fact]
    public void NullableAverageLong_ThrowsWhenTheInt64AccumulatorOverflows()
    {
        long?[] values = [long.MaxValue, 1L];
        Assert.Throws<OverflowException>(() => Enumerable.Average(values));
        Assert.Throws<OverflowException>(() => values.AsVelo().Average());
    }

    [Fact]
    public void NullableSelectorAggregates_RejectNullSelectorsForEveryNumericType()
    {
        NumericRow[] rows = [new(1, 1, 1, 1, 1)];
        VeloSequence<NumericRow, ArraySource<NumericRow>, ArrayEnumerator<NumericRow>> source = rows.AsVelo();

        Assert.Throws<ArgumentNullException>(() => source.Sum((Func<NumericRow, int?>)null!));
        Assert.Throws<ArgumentNullException>(() => source.Sum((Func<NumericRow, long?>)null!));
        Assert.Throws<ArgumentNullException>(() => source.Sum((Func<NumericRow, float?>)null!));
        Assert.Throws<ArgumentNullException>(() => source.Sum((Func<NumericRow, double?>)null!));
        Assert.Throws<ArgumentNullException>(() => source.Sum((Func<NumericRow, decimal?>)null!));

        Assert.Throws<ArgumentNullException>(() => source.Average((Func<NumericRow, int?>)null!));
        Assert.Throws<ArgumentNullException>(() => source.Average((Func<NumericRow, long?>)null!));
        Assert.Throws<ArgumentNullException>(() => source.Average((Func<NumericRow, float?>)null!));
        Assert.Throws<ArgumentNullException>(() => source.Average((Func<NumericRow, double?>)null!));
        Assert.Throws<ArgumentNullException>(() => source.Average((Func<NumericRow, decimal?>)null!));
    }


    [Fact]
    public void NullableSingleSum_UsesDoubleAccumulatorLikeSystemLinq()
    {
        float?[] values = [float.MaxValue, float.MaxValue, -float.MaxValue];
        Assert.Equal(Enumerable.Sum(values), values.AsVelo().Sum());
    }

    [Fact]
    public void NullableLongSum_ThrowsOnOverflowLikeSystemLinq()
    {
        long?[] values = [long.MaxValue, 1L];
        Assert.Throws<OverflowException>(() => Enumerable.Sum(values));
        Assert.Throws<OverflowException>(() => values.AsVelo().Sum());
    }

    [Fact]
    public void NullableDecimalSum_ThrowsOnOverflowLikeSystemLinq()
    {
        decimal?[] values = [decimal.MaxValue, 1m];
        Assert.Throws<OverflowException>(() => Enumerable.Sum(values));
        Assert.Throws<OverflowException>(() => values.AsVelo().Sum());
    }


    [Fact]
    public void NonNullableSingleSum_UsesDoubleAccumulatorLikeSystemLinq()
    {
        float[] values = [float.MaxValue, float.MaxValue, -float.MaxValue];

        Assert.Equal(Enumerable.Sum(values), values.AsVelo().Sum());
        Assert.Equal(Enumerable.Sum(values, static value => value),
            values.AsVelo().Sum(static value => value));
    }

    [Fact]
    public void NonNullableLongAverage_UsesCheckedLongAccumulatorLikeSystemLinq()
    {
        long[] values = [long.MaxValue, 1L];

        Assert.Throws<OverflowException>(() => Enumerable.Average(values));
        Assert.Throws<OverflowException>(() => values.AsVelo().Average());
        Assert.Throws<OverflowException>(() => Enumerable.Average(values, static value => value));
        Assert.Throws<OverflowException>(() => values.AsVelo().Average(static value => value));
    }

    [Fact]
    public void MinMax_WithComparer_IgnoresNullReferenceElementsLikeSystemLinq()
    {
        string?[] values = [null, "pear", "Apple", null, "banana"];

        Assert.Equal(Enumerable.Min(values, StringComparer.OrdinalIgnoreCase),
            values.AsVelo().Min(StringComparer.OrdinalIgnoreCase));
        Assert.Equal(Enumerable.Max(values, StringComparer.OrdinalIgnoreCase),
            values.AsVelo().Max(StringComparer.OrdinalIgnoreCase));

        string?[] onlyNull = [null, null];
        Assert.Null(onlyNull.AsVelo().Min(StringComparer.Ordinal));
        Assert.Null(onlyNull.AsVelo().Max(StringComparer.Ordinal));
    }

    [Fact]
    public void MinMax_WithComparer_ThrowForEmptyNonNullableValueSequence()
    {
        int[] values = [];

        Assert.Throws<InvalidOperationException>(() => Enumerable.Min(values, Comparer<int>.Default));
        Assert.Throws<InvalidOperationException>(() => values.AsVelo().Min(Comparer<int>.Default));
        Assert.Throws<InvalidOperationException>(() => Enumerable.Max(values, Comparer<int>.Default));
        Assert.Throws<InvalidOperationException>(() => values.AsVelo().Max(Comparer<int>.Default));
    }

    [Fact]
    public void Min_WithComparerMatchesSystemLinq()
    {
        string[] values = ["pear", "Apple", "banana"];
        Assert.Equal(Enumerable.Min(values, StringComparer.OrdinalIgnoreCase),
            values.AsVelo().Min(StringComparer.OrdinalIgnoreCase));
    }

    [Fact]
    public void Max_WithComparerMatchesSystemLinq()
    {
        string[] values = ["pear", "Apple", "banana"];
        Assert.Equal(Enumerable.Max(values, StringComparer.OrdinalIgnoreCase),
            values.AsVelo().Max(StringComparer.OrdinalIgnoreCase));
    }

    [Fact]
    public void MinMax_WithComparer_ReturnDefaultForEmptyReferenceSequence()
    {
        string[] values = [];
        Assert.Equal(Enumerable.Min(values, StringComparer.Ordinal), values.AsVelo().Min(StringComparer.Ordinal));
        Assert.Equal(Enumerable.Max(values, StringComparer.Ordinal), values.AsVelo().Max(StringComparer.Ordinal));
    }

    [Fact]
    public void ToDictionary_KeyValuePairDefaultComparerOverloadMatchesSystemLinq()
    {
        KeyValuePair<string, int>[] values = [new("a", 1), new("b", 2)];
        Assert.Equal(Enumerable.ToDictionary(values), values.AsVelo().ToDictionary());
    }

    [Fact]
    public void ToDictionary_KeyValuePairComparerOverloadMatchesSystemLinq()
    {
        KeyValuePair<string, int>[] values = [new("a", 1), new("B", 2)];
        var expected = Enumerable.ToDictionary(values, StringComparer.OrdinalIgnoreCase);
        var actual = values.AsVelo().ToDictionary(StringComparer.OrdinalIgnoreCase);
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void ToDictionary_ValueTupleDefaultComparerOverloadMatchesSystemLinq()
    {
        (string Key, int Value)[] values = [("a", 1), ("b", 2)];
        Assert.Equal(Enumerable.ToDictionary(values), values.AsVelo().ToDictionary());
    }

    [Fact]
    public void ToDictionary_ValueTupleComparerOverloadMatchesSystemLinq()
    {
        (string Key, int Value)[] values = [("a", 1), ("B", 2)];
        var expected = Enumerable.ToDictionary(values, StringComparer.OrdinalIgnoreCase);
        var actual = values.AsVelo().ToDictionary(StringComparer.OrdinalIgnoreCase);
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void ToDictionary_KeyValuePairAndValueTupleOverloadsRejectDuplicateKeys()
    {
        KeyValuePair<string, int>[] pairs = [new("a", 1), new("a", 2)];
        (string Key, int Value)[] tuples = [("a", 1), ("a", 2)];

        Assert.Throws<ArgumentException>(() => pairs.AsVelo().ToDictionary());
        Assert.Throws<ArgumentException>(() => pairs.AsVelo().ToDictionary(StringComparer.Ordinal));
        Assert.Throws<ArgumentException>(() => tuples.AsVelo().ToDictionary());
        Assert.Throws<ArgumentException>(() => tuples.AsVelo().ToDictionary(StringComparer.Ordinal));
    }

    [Fact]
    public void ToDictionary_KeyValuePairAndValueTupleOverloadsRejectNullKeys()
    {
        KeyValuePair<string, int>[] pairs = [new(null!, 1)];
        (string Key, int Value)[] tuples = [(null!, 1)];

        Assert.Throws<ArgumentNullException>(() => pairs.AsVelo().ToDictionary());
        Assert.Throws<ArgumentNullException>(() => tuples.AsVelo().ToDictionary());
    }
}
