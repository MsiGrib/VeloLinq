using VeloLinq.Interfaces;

namespace VeloLinq;

internal static partial class VeloTerminals
{
    internal static int? SumNullableInt32<TEnumerator>(ref TEnumerator enumerator)
        where TEnumerator : IVeloEnumerator<int?>, allows ref struct
    {
        int sum = default;
        try
        {
            while (enumerator.MoveNext())
            {
                int? current = enumerator.Current;
                if (current.HasValue)
                {
                    checked
                    { sum += current.Value; }
                }
            }
            return sum;
        }
        finally
        {
            enumerator.Dispose();
        }
    }

    internal static long? SumNullableInt64<TEnumerator>(ref TEnumerator enumerator)
        where TEnumerator : IVeloEnumerator<long?>, allows ref struct
    {
        long sum = default;
        try
        {
            while (enumerator.MoveNext())
            {
                long? current = enumerator.Current;
                if (current.HasValue)
                {
                    checked
                    { sum += current.Value; }
                }
            }
            return sum;
        }
        finally
        {
            enumerator.Dispose();
        }
    }

    internal static float? SumNullableSingle<TEnumerator>(ref TEnumerator enumerator)
        where TEnumerator : IVeloEnumerator<float?>, allows ref struct
    {
        double sum = default;
        try
        {
            while (enumerator.MoveNext())
            {
                float? current = enumerator.Current;
                if (current.HasValue)
                {
                    sum += current.Value;
                }
            }
            return (float)sum;
        }
        finally
        {
            enumerator.Dispose();
        }
    }

    internal static double? SumNullableDouble<TEnumerator>(ref TEnumerator enumerator)
        where TEnumerator : IVeloEnumerator<double?>, allows ref struct
    {
        double sum = default;
        try
        {
            while (enumerator.MoveNext())
            {
                double? current = enumerator.Current;
                if (current.HasValue)
                {
                    sum += current.Value;
                }
            }
            return sum;
        }
        finally
        {
            enumerator.Dispose();
        }
    }

    internal static decimal? SumNullableDecimal<TEnumerator>(ref TEnumerator enumerator)
        where TEnumerator : IVeloEnumerator<decimal?>, allows ref struct
    {
        decimal sum = default;
        try
        {
            while (enumerator.MoveNext())
            {
                decimal? current = enumerator.Current;
                if (current.HasValue)
                {
                    checked
                    { sum += current.Value; }
                }
            }
            return sum;
        }
        finally
        {
            enumerator.Dispose();
        }
    }

    internal static double? AverageIntNullable<TEnumerator>(ref TEnumerator enumerator)
        where TEnumerator : IVeloEnumerator<int?>, allows ref struct
    {
        long sum = 0;
        long count = 0;
        try
        {
            while (enumerator.MoveNext())
            {
                int? current = enumerator.Current;
                if (!current.HasValue)
                    continue;
                sum = checked(sum + current.Value);
                count = checked(count + 1);
            }
            return count == 0 ? null : (double)sum / count;
        }
        finally
        {
            enumerator.Dispose();
        }
    }

    internal static double? AverageLongNullable<TEnumerator>(ref TEnumerator enumerator)
        where TEnumerator : IVeloEnumerator<long?>, allows ref struct
    {
        long sum = 0;
        long count = 0;
        try
        {
            while (enumerator.MoveNext())
            {
                long? current = enumerator.Current;
                if (!current.HasValue)
                    continue;
                sum = checked(sum + current.Value);
                count = checked(count + 1);
            }
            return count == 0 ? null : (double)sum / count;
        }
        finally
        {
            enumerator.Dispose();
        }
    }

    internal static float? AverageFloatNullable<TEnumerator>(ref TEnumerator enumerator)
        where TEnumerator : IVeloEnumerator<float?>, allows ref struct
    {
        double sum = 0;
        long count = 0;
        try
        {
            while (enumerator.MoveNext())
            {
                float? current = enumerator.Current;
                if (!current.HasValue)
                    continue;
                sum += current.Value;
                count = checked(count + 1);
            }
            return count == 0 ? null : (float)(sum / count);
        }
        finally
        {
            enumerator.Dispose();
        }
    }

    internal static double? AverageDoubleNullable<TEnumerator>(ref TEnumerator enumerator)
        where TEnumerator : IVeloEnumerator<double?>, allows ref struct
    {
        double sum = 0;
        long count = 0;
        try
        {
            while (enumerator.MoveNext())
            {
                double? current = enumerator.Current;
                if (!current.HasValue)
                    continue;
                sum += current.Value;
                count = checked(count + 1);
            }
            return count == 0 ? null : sum / count;
        }
        finally
        {
            enumerator.Dispose();
        }
    }

    internal static decimal? AverageDecimalNullable<TEnumerator>(ref TEnumerator enumerator)
        where TEnumerator : IVeloEnumerator<decimal?>, allows ref struct
    {
        decimal sum = 0;
        long count = 0;
        try
        {
            while (enumerator.MoveNext())
            {
                decimal? current = enumerator.Current;
                if (!current.HasValue)
                    continue;
                sum = checked(sum + current.Value);
                count = checked(count + 1);
            }
            return count == 0 ? null : sum / count;
        }
        finally
        {
            enumerator.Dispose();
        }
    }

}
