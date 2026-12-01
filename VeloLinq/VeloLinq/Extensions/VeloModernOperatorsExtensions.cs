using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Operators;
using VeloLinq.Structures.Sources;

namespace VeloLinq.Extensions;

public static partial class VeloExtensions
{
    public static VeloSequence<T, TakeRangeSource<T, TSource, TEnumerator>, TakeRangeEnumerator<T, TEnumerator>>
        Take<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, Range range)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new TakeRangeSource<T, TSource, TEnumerator>(source.Source, range));

    public static VeloSequence<(TFirst First, TSecond Second, TThird Third),
        ZipThreeSource<TFirst, TSecond, TThird, (TFirst First, TSecond Second, TThird Third),
            TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator, TThirdSource, TThirdEnumerator>,
        ZipThreeEnumerator<TFirst, TSecond, TThird, (TFirst First, TSecond Second, TThird Third),
            TFirstEnumerator, TSecondEnumerator, TThirdEnumerator>>
        Zip<TFirst, TSecond, TThird, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator,
            TThirdSource, TThirdEnumerator>(
            this VeloSequence<TFirst, TFirstSource, TFirstEnumerator> first,
            VeloSequence<TSecond, TSecondSource, TSecondEnumerator> second,
            VeloSequence<TThird, TThirdSource, TThirdEnumerator> third)
        where TFirstSource : struct, IVeloSource<TFirst, TFirstEnumerator>
        where TFirstEnumerator : struct, IVeloEnumerator<TFirst>
        where TSecondSource : struct, IVeloSource<TSecond, TSecondEnumerator>
        where TSecondEnumerator : struct, IVeloEnumerator<TSecond>
        where TThirdSource : struct, IVeloSource<TThird, TThirdEnumerator>
        where TThirdEnumerator : struct, IVeloEnumerator<TThird>
    {
        static (TFirst First, TSecond Second, TThird Third) resultSelector(TFirst a, TSecond b, TThird c) => (a, b, c);

        return new(
            new ZipThreeSource
            <
                TFirst,
                TSecond,
                TThird,
                (TFirst First, TSecond Second, TThird Third),
                TFirstSource,
                TFirstEnumerator,
                TSecondSource,
                TSecondEnumerator,
                TThirdSource,
                TThirdEnumerator
            >
            (
                first.Source,
                second.Source,
                third.Source,
                resultSelector
            )
        );
    }

    public static VeloSequence<TResult,
        ZipThreeSource<TFirst, TSecond, TThird, TResult,
            TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator, TThirdSource, TThirdEnumerator>,
        ZipThreeEnumerator<TFirst, TSecond, TThird, TResult,
            TFirstEnumerator, TSecondEnumerator, TThirdEnumerator>>
        Zip<TFirst, TSecond, TThird, TResult, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator,
            TThirdSource, TThirdEnumerator>(
            this VeloSequence<TFirst, TFirstSource, TFirstEnumerator> first,
            VeloSequence<TSecond, TSecondSource, TSecondEnumerator> second,
            VeloSequence<TThird, TThirdSource, TThirdEnumerator> third,
            Func<TFirst, TSecond, TThird, TResult> resultSelector)
        where TFirstSource : struct, IVeloSource<TFirst, TFirstEnumerator>
        where TFirstEnumerator : struct, IVeloEnumerator<TFirst>
        where TSecondSource : struct, IVeloSource<TSecond, TSecondEnumerator>
        where TSecondEnumerator : struct, IVeloEnumerator<TSecond>
        where TThirdSource : struct, IVeloSource<TThird, TThirdEnumerator>
        where TThirdEnumerator : struct, IVeloEnumerator<TThird>
    {
        ArgumentNullException.ThrowIfNull(resultSelector);

        return new(
            new ZipThreeSource
            <
                TFirst,
                TSecond,
                TThird,
                TResult,
                TFirstSource,
                TFirstEnumerator,
                TSecondSource,
                TSecondEnumerator,
                TThirdSource,
                TThirdEnumerator
            >
            (
                first.Source,
                second.Source,
                third.Source,
                resultSelector
            )
        );
    }

    public static VeloSequence<(TFirst First, TSecond Second, TThird Third),
        ZipThreeSource<TFirst, TSecond, TThird, (TFirst First, TSecond Second, TThird Third),
            TFirstSource, TFirstEnumerator,
            EnumerableSource<TSecond>, EnumerableEnumerator<TSecond>,
            EnumerableSource<TThird>, EnumerableEnumerator<TThird>>,
        ZipThreeEnumerator<TFirst, TSecond, TThird, (TFirst First, TSecond Second, TThird Third),
            TFirstEnumerator, EnumerableEnumerator<TSecond>, EnumerableEnumerator<TThird>>>
        Zip<TFirst, TSecond, TThird, TFirstSource, TFirstEnumerator>(
            this VeloSequence<TFirst, TFirstSource, TFirstEnumerator> first,
            IEnumerable<TSecond> second,
            IEnumerable<TThird> third)
        where TFirstSource : struct, IVeloSource<TFirst, TFirstEnumerator>
        where TFirstEnumerator : struct, IVeloEnumerator<TFirst>
    {
        ArgumentNullException.ThrowIfNull(second);
        ArgumentNullException.ThrowIfNull(third);

        static (TFirst First, TSecond Second, TThird Third) resultSelector(TFirst a, TSecond b, TThird c) => (a, b, c);

        return new(
            new ZipThreeSource
            <
                TFirst,
                TSecond,
                TThird,
                (TFirst First, TSecond Second, TThird Third),
                TFirstSource,
                TFirstEnumerator,
                EnumerableSource<TSecond>,
                EnumerableEnumerator<TSecond>,
                EnumerableSource<TThird>,
                EnumerableEnumerator<TThird>
            >
            (
                first.Source,
                new EnumerableSource<TSecond>(second),
                new EnumerableSource<TThird>(third),
resultSelector
            )
        );
    }

    public static VeloSequence<TResult,
        ZipThreeSource<TFirst, TSecond, TThird, TResult,
            TFirstSource, TFirstEnumerator,
            EnumerableSource<TSecond>, EnumerableEnumerator<TSecond>,
            EnumerableSource<TThird>, EnumerableEnumerator<TThird>>,
        ZipThreeEnumerator<TFirst, TSecond, TThird, TResult,
            TFirstEnumerator, EnumerableEnumerator<TSecond>, EnumerableEnumerator<TThird>>>
        Zip<TFirst, TSecond, TThird, TResult, TFirstSource, TFirstEnumerator>(
            this VeloSequence<TFirst, TFirstSource, TFirstEnumerator> first,
            IEnumerable<TSecond> second,
            IEnumerable<TThird> third,
            Func<TFirst, TSecond, TThird, TResult> resultSelector)
        where TFirstSource : struct, IVeloSource<TFirst, TFirstEnumerator>
        where TFirstEnumerator : struct, IVeloEnumerator<TFirst>
    {
        ArgumentNullException.ThrowIfNull(second);
        ArgumentNullException.ThrowIfNull(third);
        ArgumentNullException.ThrowIfNull(resultSelector);

        return new(
            new ZipThreeSource
            <
            TFirst,
            TSecond,
            TThird,
            TResult,
            TFirstSource, TFirstEnumerator,
            EnumerableSource<TSecond>,
            EnumerableEnumerator<TSecond>,
            EnumerableSource<TThird>,
            EnumerableEnumerator<TThird>
            >
            (
                first.Source,
                new EnumerableSource<TSecond>(second),
                new EnumerableSource<TThird>(third),
                resultSelector
            )
        );
    }

    public static VeloSequence<TResult,
        OuterJoinSource<TOuter, TInner, TKey, TResult,
            TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>,
        OuterJoinEnumerator<TOuter, TInner, TKey, TResult,
            TOuterEnumerator, TInnerSource, TInnerEnumerator>>
        LeftJoin<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>(
            this VeloSequence<TOuter, TOuterSource, TOuterEnumerator> outer,
            VeloSequence<TInner, TInnerSource, TInnerEnumerator> inner,
            Func<TOuter, TKey> outerKeySelector,
            Func<TInner, TKey> innerKeySelector,
            Func<TOuter, TInner, TResult> resultSelector,
            IEqualityComparer<TKey>? comparer = null)
            where TOuterSource : struct, IVeloSource<TOuter, TOuterEnumerator>
            where TOuterEnumerator : struct, IVeloEnumerator<TOuter>
            where TInnerSource : struct, IVeloSource<TInner, TInnerEnumerator>
            where TInnerEnumerator : struct, IVeloEnumerator<TInner>
        => new(new OuterJoinSource<TOuter, TInner, TKey, TResult,
            TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>(
            outer.Source, inner.Source, outerKeySelector, innerKeySelector, resultSelector, comparer));

    public static VeloSequence<TResult,
        OuterJoinSource<TInner, TOuter, TKey, TResult,
            TInnerSource, TInnerEnumerator, TOuterSource, TOuterEnumerator>,
        OuterJoinEnumerator<TInner, TOuter, TKey, TResult,
            TInnerEnumerator, TOuterSource, TOuterEnumerator>>
        RightJoin<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>(
            this VeloSequence<TOuter, TOuterSource, TOuterEnumerator> outer,
            VeloSequence<TInner, TInnerSource, TInnerEnumerator> inner,
            Func<TOuter, TKey> outerKeySelector,
            Func<TInner, TKey> innerKeySelector,
            Func<TOuter, TInner, TResult> resultSelector,
            IEqualityComparer<TKey>? comparer = null)
        where TOuterSource : struct, IVeloSource<TOuter, TOuterEnumerator>
        where TOuterEnumerator : struct, IVeloEnumerator<TOuter>
        where TInnerSource : struct, IVeloSource<TInner, TInnerEnumerator>
        where TInnerEnumerator : struct, IVeloEnumerator<TInner>
    {
        ArgumentNullException.ThrowIfNull(resultSelector);

        return new(
            new OuterJoinSource
            <
                TInner,
                TOuter,
                TKey,
                TResult,
                TInnerSource,
                TInnerEnumerator,
                TOuterSource,
                TOuterEnumerator
            >
            (
                inner.Source,
                outer.Source,
                innerKeySelector,
                outerKeySelector,
                (innerItem, outerItem) => resultSelector(outerItem, innerItem),
                comparer
            )
        );
    }

    public static VeloSequence<TResult,
        OuterJoinSource<TOuter, TInner, TKey, TResult,
            TOuterSource, TOuterEnumerator, EnumerableSource<TInner>, EnumerableEnumerator<TInner>>,
        OuterJoinEnumerator<TOuter, TInner, TKey, TResult,
            TOuterEnumerator, EnumerableSource<TInner>, EnumerableEnumerator<TInner>>>
        LeftJoin<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator>(
            this VeloSequence<TOuter, TOuterSource, TOuterEnumerator> outer,
            IEnumerable<TInner> inner,
            Func<TOuter, TKey> outerKeySelector,
            Func<TInner, TKey> innerKeySelector,
            Func<TOuter, TInner, TResult> resultSelector,
            IEqualityComparer<TKey>? comparer = null)
        where TOuterSource : struct, IVeloSource<TOuter, TOuterEnumerator>
        where TOuterEnumerator : struct, IVeloEnumerator<TOuter>
    {
        ArgumentNullException.ThrowIfNull(inner);

        return outer.LeftJoin(inner.AsVelo(), outerKeySelector, innerKeySelector, resultSelector, comparer);
    }

    public static VeloSequence<TResult,
        OuterJoinSource<TInner, TOuter, TKey, TResult,
            EnumerableSource<TInner>, EnumerableEnumerator<TInner>, TOuterSource, TOuterEnumerator>,
        OuterJoinEnumerator<TInner, TOuter, TKey, TResult,
            EnumerableEnumerator<TInner>, TOuterSource, TOuterEnumerator>>
        RightJoin<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator>(
            this VeloSequence<TOuter, TOuterSource, TOuterEnumerator> outer,
            IEnumerable<TInner> inner,
            Func<TOuter, TKey> outerKeySelector,
            Func<TInner, TKey> innerKeySelector,
            Func<TOuter, TInner, TResult> resultSelector,
            IEqualityComparer<TKey>? comparer = null)
        where TOuterSource : struct, IVeloSource<TOuter, TOuterEnumerator>
        where TOuterEnumerator : struct, IVeloEnumerator<TOuter>
    {
        ArgumentNullException.ThrowIfNull(inner);

        return outer.RightJoin(inner.AsVelo(), outerKeySelector, innerKeySelector, resultSelector, comparer);
    }
    public static VeloSequence<(TOuter Outer, TInner? Inner),
        OuterJoinSource<TOuter, TInner, TKey, (TOuter Outer, TInner? Inner), TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>,
        OuterJoinEnumerator<TOuter, TInner, TKey, (TOuter Outer, TInner? Inner), TOuterEnumerator, TInnerSource, TInnerEnumerator>>
        LeftJoin<TOuter, TInner, TKey, TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>(
            this VeloSequence<TOuter, TOuterSource, TOuterEnumerator> outer,
            VeloSequence<TInner, TInnerSource, TInnerEnumerator> inner,
            Func<TOuter, TKey> outerKeySelector,
            Func<TInner, TKey> innerKeySelector,
            IEqualityComparer<TKey>? comparer = null)
            where TOuterSource : struct, IVeloSource<TOuter, TOuterEnumerator>
            where TOuterEnumerator : struct, IVeloEnumerator<TOuter>
            where TInnerSource : struct, IVeloSource<TInner, TInnerEnumerator>
            where TInnerEnumerator : struct, IVeloEnumerator<TInner>
        => outer.LeftJoin(inner, outerKeySelector, innerKeySelector,
            static (outerItem, innerItem) => (outerItem, (TInner?)innerItem), comparer);

    public static VeloSequence<(TOuter Outer, TInner? Inner),
        OuterJoinSource<TOuter, TInner, TKey, (TOuter Outer, TInner? Inner), TOuterSource, TOuterEnumerator, EnumerableSource<TInner>, EnumerableEnumerator<TInner>>,
        OuterJoinEnumerator<TOuter, TInner, TKey, (TOuter Outer, TInner? Inner), TOuterEnumerator, EnumerableSource<TInner>, EnumerableEnumerator<TInner>>>
        LeftJoin<TOuter, TInner, TKey, TOuterSource, TOuterEnumerator>(
            this VeloSequence<TOuter, TOuterSource, TOuterEnumerator> outer,
            IEnumerable<TInner> inner,
            Func<TOuter, TKey> outerKeySelector,
            Func<TInner, TKey> innerKeySelector,
            IEqualityComparer<TKey>? comparer = null)
        where TOuterSource : struct, IVeloSource<TOuter, TOuterEnumerator>
        where TOuterEnumerator : struct, IVeloEnumerator<TOuter>
    {
        ArgumentNullException.ThrowIfNull(inner);

        return outer.LeftJoin(inner.AsVelo(), outerKeySelector, innerKeySelector, comparer);
    }

    public static VeloSequence<(TOuter? Outer, TInner Inner),
        OuterJoinSource<TInner, TOuter, TKey, (TOuter? Outer, TInner Inner), TInnerSource, TInnerEnumerator, TOuterSource, TOuterEnumerator>,
        OuterJoinEnumerator<TInner, TOuter, TKey, (TOuter? Outer, TInner Inner), TInnerEnumerator, TOuterSource, TOuterEnumerator>>
        RightJoin<TOuter, TInner, TKey, TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>(
            this VeloSequence<TOuter, TOuterSource, TOuterEnumerator> outer,
            VeloSequence<TInner, TInnerSource, TInnerEnumerator> inner,
            Func<TOuter, TKey> outerKeySelector,
            Func<TInner, TKey> innerKeySelector,
            IEqualityComparer<TKey>? comparer = null)
            where TOuterSource : struct, IVeloSource<TOuter, TOuterEnumerator>
            where TOuterEnumerator : struct, IVeloEnumerator<TOuter>
            where TInnerSource : struct, IVeloSource<TInner, TInnerEnumerator>
            where TInnerEnumerator : struct, IVeloEnumerator<TInner>
        => outer.RightJoin(inner, outerKeySelector, innerKeySelector,
            static (outerItem, innerItem) => ((TOuter?)outerItem, innerItem), comparer);

    public static VeloSequence<(TOuter? Outer, TInner Inner),
        OuterJoinSource<TInner, TOuter, TKey, (TOuter? Outer, TInner Inner), EnumerableSource<TInner>, EnumerableEnumerator<TInner>, TOuterSource, TOuterEnumerator>,
        OuterJoinEnumerator<TInner, TOuter, TKey, (TOuter? Outer, TInner Inner), EnumerableEnumerator<TInner>, TOuterSource, TOuterEnumerator>>
        RightJoin<TOuter, TInner, TKey, TOuterSource, TOuterEnumerator>(
            this VeloSequence<TOuter, TOuterSource, TOuterEnumerator> outer,
            IEnumerable<TInner> inner,
            Func<TOuter, TKey> outerKeySelector,
            Func<TInner, TKey> innerKeySelector,
            IEqualityComparer<TKey>? comparer = null)
        where TOuterSource : struct, IVeloSource<TOuter, TOuterEnumerator>
        where TOuterEnumerator : struct, IVeloEnumerator<TOuter>
    {
        ArgumentNullException.ThrowIfNull(inner);

        return outer.RightJoin(inner.AsVelo(), outerKeySelector, innerKeySelector, comparer);
    }
}
