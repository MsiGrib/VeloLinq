using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Extensions;

public static partial class VeloExtensions
{
    public static T? Min<T, TSource, TEnumerator>(
        this VeloSequence<T, TSource, TEnumerator> source,
        IComparer<T>? comparer)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.MinWithComparer(ref enumerator, comparer, maximum: false);
    }

    public static T? Max<T, TSource, TEnumerator>(
        this VeloSequence<T, TSource, TEnumerator> source,
        IComparer<T>? comparer)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.MinWithComparer(ref enumerator, comparer, maximum: true);
    }
}
