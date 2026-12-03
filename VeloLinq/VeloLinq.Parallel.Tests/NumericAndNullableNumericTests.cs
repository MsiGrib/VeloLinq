using VeloLinq.Extensions;
using VeloLinq.Interfaces;
using VeloLinq.Parallel.Tests.Shared;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Parallel.Tests;

public sealed class NumericAndNullableNumericTests
{
    [Fact]
    public void Sum_AllOverloads_MatchPlinq()
    {
        int[] ints = Enumerable.Range(1, 1000).ToArray();
        long[] longs = ints.Select(static x => (long)x).ToArray();
        float[] floats = ints.Select(static x => x * 0.25f).ToArray();
        double[] doubles = ints.Select(static x => x * 0.25d).ToArray();
        decimal[] decimals = ints.Select(static x => x * 0.25m).ToArray();

        Assert.Equal(ints.AsParallel().Sum(), ints.AsVeloParallel().Sum());
        Assert.Equal(longs.AsParallel().Sum(), longs.AsVeloParallel().Sum());
        Assert.Equal(floats.AsParallel().Sum(), floats.AsVeloParallel().Sum(), 1e-3f);
        Assert.Equal(doubles.AsParallel().Sum(), doubles.AsVeloParallel().Sum(), 1e-6);
        Assert.Equal(decimals.AsParallel().Sum(), decimals.AsVeloParallel().Sum());

        Assert.Equal(ints.AsParallel().Sum(static x => x * 2), ints.AsVeloParallel().Sum(static x => x * 2));
        Assert.Equal(ints.AsParallel().Sum(static x => (long)x * 2), ints.AsVeloParallel().Sum(static x => (long)x * 2));
        Assert.Equal(ints.AsParallel().Sum(static x => x * 0.5f), ints.AsVeloParallel().Sum(static x => x * 0.5f), 1e-3f);
        Assert.Equal(ints.AsParallel().Sum(static x => x * 0.5d), ints.AsVeloParallel().Sum(static x => x * 0.5d), 1e-6);
        Assert.Equal(ints.AsParallel().Sum(static x => x * 0.5m), ints.AsVeloParallel().Sum(static x => x * 0.5m));

        // Nullable direct & selector
        int?[] nInts = [1, null, 3, 4, null, 10];
        long?[] nLongs = [1L, null, 3L, 4L];
        float?[] nFloats = [1.5f, null, 2.5f];
        double?[] nDoubles = [1.5, null, 2.5];
        decimal?[] nDecimals = [1.5m, null, 2.5m];

        Assert.Equal(nInts.AsParallel().Sum(), nInts.AsVeloParallel().Sum());
        Assert.Equal(nLongs.AsParallel().Sum(), nLongs.AsVeloParallel().Sum());
        Assert.Equal(nFloats.AsParallel().Sum(), nFloats.AsVeloParallel().Sum());
        Assert.Equal(nDoubles.AsParallel().Sum(), nDoubles.AsVeloParallel().Sum());
        Assert.Equal(nDecimals.AsParallel().Sum(), nDecimals.AsVeloParallel().Sum());

        Assert.Equal(ints.AsParallel().Sum(static x => x % 2 == 0 ? (int?)x : null),
            ints.AsVeloParallel().Sum(static x => x % 2 == 0 ? (int?)x : null));
        Assert.Equal(ints.AsParallel().Sum(static x => x % 2 == 0 ? (long?)x : null),
            ints.AsVeloParallel().Sum(static x => x % 2 == 0 ? (long?)x : null));
        Assert.Equal(ints.AsParallel().Sum(static x => x % 2 == 0 ? (float?)x : null),
            ints.AsVeloParallel().Sum(static x => x % 2 == 0 ? (float?)x : null));
        Assert.Equal(ints.AsParallel().Sum(static x => x % 2 == 0 ? (double?)x : null),
            ints.AsVeloParallel().Sum(static x => x % 2 == 0 ? (double?)x : null));
        Assert.Equal(ints.AsParallel().Sum(static x => x % 2 == 0 ? (decimal?)x : null),
            ints.AsVeloParallel().Sum(static x => x % 2 == 0 ? (decimal?)x : null));

        // Generic INumber<T> & struct/interface selectors
        short[] shorts = [1, 2, 3, 4];
        Assert.Equal((short)10, shorts.AsVeloParallel().Sum());
        var structSel = VeloSelector.Create<int, long, ToLongSelector>(new ToLongSelector());
        ISelector<int, int> ifaceSel = new ReferenceMultiplyByThreeSelector();
        Assert.Equal(500_500L, ints.AsVeloParallel().Sum(structSel));
        Assert.Equal(500_500 * 3, ints.AsVeloParallel().Sum(ifaceSel));

        // Checked overflow
        AggregateException aggEx = Assert.Throws<AggregateException>(() => new[] { int.MaxValue, 1 }.AsVeloParallel().Sum());
        Assert.IsType<OverflowException>(aggEx.InnerException);
    }

    [Fact]
    public void Average_AllTwentyOverloads_MatchPlinq()
    {
        int[] ints = Enumerable.Range(1, 1000).ToArray();
        long[] longs = ints.Select(static x => (long)x).ToArray();
        float[] floats = ints.Select(static x => x * 0.5f).ToArray();
        double[] doubles = ints.Select(static x => x * 0.5d).ToArray();
        decimal[] decimals = ints.Select(static x => x * 0.5m).ToArray();

        Assert.Equal(ints.AsParallel().Average(), ints.AsVeloParallel().Average(), 1e-6);
        Assert.Equal(longs.AsParallel().Average(), longs.AsVeloParallel().Average(), 1e-6);
        Assert.Equal(floats.AsParallel().Average(), floats.AsVeloParallel().Average(), 1e-3f);
        Assert.Equal(doubles.AsParallel().Average(), doubles.AsVeloParallel().Average(), 1e-6);
        Assert.Equal(decimals.AsParallel().Average(), decimals.AsVeloParallel().Average());

        Assert.Equal(ints.AsParallel().Average(static x => x * 2), ints.AsVeloParallel().Average(static x => x * 2), 1e-6);
        Assert.Equal(ints.AsParallel().Average(static x => (long)x * 2), ints.AsVeloParallel().Average(static x => (long)x * 2), 1e-6);
        Assert.Equal(ints.AsParallel().Average(static x => x * 0.5f), ints.AsVeloParallel().Average(static x => x * 0.5f), 1e-3f);
        Assert.Equal(ints.AsParallel().Average(static x => x * 0.5d), ints.AsVeloParallel().Average(static x => x * 0.5d), 1e-6);
        Assert.Equal(ints.AsParallel().Average(static x => x * 0.5m), ints.AsVeloParallel().Average(static x => x * 0.5m));

        int?[] nInts = [1, null, 3, 5];
        long?[] nLongs = [1L, null, 3L, 5L];
        float?[] nFloats = [1f, null, 3f];
        double?[] nDoubles = [1.0, null, 3.0];
        decimal?[] nDecimals = [1m, null, 3m];

        Assert.Equal(nInts.AsParallel().Average(), nInts.AsVeloParallel().Average());
        Assert.Equal(nLongs.AsParallel().Average(), nLongs.AsVeloParallel().Average());
        Assert.Equal(nFloats.AsParallel().Average(), nFloats.AsVeloParallel().Average());
        Assert.Equal(nDoubles.AsParallel().Average(), nDoubles.AsVeloParallel().Average());
        Assert.Equal(nDecimals.AsParallel().Average(), nDecimals.AsVeloParallel().Average());

        Assert.Null(new int?[] { null, null }.AsVeloParallel().Average());
        Assert.Throws<InvalidOperationException>(() => VeloParallel.Empty<int>().Average());

        Assert.Equal(ints.AsParallel().Average(static x => x % 2 == 0 ? (int?)x : null),
            ints.AsVeloParallel().Average(static x => x % 2 == 0 ? (int?)x : null));
        Assert.Equal(ints.AsParallel().Average(static x => x % 2 == 0 ? (long?)x : null),
            ints.AsVeloParallel().Average(static x => x % 2 == 0 ? (long?)x : null));
        Assert.Equal(ints.AsParallel().Average(static x => x % 2 == 0 ? (float?)x : null),
            ints.AsVeloParallel().Average(static x => x % 2 == 0 ? (float?)x : null));
        Assert.Equal(ints.AsParallel().Average(static x => x % 2 == 0 ? (double?)x : null),
            ints.AsVeloParallel().Average(static x => x % 2 == 0 ? (double?)x : null));
        Assert.Equal(ints.AsParallel().Average(static x => x % 2 == 0 ? (decimal?)x : null),
            ints.AsVeloParallel().Average(static x => x % 2 == 0 ? (decimal?)x : null));
    }

    [Fact]
    public void MinAndMax_AllFortyFourOverloads_AndNaNHandling_MatchPlinq()
    {
        int[] ints = [10, -5, 30, 2, 100];
        long[] longs = [10L, -5L, 30L];
        float[] floats = [1.5f, float.NaN, 3.5f];
        double[] doubles = [1.5, double.NaN, 3.5];
        decimal[] decimals = [1.5m, -2.5m, 3.5m];
        string[] strings = ["z", "a", "m"];

        Assert.Equal(-5, ints.AsVeloParallel().Min());
        Assert.Equal(100, ints.AsVeloParallel().Max());
        Assert.Equal(-5L, longs.AsVeloParallel().Min());
        Assert.Equal(30L, longs.AsVeloParallel().Max());
        Assert.True(float.IsNaN(floats.AsVeloParallel().Min()));
        Assert.Equal(3.5f, floats.AsVeloParallel().Max());
        Assert.True(double.IsNaN(doubles.AsVeloParallel().Min()));
        Assert.Equal(3.5, doubles.AsVeloParallel().Max());
        Assert.Equal(-2.5m, decimals.AsVeloParallel().Min());
        Assert.Equal(3.5m, decimals.AsVeloParallel().Max());
        Assert.Equal("a", strings.AsVeloParallel().Min());
        Assert.Equal("z", strings.AsVeloParallel().Max());

        Assert.Null(VeloParallel.Empty<string>().Min());
        Assert.Null(VeloParallel.Empty<string>().Max());
        Assert.Throws<InvalidOperationException>(() => VeloParallel.Empty<int>().Min());
        Assert.Throws<InvalidOperationException>(() => VeloParallel.Empty<int>().Max());

        // Selector overloads (non-nullable)
        Assert.Equal(-100, ints.AsVeloParallel().Min(static x => -x));
        Assert.Equal(5, ints.AsVeloParallel().Max(static x => -x));
        Assert.Equal(-100L, ints.AsVeloParallel().Min(static x => (long)-x));
        Assert.Equal(5L, ints.AsVeloParallel().Max(static x => (long)-x));
        Assert.Equal(-100f, ints.AsVeloParallel().Min(static x => (float)-x));
        Assert.Equal(5f, ints.AsVeloParallel().Max(static x => (float)-x));
        Assert.Equal(-100d, ints.AsVeloParallel().Min(static x => (double)-x));
        Assert.Equal(5d, ints.AsVeloParallel().Max(static x => (double)-x));
        Assert.Equal(-100m, ints.AsVeloParallel().Min(static x => (decimal)-x));
        Assert.Equal(5m, ints.AsVeloParallel().Max(static x => (decimal)-x));
        Assert.Equal("-5", ints.AsVeloParallel().Min(static x => x.ToString()));
        Assert.Equal("30", ints.AsVeloParallel().Max(static x => x.ToString()));

        // Nullable direct & selector
        int?[] nInts = [null, 5, 1];
        long?[] nLongs = [null, 5L, 1L];
        float?[] nFloats = [null, 5f, 1f];
        double?[] nDoubles = [null, 5d, 1d];
        decimal?[] nDecimals = [null, 5m, 1m];

        Assert.Equal(1, nInts.AsVeloParallel().Min());
        Assert.Equal(5, nInts.AsVeloParallel().Max());
        Assert.Equal(1L, nLongs.AsVeloParallel().Min());
        Assert.Equal(5L, nLongs.AsVeloParallel().Max());
        Assert.Equal(1f, nFloats.AsVeloParallel().Min());
        Assert.Equal(5f, nFloats.AsVeloParallel().Max());
        Assert.Equal(1d, nDoubles.AsVeloParallel().Min());
        Assert.Equal(5d, nDoubles.AsVeloParallel().Max());
        Assert.Equal(1m, nDecimals.AsVeloParallel().Min());
        Assert.Equal(5m, nDecimals.AsVeloParallel().Max());

        Assert.Equal(-100, ints.AsVeloParallel().Min(static x => x > 0 ? (int?)-x : null));
        Assert.Equal(5, ints.AsVeloParallel().Max(static x => x < 0 ? (int?)-x : null));
        Assert.Equal(-100L, ints.AsVeloParallel().Min(static x => x > 0 ? (long?)-x : null));
        Assert.Equal(5L, ints.AsVeloParallel().Max(static x => x < 0 ? (long?)-x : null));
        Assert.Equal(-100f, ints.AsVeloParallel().Min(static x => x > 0 ? (float?)-x : null));
        Assert.Equal(5f, ints.AsVeloParallel().Max(static x => x < 0 ? (float?)-x : null));
        Assert.Equal(-100d, ints.AsVeloParallel().Min(static x => x > 0 ? (double?)-x : null));
        Assert.Equal(5d, ints.AsVeloParallel().Max(static x => x < 0 ? (double?)-x : null));
        Assert.Equal(-100m, ints.AsVeloParallel().Min(static x => x > 0 ? (decimal?)-x : null));
        Assert.Equal(5m, ints.AsVeloParallel().Max(static x => x < 0 ? (decimal?)-x : null));

        // VeloSelector & ISelector bonuses
        var structSel = VeloSelector.Create<int, long, ToLongSelector>(new ToLongSelector());
        ISelector<int, int> ifaceSel = new ReferenceMultiplyByThreeSelector();
        Assert.Equal(-5L, ints.AsVeloParallel().Min(structSel));
        Assert.Equal(100L, ints.AsVeloParallel().Max(structSel));
        Assert.Equal(-15, ints.AsVeloParallel().Min(ifaceSel));
        Assert.Equal(300, ints.AsVeloParallel().Max(ifaceSel));
    }
}
