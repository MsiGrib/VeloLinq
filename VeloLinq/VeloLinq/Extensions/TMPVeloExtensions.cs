using System.Numerics;
using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Operators;
using VeloLinq.Structures.Sources;

namespace VeloLinq.Extensions;

public static class VeloExtensions
{
    public static VeloSequence<T, ArraySource<T>, ArrayEnumerator<T>> AsVelo<T>(this T[] source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return new VeloSequence<T, ArraySource<T>, ArrayEnumerator<T>>(new ArraySource<T>(source));
    }

    public static VeloSequence<T, ListSource<T>, ListEnumerator<T>> AsVelo<T>(this List<T> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return new VeloSequence<T, ListSource<T>, ListEnumerator<T>>(new ListSource<T>(source));
    }

    public static VeloSpanSequence<T, SpanSource<T>, SpanEnumerator<T>> AsVelo<T>(this ReadOnlySpan<T> source)
        => new(new SpanSource<T>(source));

    public static VeloSequence<T, WhereSource<T, TSource, TEnumerator, TPredicate>, WhereEnumerator<T, TEnumerator, TPredicate>>
        Where<T, TSource, TEnumerator, TPredicate>(
            this VeloSequence<T, TSource, TEnumerator> source,
            TPredicate predicate)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : struct, IPredicate<T>
        => new(new WhereSource<T, TSource, TEnumerator, TPredicate>(source.Source, predicate));

    public static VeloSequence<T, WhereSource<T, TSource, TEnumerator, DelegatePredicate<T>>, WhereEnumerator<T, TEnumerator, DelegatePredicate<T>>>
        Where<T, TSource, TEnumerator>(
            this VeloSequence<T, TSource, TEnumerator> source,
            Func<T, bool> predicate)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Where(new DelegatePredicate<T>(predicate));

    // This overload keeps the concrete selector struct in the resulting sequence.
    public static VeloSequence<TResult, SelectSource<T, TResult, TSource, TEnumerator, VeloSelector<T, TResult, TSelector>>, SelectEnumerator<T, TResult, TEnumerator, VeloSelector<T, TResult, TSelector>>>
        Select<T, TResult, TSource, TEnumerator, TSelector>(
            this VeloSequence<T, TSource, TEnumerator> source,
            VeloSelector<T, TResult, TSelector> selector)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TSelector : struct, ISelector<T, TResult>
        => new(new SelectSource<T, TResult, TSource, TEnumerator, VeloSelector<T, TResult, TSelector>>(source.Source, selector));

    // This overload preserves the simple Select(new MySelector()) syntax.
    // The selector is boxed once when the query is built, not once per element.
    public static VeloSequence<TResult, SelectSource<T, TResult, TSource, TEnumerator, ISelector<T, TResult>>, SelectEnumerator<T, TResult, TEnumerator, ISelector<T, TResult>>>
        Select<T, TResult, TSource, TEnumerator>(
            this VeloSequence<T, TSource, TEnumerator> source,
            ISelector<T, TResult> selector)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        ArgumentNullException.ThrowIfNull(selector);

        return new(new SelectSource<T, TResult, TSource, TEnumerator, ISelector<T, TResult>>(source.Source, selector));
    }

    public static VeloSequence<TResult, SelectSource<T, TResult, TSource, TEnumerator, VeloSelector<T, TResult, DelegateSelector<T, TResult>>>, SelectEnumerator<T, TResult, TEnumerator, VeloSelector<T, TResult, DelegateSelector<T, TResult>>>>
        Select<T, TResult, TSource, TEnumerator>(
            this VeloSequence<T, TSource, TEnumerator> source,
            Func<T, TResult> selector)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(VeloSelector.Create<T, TResult, DelegateSelector<T, TResult>>(new DelegateSelector<T, TResult>(selector)));

    public static VeloSpanSequence<T, SpanWhereSource<T, TSource, TEnumerator, TPredicate>, SpanWhereEnumerator<T, TEnumerator, TPredicate>>
        Where<T, TSource, TEnumerator, TPredicate>(
            this VeloSpanSequence<T, TSource, TEnumerator> source,
            TPredicate predicate)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
        where TPredicate : struct, IPredicate<T>
        => new(new SpanWhereSource<T, TSource, TEnumerator, TPredicate>(source.Source, predicate));

    public static VeloSpanSequence<T, SpanWhereSource<T, TSource, TEnumerator, DelegatePredicate<T>>, SpanWhereEnumerator<T, TEnumerator, DelegatePredicate<T>>>
        Where<T, TSource, TEnumerator>(
            this VeloSpanSequence<T, TSource, TEnumerator> source,
            Func<T, bool> predicate)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
        => source.Where(new DelegatePredicate<T>(predicate));

    // Span counterpart of the concrete struct-selector overload.
    public static VeloSpanSequence<TResult, SpanSelectSource<T, TResult, TSource, TEnumerator, VeloSelector<T, TResult, TSelector>>, SpanSelectEnumerator<T, TResult, TEnumerator, VeloSelector<T, TResult, TSelector>>>
        Select<T, TResult, TSource, TEnumerator, TSelector>(
            this VeloSpanSequence<T, TSource, TEnumerator> source,
            VeloSelector<T, TResult, TSelector> selector)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
        where TSelector : struct, ISelector<T, TResult>
        => new(new SpanSelectSource<T, TResult, TSource, TEnumerator, VeloSelector<T, TResult, TSelector>>(source.Source, selector));

    public static VeloSpanSequence<TResult, SpanSelectSource<T, TResult, TSource, TEnumerator, ISelector<T, TResult>>, SpanSelectEnumerator<T, TResult, TEnumerator, ISelector<T, TResult>>>
        Select<T, TResult, TSource, TEnumerator>(
            this VeloSpanSequence<T, TSource, TEnumerator> source,
            ISelector<T, TResult> selector)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        ArgumentNullException.ThrowIfNull(selector);

        return new(new SpanSelectSource<T, TResult, TSource, TEnumerator, ISelector<T, TResult>>(source.Source, selector));
    }

    public static VeloSpanSequence<TResult, SpanSelectSource<T, TResult, TSource, TEnumerator, VeloSelector<T, TResult, DelegateSelector<T, TResult>>>, SpanSelectEnumerator<T, TResult, TEnumerator, VeloSelector<T, TResult, DelegateSelector<T, TResult>>>>
        Select<T, TResult, TSource, TEnumerator>(
            this VeloSpanSequence<T, TSource, TEnumerator> source,
            Func<T, TResult> selector)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
        => source.Select(VeloSelector.Create<T, TResult, DelegateSelector<T, TResult>>(new DelegateSelector<T, TResult>(selector)));

    public static VeloSequence<T, MetadataSource<T, TSource, TEnumerator>, TEnumerator>
        AssumeSortedAscending<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => new(new MetadataSource<T, TSource, TEnumerator>(source.Source));

    public static int Count<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        SequenceInfo info = source.Info;
        if (info.ExactCount is int exact)
            return exact;
        if (info.IsKnownEmpty)
            return 0;

        return source.Source.Count();
    }

    public static int Count<T, TSource, TEnumerator>(this VeloSpanSequence<T, TSource, TEnumerator> source)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        SequenceInfo info = source.Info;
        if (info.ExactCount is int exact)
            return exact;
        if (info.IsKnownEmpty)
            return 0;

        return source.Source.Count();
    }

    public static T Sum<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source)
        where T : INumber<T>
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        if (source.Info.IsKnownEmpty || source.Info.ExactCount == 0)
            return T.Zero;

        TEnumerator enumerator = source.GetEnumerator();
        return VeloTerminals.Sum<T, TEnumerator>(ref enumerator);
    }

    public static T Sum<T, TSource, TEnumerator>(this VeloSpanSequence<T, TSource, TEnumerator> source)
        where T : INumber<T>
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        if (source.Info.IsKnownEmpty || source.Info.ExactCount == 0)
            return T.Zero;

        TEnumerator enumerator = source.GetEnumerator();
        return VeloTerminals.Sum<T, TEnumerator>(ref enumerator);
    }

    public static T Min<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source)
        where T : INumber<T>
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        SequenceInfo info = source.Info;
        if (info.IsKnownEmpty || info.ExactCount == 0)
            throw new InvalidOperationException("Sequence contains no elements.");

        TEnumerator enumerator = source.GetEnumerator();
        return VeloTerminals.Min<T, TEnumerator>(ref enumerator, info.IsSortedAscending);
    }

    public static T Min<T, TSource, TEnumerator>(this VeloSpanSequence<T, TSource, TEnumerator> source)
        where T : INumber<T>
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        SequenceInfo info = source.Info;
        if (info.IsKnownEmpty || info.ExactCount == 0)
            throw new InvalidOperationException("Sequence contains no elements.");

        TEnumerator enumerator = source.GetEnumerator();
        return VeloTerminals.Min<T, TEnumerator>(ref enumerator, info.IsSortedAscending);
    }

    public static T[] ToArray<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        SequenceInfo info = source.Info;
        if (info.IsKnownEmpty)
            return Array.Empty<T>();

        TEnumerator enumerator = source.GetEnumerator();
        return VeloTerminals.ToArray<T, TEnumerator>(ref enumerator, info);
    }

    public static T[] ToArray<T, TSource, TEnumerator>(this VeloSpanSequence<T, TSource, TEnumerator> source)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        SequenceInfo info = source.Info;
        if (info.IsKnownEmpty)
            return Array.Empty<T>();

        TEnumerator enumerator = source.GetEnumerator();
        return VeloTerminals.ToArray<T, TEnumerator>(ref enumerator, info);
    }
}
