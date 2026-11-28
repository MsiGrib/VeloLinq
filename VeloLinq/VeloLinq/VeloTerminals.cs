using System.Buffers;
using System.Numerics;
using System.Runtime.CompilerServices;
using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq;

internal static class VeloTerminals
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
        where T : INumber<T>
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        try
        {
            if (!enumerator.MoveNext())
                throw new InvalidOperationException("Sequence contains no elements.");

            T min = enumerator.Current;

            if (isSortedAscending)
                return min;

            while (enumerator.MoveNext())
            {
                T current = enumerator.Current;

                if (current < min)
                    min = current;
            }

            return min;
        }
        finally
        {
            enumerator.Dispose();
        }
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