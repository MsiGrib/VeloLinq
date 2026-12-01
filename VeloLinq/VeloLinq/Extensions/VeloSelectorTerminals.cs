using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Extensions;

public static partial class VeloExtensions
{
    public static TResult Min<T, TResult, TSource, TEnumerator>(
            this VeloSequence<T, TSource, TEnumerator> source,
            Func<T, TResult> selector)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Min();

    public static TResult Max<T, TResult, TSource, TEnumerator>(
            this VeloSequence<T, TSource, TEnumerator> source,
            Func<T, TResult> selector)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Max();

    public static TResult Min<T, TResult, TSource, TEnumerator>(
            this VeloSpanSequence<T, TSource, TEnumerator> source,
            Func<T, TResult> selector)
            where TSource : IVeloSource<T, TEnumerator>, allows ref struct
            where TEnumerator : IVeloEnumerator<T>, allows ref struct
        => source.Select(selector).Min();

    public static TResult Max<T, TResult, TSource, TEnumerator>(
            this VeloSpanSequence<T, TSource, TEnumerator> source,
            Func<T, TResult> selector)
            where TSource : IVeloSource<T, TEnumerator>, allows ref struct
            where TEnumerator : IVeloEnumerator<T>, allows ref struct
        => source.Select(selector).Max();

    public static double Average<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, Func<T, int> selector)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Average();

    public static double Average<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, Func<T, long> selector)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Average();

    public static float Average<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, Func<T, float> selector)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Average();

    public static double Average<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, Func<T, double> selector)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Average();

    public static decimal Average<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, Func<T, decimal> selector)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Average();

    public static double Average<T, TSource, TEnumerator>(this VeloSpanSequence<T, TSource, TEnumerator> source, Func<T, int> selector)
            where TSource : IVeloSource<T, TEnumerator>, allows ref struct
            where TEnumerator : IVeloEnumerator<T>, allows ref struct
        => source.Select(selector).Average();

    public static double Average<T, TSource, TEnumerator>(this VeloSpanSequence<T, TSource, TEnumerator> source, Func<T, long> selector)
            where TSource : IVeloSource<T, TEnumerator>, allows ref struct
            where TEnumerator : IVeloEnumerator<T>, allows ref struct
        => source.Select(selector).Average();

    public static float Average<T, TSource, TEnumerator>(this VeloSpanSequence<T, TSource, TEnumerator> source, Func<T, float> selector)
            where TSource : IVeloSource<T, TEnumerator>, allows ref struct
            where TEnumerator : IVeloEnumerator<T>, allows ref struct
        => source.Select(selector).Average();

    public static double Average<T, TSource, TEnumerator>(this VeloSpanSequence<T, TSource, TEnumerator> source, Func<T, double> selector)
            where TSource : IVeloSource<T, TEnumerator>, allows ref struct
            where TEnumerator : IVeloEnumerator<T>, allows ref struct
        => source.Select(selector).Average();

    public static decimal Average<T, TSource, TEnumerator>(this VeloSpanSequence<T, TSource, TEnumerator> source, Func<T, decimal> selector)
            where TSource : IVeloSource<T, TEnumerator>, allows ref struct
            where TEnumerator : IVeloEnumerator<T>, allows ref struct
        => source.Select(selector).Average();
}
