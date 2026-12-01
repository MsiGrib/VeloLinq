using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Extensions;

public static partial class VeloExtensions
{
    public static IEnumerable<T> AsEnumerable<T, TSource, TEnumerator>(
            this VeloSequence<T, TSource, TEnumerator> source)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => Enumerate(source);

    private static IEnumerable<T> Enumerate<T, TSource, TEnumerator>(
        VeloSequence<T, TSource, TEnumerator> source)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        TEnumerator enumerator = source.GetEnumerator();

        try
        {
            while (enumerator.MoveNext())
                yield return enumerator.Current;
        }
        finally
        {
            enumerator.Dispose();
        }
    }
}
