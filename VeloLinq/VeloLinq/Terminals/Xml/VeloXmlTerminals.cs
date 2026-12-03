using System.Buffers;
using System.Xml.Linq;
using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq;

internal static class VeloXmlTerminals
{
    internal static void RemoveAttributes<TSource, TEnumerator>(VeloSequence<XAttribute, TSource, TEnumerator> source)
        where TSource : struct, IVeloSource<XAttribute, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<XAttribute>
    {
        int initialCapacity = Math.Max(16, source.Info.ExactCount ?? source.Info.UpperBound ?? 16);
        XAttribute[] buffer = ArrayPool<XAttribute>.Shared.Rent(initialCapacity);
        int count = 0;

        TEnumerator enumerator = source.GetEnumerator();
        try
        {
            while (enumerator.MoveNext())
            {
                XAttribute? current = enumerator.Current;
                if (current is null)
                    continue;

                if (count == buffer.Length)
                {
                    XAttribute[] next = ArrayPool<XAttribute>.Shared.Rent(buffer.Length * 2);
                    Array.Copy(buffer, 0, next, 0, count);
                    ArrayPool<XAttribute>.Shared.Return(buffer, clearArray: true);
                    buffer = next;
                }

                buffer[count++] = current;
            }
        }
        finally
        {
            enumerator.Dispose();
        }

        try
        {
            for (int i = 0; i < count; i++)
            {
                buffer[i].Remove();
            }
        }
        finally
        {
            ArrayPool<XAttribute>.Shared.Return(buffer, clearArray: true);
        }
    }

    internal static void RemoveNodes<T, TSource, TEnumerator>(VeloSequence<T, TSource, TEnumerator> source)
        where T : XNode
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        int initialCapacity = Math.Max(16, source.Info.ExactCount ?? source.Info.UpperBound ?? 16);
        T[] buffer = ArrayPool<T>.Shared.Rent(initialCapacity);
        int count = 0;

        TEnumerator enumerator = source.GetEnumerator();
        try
        {
            while (enumerator.MoveNext())
            {
                T? current = enumerator.Current;
                if (current is null)
                    continue;

                if (count == buffer.Length)
                {
                    T[] next = ArrayPool<T>.Shared.Rent(buffer.Length * 2);
                    Array.Copy(buffer, 0, next, 0, count);
                    ArrayPool<T>.Shared.Return(buffer, clearArray: true);
                    buffer = next;
                }

                buffer[count++] = current;
            }
        }
        finally
        {
            enumerator.Dispose();
        }

        try
        {
            for (int i = 0; i < count; i++)
            {
                buffer[i].Remove();
            }
        }
        finally
        {
            ArrayPool<T>.Shared.Return(buffer, clearArray: true);
        }
    }
}
