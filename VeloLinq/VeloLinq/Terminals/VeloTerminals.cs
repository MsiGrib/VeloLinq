using System.Buffers;
using System.Numerics;
using System.Runtime.CompilerServices;
using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq;

internal static partial class VeloTerminals
{
    internal static int Count<T, TEnumerator>(ref TEnumerator enumerator)
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        int count = 0;

        try
        {
            while (enumerator.MoveNext())
            {
                checked
                {
                    count++;
                }
            }
        }
        finally
        {
            enumerator.Dispose();
        }

        return count;
    }

    internal static T Sum<T, TEnumerator>(ref TEnumerator enumerator)
        where T : INumber<T>
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        // Enumerable.Sum(float) accumulates in double and converts to float once at the end.
        // Keep the generic fast path for all other numeric types.
        if (typeof(T) == typeof(float))
        {
            double floatingSum = 0;
            try
            {
                while (enumerator.MoveNext())
                    floatingSum += double.CreateChecked(enumerator.Current);
            }
            finally
            {
                enumerator.Dispose();
            }

            return T.CreateTruncating(floatingSum);
        }

        T sum = T.Zero;
        try
        {
            while (enumerator.MoveNext())
            {
                checked
                {
                    sum += enumerator.Current;
                }
            }
        }
        finally
        {
            enumerator.Dispose();
        }

        return sum;
    }

    internal static T Min<T, TEnumerator>(ref TEnumerator enumerator, bool isSortedAscending)
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        bool hasAny = false;
        bool hasValue = false;
        T min = default!;
        Comparer<T> comparer = Comparer<T>.Default;

        try
        {
            while (enumerator.MoveNext())
            {
                T current = enumerator.Current;
                hasAny = true;

                if ((current is float single && float.IsNaN(single)) || (current is double wide && double.IsNaN(wide)))
                    return current;

                if (current is null)
                    continue;

                if (!hasValue)
                {
                    min = current;
                    hasValue = true;

                    if (isSortedAscending)
                        return min;

                    continue;
                }

                if (comparer.Compare(current, min) < 0)
                    min = current;
            }
        }
        finally
        {
            enumerator.Dispose();
        }

        if (!hasAny)
        {
            if (default(T) is null)
                return default!;

            throw new InvalidOperationException("Sequence contains no elements.");
        }

        return min;
    }

    internal static bool Any<T, TEnumerator>(ref TEnumerator enumerator)
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        try
        {
            return enumerator.MoveNext();
        }
        finally
        {
            enumerator.Dispose();
        }
    }

    internal static bool Any<T, TEnumerator, TPredicate>(ref TEnumerator enumerator, TPredicate predicate)
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
        where TPredicate : IPredicate<T>
    {
        try
        {
            while (enumerator.MoveNext())
            {
                if (predicate.Invoke(enumerator.Current))
                    return true;
            }

            return false;
        }
        finally
        {
            enumerator.Dispose();
        }
    }

    internal static bool All<T, TEnumerator, TPredicate>(ref TEnumerator enumerator, TPredicate predicate)
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
        where TPredicate : IPredicate<T>
    {
        try
        {
            while (enumerator.MoveNext())
            {
                if (!predicate.Invoke(enumerator.Current))
                    return false;
            }

            return true;
        }
        finally
        {
            enumerator.Dispose();
        }
    }

    internal static bool Contains<T, TEnumerator>(ref TEnumerator enumerator, T value)
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        EqualityComparer<T> comparer = EqualityComparer<T>.Default;

        try
        {
            while (enumerator.MoveNext())
            {
                if (comparer.Equals(enumerator.Current, value))
                    return true;
            }

            return false;
        }
        finally
        {
            enumerator.Dispose();
        }
    }

    internal static T First<T, TEnumerator>(ref TEnumerator enumerator)
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        try
        {
            if (enumerator.MoveNext())
                return enumerator.Current;

            throw new InvalidOperationException("Sequence contains no elements.");
        }
        finally
        {
            enumerator.Dispose();
        }
    }

    internal static T First<T, TEnumerator, TPredicate>(ref TEnumerator enumerator, TPredicate predicate)
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
        where TPredicate : IPredicate<T>
    {
        try
        {
            while (enumerator.MoveNext())
            {
                T current = enumerator.Current;

                if (predicate.Invoke(current))
                    return current;
            }

            throw new InvalidOperationException("Sequence contains no matching element.");
        }
        finally
        {
            enumerator.Dispose();
        }
    }

    internal static T FirstOrDefault<T, TEnumerator>(ref TEnumerator enumerator, T defaultValue = default!)
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        try
        {
            return enumerator.MoveNext() ? enumerator.Current : defaultValue;
        }
        finally
        {
            enumerator.Dispose();
        }
    }

    internal static T FirstOrDefault<T, TEnumerator, TPredicate>(ref TEnumerator enumerator, TPredicate predicate, T defaultValue = default!)
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
        where TPredicate : IPredicate<T>
    {
        try
        {
            while (enumerator.MoveNext())
            {
                T current = enumerator.Current;

                if (predicate.Invoke(current))
                    return current;
            }

            return defaultValue;
        }
        finally
        {
            enumerator.Dispose();
        }
    }

    internal static T Last<T, TEnumerator>(ref TEnumerator enumerator)
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        try
        {
            if (!enumerator.MoveNext())
                throw new InvalidOperationException("Sequence contains no elements.");

            T last = enumerator.Current;

            while (enumerator.MoveNext())
                last = enumerator.Current;

            return last;
        }
        finally
        {
            enumerator.Dispose();
        }
    }

    internal static T LastOrDefault<T, TEnumerator>(ref TEnumerator enumerator, T defaultValue = default!)
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        try
        {
            if (!enumerator.MoveNext())
                return defaultValue;

            T last = enumerator.Current;

            while (enumerator.MoveNext())
                last = enumerator.Current;

            return last;
        }
        finally
        {
            enumerator.Dispose();
        }
    }

    internal static T Last<T, TEnumerator, TPredicate>(ref TEnumerator enumerator, TPredicate predicate)
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
        where TPredicate : IPredicate<T>
    {
        bool found = false;
        T last = default!;
        try
        {
            while (enumerator.MoveNext())
            {
                T current = enumerator.Current;
                if (predicate.Invoke(current))
                {
                    last = current;
                    found = true;
                }
            }

            if (!found)
                throw new InvalidOperationException("Sequence contains no matching element.");

            return last;
        }
        finally
        {
            enumerator.Dispose();
        }
    }

    internal static T LastOrDefault<T, TEnumerator, TPredicate>(ref TEnumerator enumerator, TPredicate predicate, T defaultValue = default!)
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
        where TPredicate : IPredicate<T>
    {
        bool found = false;
        T last = defaultValue;
        try
        {
            while (enumerator.MoveNext())
            {
                T current = enumerator.Current;
                if (predicate.Invoke(current))
                {
                    last = current;
                    found = true;
                }
            }

            return found ? last : defaultValue;
        }
        finally
        {
            enumerator.Dispose();
        }
    }

    internal static T ElementAt<T, TEnumerator>(ref TEnumerator enumerator, int index)
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        try
        {
            if (index < 0)
                throw new ArgumentOutOfRangeException(nameof(index));

            for (int currentIndex = 0; enumerator.MoveNext(); currentIndex++)
            {
                if (currentIndex == index)
                    return enumerator.Current;
            }

            throw new ArgumentOutOfRangeException(nameof(index));
        }
        finally
        {
            enumerator.Dispose();
        }
    }

    internal static T ElementAtOrDefault<T, TEnumerator>(ref TEnumerator enumerator, int index, T defaultValue = default!)
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        try
        {
            if (index < 0)
                return defaultValue;

            for (int currentIndex = 0; enumerator.MoveNext(); currentIndex++)
            {
                if (currentIndex == index)
                    return enumerator.Current;
            }

            return defaultValue;
        }
        finally
        {
            enumerator.Dispose();
        }
    }

    internal static T Max<T, TEnumerator>(ref TEnumerator enumerator)
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        bool hasAny = false;
        bool hasValue = false;
        T max = default!;
        Comparer<T> comparer = Comparer<T>.Default;

        try
        {
            while (enumerator.MoveNext())
            {
                T current = enumerator.Current;
                hasAny = true;

                if (current is null)
                    continue;

                bool currentIsNaN =
                    (current is float single && float.IsNaN(single)) ||
                    (current is double wide && double.IsNaN(wide));

                if (currentIsNaN)
                {
                    if (!hasValue)
                    {
                        max = current;
                        hasValue = true;
                    }

                    continue;
                }

                bool maxIsNaN =
                    (max is float maxSingle && float.IsNaN(maxSingle)) ||
                    (max is double maxWide && double.IsNaN(maxWide));

                if (!hasValue || maxIsNaN || comparer.Compare(current, max) > 0)
                {
                    max = current;
                    hasValue = true;
                }
            }
        }
        finally
        {
            enumerator.Dispose();
        }

        if (!hasAny)
        {
            if (default(T) is null)
                return default!;

            throw new InvalidOperationException("Sequence contains no elements.");
        }

        return max;
    }

    internal static double AverageInt<TEnumerator>(ref TEnumerator enumerator)
        where TEnumerator : IVeloEnumerator<int>, allows ref struct
    {
        long sum = 0;
        long count = 0;
        try
        {
            while (enumerator.MoveNext())
            {
                sum = checked(sum + enumerator.Current);
                count = checked(count + 1);
            }
        }
        finally
        {
            enumerator.Dispose();
        }

        if (count == 0)
            throw new InvalidOperationException("Sequence contains no elements.");
        return (double)sum / count;
    }

    internal static double AverageLong<TEnumerator>(ref TEnumerator enumerator)
        where TEnumerator : IVeloEnumerator<long>, allows ref struct
    {
        long sum = 0;
        long count = 0;
        try
        {
            while (enumerator.MoveNext())
            {
                sum = checked(sum + enumerator.Current);
                count = checked(count + 1);
            }
        }
        finally
        {
            enumerator.Dispose();
        }

        if (count == 0)
            throw new InvalidOperationException("Sequence contains no elements.");
        return (double)sum / count;
    }

    internal static float AverageFloat<TEnumerator>(ref TEnumerator enumerator)
        where TEnumerator : IVeloEnumerator<float>, allows ref struct
    {
        double sum = 0;
        long count = 0;
        try
        {
            while (enumerator.MoveNext())
            {
                sum += enumerator.Current;
                count = checked(count + 1);
            }
        }
        finally
        {
            enumerator.Dispose();
        }

        if (count == 0)
            throw new InvalidOperationException("Sequence contains no elements.");
        return (float)(sum / count);
    }

    internal static double AverageDouble<TEnumerator>(ref TEnumerator enumerator)
        where TEnumerator : IVeloEnumerator<double>, allows ref struct
    {
        double sum = 0;
        long count = 0;
        try
        {
            while (enumerator.MoveNext())
            {
                sum += enumerator.Current;
                count = checked(count + 1);
            }
        }
        finally
        {
            enumerator.Dispose();
        }

        if (count == 0)
            throw new InvalidOperationException("Sequence contains no elements.");
        return sum / count;
    }

    internal static decimal AverageDecimal<TEnumerator>(ref TEnumerator enumerator)
        where TEnumerator : IVeloEnumerator<decimal>, allows ref struct
    {
        decimal sum = 0;
        long count = 0;
        try
        {
            while (enumerator.MoveNext())
            {
                sum = checked(sum + enumerator.Current);
                count = checked(count + 1);
            }
        }
        finally
        {
            enumerator.Dispose();
        }

        if (count == 0)
            throw new InvalidOperationException("Sequence contains no elements.");
        return sum / count;
    }

    internal static T[] ToArray<T, TEnumerator>(ref TEnumerator enumerator, SequenceInfo info)
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        if (info.ExactCount is int exactCount)
        {
            T[] result = exactCount == 0 ? [] : new T[exactCount];
            int count = 0;

            try
            {
                while (enumerator.MoveNext())
                {
                    if (count == result.Length)
                    {
                        int nextLength = result.Length == 0 ? 4 : checked(result.Length * 2);

                        Array.Resize(ref result, nextLength);
                    }

                    result[count++] = enumerator.Current;
                }
            }
            finally
            {
                enumerator.Dispose();
            }

            if (count == result.Length)
                return result;

            if (count == 0)
                return [];

            Array.Resize(ref result, count);

            return result;
        }

        T[] rented = ArrayPool<T>.Shared.Rent(Math.Max(1, info.UpperBound ?? 16));
        int written = 0;

        try
        {
            try
            {
                while (enumerator.MoveNext())
                {
                    if (written == rented.Length)
                    {
                        int newSize = checked(rented.Length * 2);
                        T[] next = ArrayPool<T>.Shared.Rent(newSize);

                        Array.Copy(rented, 0, next, 0, written);

                        ArrayPool<T>.Shared.Return(
                            rented,
                            clearArray: RuntimeHelpers.IsReferenceOrContainsReferences<T>()
                        );

                        rented = next;
                    }

                    rented[written++] = enumerator.Current;
                }
            }
            finally
            {
                enumerator.Dispose();
            }

            T[] result = written == 0 ? [] : new T[written];

            if (written != 0)
                Array.Copy(rented, 0, result, 0, written);

            return result;
        }
        finally
        {
            ArrayPool<T>.Shared.Return(
                rented,
                clearArray: RuntimeHelpers.IsReferenceOrContainsReferences<T>()
            );
        }
    }
}
