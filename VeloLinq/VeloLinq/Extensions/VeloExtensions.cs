using System.Numerics;
using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Operators;
using VeloLinq.Structures.Sources;

namespace VeloLinq.Extensions;

public static partial class VeloExtensions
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

    public static VeloSequence<object?, NonGenericEnumerableSource, NonGenericEnumerableEnumerator> AsVelo(
        this System.Collections.IEnumerable source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return new(new NonGenericEnumerableSource(source));
    }

    public static
        VeloSequence<T, WhereSource<T, TSource, TEnumerator, TPredicate>, WhereEnumerator<T, TEnumerator, TPredicate>>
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

    public static
        VeloSequence<
            TResult,
            SelectSource<T, TResult, TSource, TEnumerator, VeloSelector<T, TResult, TSelector>>,
            SelectEnumerator<T, TResult, TEnumerator, VeloSelector<T, TResult, TSelector>>>
        Select<T, TResult, TSource, TEnumerator, TSelector>(
            this VeloSequence<T, TSource, TEnumerator> source,
            VeloSelector<T, TResult, TSelector> selector)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
            where TSelector : struct, ISelector<T, TResult>
        => new(new SelectSource<T, TResult, TSource, TEnumerator, VeloSelector<T, TResult, TSelector>>(source.Source, selector));

    public static
        VeloSequence<
            TResult,
            SelectSource<T, TResult, TSource, TEnumerator, ISelector<T, TResult>>,
            SelectEnumerator<T, TResult, TEnumerator, ISelector<T, TResult>>>
        Select<T, TResult, TSource, TEnumerator>(
            this VeloSequence<T, TSource, TEnumerator> source,
            ISelector<T, TResult> selector)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
    {
        ArgumentNullException.ThrowIfNull(selector);

        return new(new SelectSource<T, TResult, TSource, TEnumerator, ISelector<T, TResult>>(source.Source, selector));
    }

    public static
        VeloSequence<
            TResult,
            SelectSource<T, TResult, TSource, TEnumerator, VeloSelector<T, TResult, DelegateSelector<T, TResult>>>,
            SelectEnumerator<T, TResult, TEnumerator, VeloSelector<T, TResult, DelegateSelector<T, TResult>>>>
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

    public static
        VeloSpanSequence<
            T,
            SpanWhereSource<T, TSource, TEnumerator, DelegatePredicate<T>>,
            SpanWhereEnumerator<T, TEnumerator, DelegatePredicate<T>>>
        Where<T, TSource, TEnumerator>(
            this VeloSpanSequence<T, TSource, TEnumerator> source,
            Func<T, bool> predicate)
            where TSource : IVeloSource<T, TEnumerator>, allows ref struct
            where TEnumerator : IVeloEnumerator<T>, allows ref struct
        => source.Where(new DelegatePredicate<T>(predicate));

    public static
        VeloSpanSequence<
            TResult,
            SpanSelectSource<T, TResult, TSource, TEnumerator, VeloSelector<T, TResult, TSelector>>,
            SpanSelectEnumerator<T, TResult, TEnumerator, VeloSelector<T, TResult, TSelector>>>
        Select<T, TResult, TSource, TEnumerator, TSelector>(
            this VeloSpanSequence<T, TSource, TEnumerator> source,
            VeloSelector<T, TResult, TSelector> selector)
            where TSource : IVeloSource<T, TEnumerator>, allows ref struct
            where TEnumerator : IVeloEnumerator<T>, allows ref struct
            where TSelector : struct, ISelector<T, TResult>
        => new(new SpanSelectSource<T, TResult, TSource, TEnumerator, VeloSelector<T, TResult, TSelector>>(source.Source, selector));

    public static
        VeloSpanSequence<
            TResult,
            SpanSelectSource<T, TResult, TSource, TEnumerator, ISelector<T, TResult>>,
            SpanSelectEnumerator<T, TResult, TEnumerator, ISelector<T, TResult>>>
        Select<T, TResult, TSource, TEnumerator>(
            this VeloSpanSequence<T, TSource, TEnumerator> source,
            ISelector<T, TResult> selector)
            where TSource : IVeloSource<T, TEnumerator>, allows ref struct
            where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        ArgumentNullException.ThrowIfNull(selector);

        return new(new SpanSelectSource<T, TResult, TSource, TEnumerator, ISelector<T, TResult>>(source.Source, selector));
    }

    public static
        VeloSpanSequence<
            TResult,
            SpanSelectSource<T, TResult, TSource, TEnumerator, VeloSelector<T, TResult, DelegateSelector<T, TResult>>>,
            SpanSelectEnumerator<T, TResult, TEnumerator, VeloSelector<T, TResult, DelegateSelector<T, TResult>>>>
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

    public static TResult Sum<T, TResult, TSource, TEnumerator, TSelector>(
            this VeloSequence<T, TSource, TEnumerator> source,
            VeloSelector<T, TResult, TSelector> selector)
            where TResult : INumber<TResult>
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
            where TSelector : struct, ISelector<T, TResult>
        => source.Select(selector).Sum();

    public static TResult Sum<T, TResult, TSource, TEnumerator>(
            this VeloSequence<T, TSource, TEnumerator> source,
            ISelector<T, TResult> selector)
            where TResult : INumber<TResult>
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Sum();

    public static TResult Sum<T, TResult, TSource, TEnumerator>(
            this VeloSequence<T, TSource, TEnumerator> source,
            Func<T, TResult> selector)
            where TResult : INumber<TResult>
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(selector).Sum();

    public static TResult Sum<T, TResult, TSource, TEnumerator, TSelector>(
            this VeloSpanSequence<T, TSource, TEnumerator> source,
            VeloSelector<T, TResult, TSelector> selector)
            where TResult : INumber<TResult>
            where TSource : IVeloSource<T, TEnumerator>, allows ref struct
            where TEnumerator : IVeloEnumerator<T>, allows ref struct
            where TSelector : struct, ISelector<T, TResult>
        => source.Select(selector).Sum();

    public static TResult Sum<T, TResult, TSource, TEnumerator>(
            this VeloSpanSequence<T, TSource, TEnumerator> source,
            ISelector<T, TResult> selector)
            where TResult : INumber<TResult>
            where TSource : IVeloSource<T, TEnumerator>, allows ref struct
            where TEnumerator : IVeloEnumerator<T>, allows ref struct
        => source.Select(selector).Sum();

    public static TResult Sum<T, TResult, TSource, TEnumerator>(
            this VeloSpanSequence<T, TSource, TEnumerator> source,
            Func<T, TResult> selector)
            where TResult : INumber<TResult>
            where TSource : IVeloSource<T, TEnumerator>, allows ref struct
            where TEnumerator : IVeloEnumerator<T>, allows ref struct
        => source.Select(selector).Sum();

    public static T Min<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        SequenceInfo info = source.Info;
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.Min<T, TEnumerator>(ref enumerator, info.IsSortedAscending);
    }

    public static T Min<T, TSource, TEnumerator>(this VeloSpanSequence<T, TSource, TEnumerator> source)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        SequenceInfo info = source.Info;
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.Min<T, TEnumerator>(ref enumerator, info.IsSortedAscending);
    }

    public static T[] ToArray<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        SequenceInfo info = source.Info;

        if (info.IsKnownEmpty)
            return [];

        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.ToArray<T, TEnumerator>(ref enumerator, info);
    }

    public static T[] ToArray<T, TSource, TEnumerator>(this VeloSpanSequence<T, TSource, TEnumerator> source)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        SequenceInfo info = source.Info;

        if (info.IsKnownEmpty)
            return [];

        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.ToArray<T, TEnumerator>(ref enumerator, info);
    }

    public static bool Any<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        if (source.Info.IsKnownEmpty || source.Info.ExactCount == 0)
            return false;

        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.Any<T, TEnumerator>(ref enumerator);
    }

    public static bool Any<T, TSource, TEnumerator, TPredicate>(this VeloSequence<T, TSource, TEnumerator> source, TPredicate predicate)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : IPredicate<T>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.Any<T, TEnumerator, TPredicate>(ref enumerator, predicate);
    }

    public static bool Any<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, Func<T, bool> predicate)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.Any(new DelegatePredicate<T>(predicate));

    public static bool All<T, TSource, TEnumerator, TPredicate>(this VeloSequence<T, TSource, TEnumerator> source, TPredicate predicate)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : IPredicate<T>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.All<T, TEnumerator, TPredicate>(ref enumerator, predicate);
    }

    public static bool All<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, Func<T, bool> predicate)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.All(new DelegatePredicate<T>(predicate));

    public static bool Contains<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, T value)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.Contains(ref enumerator, value);
    }

    public static T First<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.First<T, TEnumerator>(ref enumerator);
    }

    public static T First<T, TSource, TEnumerator, TPredicate>(this VeloSequence<T, TSource, TEnumerator> source, TPredicate predicate)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : IPredicate<T>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.First<T, TEnumerator, TPredicate>(ref enumerator, predicate);
    }

    public static T First<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, Func<T, bool> predicate)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.First(new DelegatePredicate<T>(predicate));

    public static T FirstOrDefault<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, T defaultValue = default!)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.FirstOrDefault(ref enumerator, defaultValue);
    }

    public static T FirstOrDefault<T, TSource, TEnumerator, TPredicate>(this VeloSequence<T, TSource, TEnumerator> source, TPredicate predicate, T defaultValue = default!)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : IPredicate<T>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.FirstOrDefault(ref enumerator, predicate, defaultValue);
    }

    public static T FirstOrDefault<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, Func<T, bool> predicate, T defaultValue = default!)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.FirstOrDefault(new DelegatePredicate<T>(predicate), defaultValue);

    public static T Last<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.Last<T, TEnumerator>(ref enumerator);
    }

    public static T Last<T, TSource, TEnumerator, TPredicate>(this VeloSequence<T, TSource, TEnumerator> source, TPredicate predicate)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : IPredicate<T>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.Last<T, TEnumerator, TPredicate>(ref enumerator, predicate);
    }

    public static T Last<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, Func<T, bool> predicate)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.Last(new DelegatePredicate<T>(predicate));

    public static T LastOrDefault<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, T defaultValue = default!)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.LastOrDefault(ref enumerator, defaultValue);
    }

    public static T LastOrDefault<T, TSource, TEnumerator, TPredicate>(this VeloSequence<T, TSource, TEnumerator> source, TPredicate predicate, T defaultValue = default!)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : IPredicate<T>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.LastOrDefault(ref enumerator, predicate, defaultValue);
    }

    public static T LastOrDefault<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, Func<T, bool> predicate, T defaultValue = default!)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.LastOrDefault(new DelegatePredicate<T>(predicate), defaultValue);

    public static T ElementAt<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, int index)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.ElementAt<T, TEnumerator>(ref enumerator, index);
    }

    public static T ElementAtOrDefault<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, int index, T defaultValue = default!)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.ElementAtOrDefault(ref enumerator, index, defaultValue);
    }

    public static T Max<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.Max<T, TEnumerator>(ref enumerator);
    }

    public static double Average<TSource, TEnumerator>(this VeloSequence<int, TSource, TEnumerator> source)
        where TSource : struct, IVeloSource<int, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<int>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.AverageInt(ref enumerator);
    }
    public static double Average<TSource, TEnumerator>(this VeloSequence<long, TSource, TEnumerator> source)
        where TSource : struct, IVeloSource<long, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<long>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.AverageLong(ref enumerator);
    }
    public static float Average<TSource, TEnumerator>(this VeloSequence<float, TSource, TEnumerator> source)
        where TSource : struct, IVeloSource<float, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<float>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.AverageFloat(ref enumerator);
    }
    public static double Average<TSource, TEnumerator>(this VeloSequence<double, TSource, TEnumerator> source)
        where TSource : struct, IVeloSource<double, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<double>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.AverageDouble(ref enumerator);
    }
    public static decimal Average<TSource, TEnumerator>(this VeloSequence<decimal, TSource, TEnumerator> source)
        where TSource : struct, IVeloSource<decimal, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<decimal>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.AverageDecimal(ref enumerator);
    }

    public static bool Any<T, TSource, TEnumerator>(this VeloSpanSequence<T, TSource, TEnumerator> source)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        if (source.Info.IsKnownEmpty || source.Info.ExactCount == 0)
            return false;

        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.Any<T, TEnumerator>(ref enumerator);
    }

    public static bool Any<T, TSource, TEnumerator, TPredicate>(this VeloSpanSequence<T, TSource, TEnumerator> source, TPredicate predicate)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
        where TPredicate : IPredicate<T>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.Any<T, TEnumerator, TPredicate>(ref enumerator, predicate);
    }

    public static bool Any<T, TSource, TEnumerator>(this VeloSpanSequence<T, TSource, TEnumerator> source, Func<T, bool> predicate)
            where TSource : IVeloSource<T, TEnumerator>, allows ref struct
            where TEnumerator : IVeloEnumerator<T>, allows ref struct
        => source.Any(new DelegatePredicate<T>(predicate));

    public static bool All<T, TSource, TEnumerator, TPredicate>(this VeloSpanSequence<T, TSource, TEnumerator> source, TPredicate predicate)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
        where TPredicate : IPredicate<T>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.All<T, TEnumerator, TPredicate>(ref enumerator, predicate);
    }

    public static bool All<T, TSource, TEnumerator>(this VeloSpanSequence<T, TSource, TEnumerator> source, Func<T, bool> predicate)
            where TSource : IVeloSource<T, TEnumerator>, allows ref struct
            where TEnumerator : IVeloEnumerator<T>, allows ref struct
        => source.All(new DelegatePredicate<T>(predicate));

    public static bool Contains<T, TSource, TEnumerator>(this VeloSpanSequence<T, TSource, TEnumerator> source, T value)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.Contains(ref enumerator, value);
    }

    public static T First<T, TSource, TEnumerator>(this VeloSpanSequence<T, TSource, TEnumerator> source)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.First<T, TEnumerator>(ref enumerator);
    }

    public static T First<T, TSource, TEnumerator, TPredicate>(this VeloSpanSequence<T, TSource, TEnumerator> source, TPredicate predicate)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
        where TPredicate : IPredicate<T>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.First<T, TEnumerator, TPredicate>(ref enumerator, predicate);
    }

    public static T First<T, TSource, TEnumerator>(this VeloSpanSequence<T, TSource, TEnumerator> source, Func<T, bool> predicate)
            where TSource : IVeloSource<T, TEnumerator>, allows ref struct
            where TEnumerator : IVeloEnumerator<T>, allows ref struct
        => source.First(new DelegatePredicate<T>(predicate));

    public static T FirstOrDefault<T, TSource, TEnumerator>(this VeloSpanSequence<T, TSource, TEnumerator> source, T defaultValue = default!)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.FirstOrDefault(ref enumerator, defaultValue);
    }

    public static T FirstOrDefault<T, TSource, TEnumerator, TPredicate>(this VeloSpanSequence<T, TSource, TEnumerator> source, TPredicate predicate, T defaultValue = default!)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
        where TPredicate : IPredicate<T>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.FirstOrDefault(ref enumerator, predicate, defaultValue);
    }

    public static T FirstOrDefault<T, TSource, TEnumerator>(this VeloSpanSequence<T, TSource, TEnumerator> source, Func<T, bool> predicate, T defaultValue = default!)
            where TSource : IVeloSource<T, TEnumerator>, allows ref struct
            where TEnumerator : IVeloEnumerator<T>, allows ref struct
        => source.FirstOrDefault(new DelegatePredicate<T>(predicate), defaultValue);

    public static T Last<T, TSource, TEnumerator>(this VeloSpanSequence<T, TSource, TEnumerator> source)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.Last<T, TEnumerator>(ref enumerator);
    }

    public static T Last<T, TSource, TEnumerator, TPredicate>(this VeloSpanSequence<T, TSource, TEnumerator> source, TPredicate predicate)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
        where TPredicate : IPredicate<T>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.Last<T, TEnumerator, TPredicate>(ref enumerator, predicate);
    }

    public static T Last<T, TSource, TEnumerator>(this VeloSpanSequence<T, TSource, TEnumerator> source, Func<T, bool> predicate)
            where TSource : IVeloSource<T, TEnumerator>, allows ref struct
            where TEnumerator : IVeloEnumerator<T>, allows ref struct
        => source.Last(new DelegatePredicate<T>(predicate));

    public static T LastOrDefault<T, TSource, TEnumerator>(this VeloSpanSequence<T, TSource, TEnumerator> source, T defaultValue = default!)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.LastOrDefault(ref enumerator, defaultValue);
    }

    public static T LastOrDefault<T, TSource, TEnumerator, TPredicate>(this VeloSpanSequence<T, TSource, TEnumerator> source, TPredicate predicate, T defaultValue = default!)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
        where TPredicate : IPredicate<T>
    {
        TEnumerator enumerator = source.GetEnumerator();
        return VeloTerminals.LastOrDefault(ref enumerator, predicate, defaultValue);
    }

    public static T LastOrDefault<T, TSource, TEnumerator>(this VeloSpanSequence<T, TSource, TEnumerator> source, Func<T, bool> predicate, T defaultValue = default!)
            where TSource : IVeloSource<T, TEnumerator>, allows ref struct
            where TEnumerator : IVeloEnumerator<T>, allows ref struct
        => source.LastOrDefault(new DelegatePredicate<T>(predicate), defaultValue);

    public static T ElementAt<T, TSource, TEnumerator>(this VeloSpanSequence<T, TSource, TEnumerator> source, int index)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.ElementAt<T, TEnumerator>(ref enumerator, index);
    }

    public static T ElementAtOrDefault<T, TSource, TEnumerator>(this VeloSpanSequence<T, TSource, TEnumerator> source, int index, T defaultValue = default!)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.ElementAtOrDefault(ref enumerator, index, defaultValue);
    }

    public static T Max<T, TSource, TEnumerator>(this VeloSpanSequence<T, TSource, TEnumerator> source)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.Max<T, TEnumerator>(ref enumerator);
    }

    public static double Average<TSource, TEnumerator>(this VeloSpanSequence<int, TSource, TEnumerator> source)
        where TSource : IVeloSource<int, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<int>, allows ref struct
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.AverageInt(ref enumerator);
    }
    public static double Average<TSource, TEnumerator>(this VeloSpanSequence<long, TSource, TEnumerator> source)
        where TSource : IVeloSource<long, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<long>, allows ref struct
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.AverageLong(ref enumerator);
    }
    public static float Average<TSource, TEnumerator>(this VeloSpanSequence<float, TSource, TEnumerator> source)
        where TSource : IVeloSource<float, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<float>, allows ref struct
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.AverageFloat(ref enumerator);
    }
    public static double Average<TSource, TEnumerator>(this VeloSpanSequence<double, TSource, TEnumerator> source)
        where TSource : IVeloSource<double, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<double>, allows ref struct
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.AverageDouble(ref enumerator);
    }
    public static decimal Average<TSource, TEnumerator>(this VeloSpanSequence<decimal, TSource, TEnumerator> source)
        where TSource : IVeloSource<decimal, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<decimal>, allows ref struct
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.AverageDecimal(ref enumerator);
    }


    public static VeloSequence<T, SkipSource<T, TSource, TEnumerator>, SkipEnumerator<T, TEnumerator>>
        Skip<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, int count)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);

        return new(new SkipSource<T, TSource, TEnumerator>(source.Source, count));
    }

    public static VeloSequence<T, TakeSource<T, TSource, TEnumerator>, TakeEnumerator<T, TEnumerator>>
        Take<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, int count)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);

        return new(new TakeSource<T, TSource, TEnumerator>(source.Source, count));
    }

    public static VeloSpanSequence<T, SpanSkipSource<T, TSource, TEnumerator>, SpanSkipEnumerator<T, TEnumerator>>
        Skip<T, TSource, TEnumerator>(this VeloSpanSequence<T, TSource, TEnumerator> source, int count)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);

        return new(new SpanSkipSource<T, TSource, TEnumerator>(source.Source, count));
    }

    public static VeloSpanSequence<T, SpanTakeSource<T, TSource, TEnumerator>, SpanTakeEnumerator<T, TEnumerator>>
        Take<T, TSource, TEnumerator>(this VeloSpanSequence<T, TSource, TEnumerator> source, int count)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);

        return new(new SpanTakeSource<T, TSource, TEnumerator>(source.Source, count));
    }
}
