using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Operators;
using VeloLinq.Structures.Sources;

namespace VeloLinq.Extensions;

public static partial class VeloExtensions
{
    public static VeloSequence<IGrouping<TKey, T>, GroupBySource<T, TKey, T, TSource, TEnumerator>, GroupByEnumerator<T, TKey, T, TEnumerator>>
        GroupBy<T, TKey, TSource, TEnumerator>(
            this VeloSequence<T, TSource, TEnumerator> source,
            Func<T, TKey> keySelector,
            IEqualityComparer<TKey>? comparer = null)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new GroupBySource<T, TKey, T, TSource, TEnumerator>(source.Source, keySelector, static item => item, comparer));

    public static VeloSequence<IGrouping<TKey, TElement>, GroupBySource<T, TKey, TElement, TSource, TEnumerator>, GroupByEnumerator<T, TKey, TElement, TEnumerator>>
        GroupBy<T, TKey, TElement, TSource, TEnumerator>(
            this VeloSequence<T, TSource, TEnumerator> source,
            Func<T, TKey> keySelector,
            Func<T, TElement> elementSelector,
            IEqualityComparer<TKey>? comparer = null)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new GroupBySource<T, TKey, TElement, TSource, TEnumerator>(source.Source, keySelector, elementSelector, comparer));

    public static VeloSequence<TResult,
        GroupByResultSource<T, TKey, T, TResult, TSource, TEnumerator>,
        GroupByResultEnumerator<T, TKey, T, TResult, TEnumerator>>
        GroupBy<T, TKey, TResult, TSource, TEnumerator>(
            this VeloSequence<T, TSource, TEnumerator> source,
            Func<T, TKey> keySelector,
            Func<TKey, IEnumerable<T>, TResult> resultSelector,
            IEqualityComparer<TKey>? comparer = null)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new GroupByResultSource<T, TKey, T, TResult, TSource, TEnumerator>(source.Source, keySelector, static item => item, resultSelector, comparer));

    public static VeloSequence<TResult,
        GroupByResultSource<T, TKey, TElement, TResult, TSource, TEnumerator>,
        GroupByResultEnumerator<T, TKey, TElement, TResult, TEnumerator>>
        GroupBy<T, TKey, TElement, TResult, TSource, TEnumerator>(
            this VeloSequence<T, TSource, TEnumerator> source,
            Func<T, TKey> keySelector,
            Func<T, TElement> elementSelector,
            Func<TKey, IEnumerable<TElement>, TResult> resultSelector,
            IEqualityComparer<TKey>? comparer = null)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new GroupByResultSource<T, TKey, TElement, TResult, TSource, TEnumerator>(
            source.Source, keySelector, elementSelector, resultSelector, comparer));

    public static ILookup<TKey, T> ToLookup<T, TKey, TSource, TEnumerator>(
            this VeloSequence<T, TSource, TEnumerator> source,
            Func<T, TKey> keySelector,
            IEqualityComparer<TKey>? comparer = null)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.ToLookup(keySelector, static item => item, comparer);

    public static ILookup<TKey, TElement> ToLookup<T, TKey, TElement, TSource, TEnumerator>(
        this VeloSequence<T, TSource, TEnumerator> source,
        Func<T, TKey> keySelector,
        Func<T, TElement> elementSelector,
        IEqualityComparer<TKey>? comparer = null)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        ArgumentNullException.ThrowIfNull(keySelector);
        ArgumentNullException.ThrowIfNull(elementSelector);
        LookupCache<TKey, TElement> lookup = new(comparer);
        TEnumerator enumerator = source.GetEnumerator();

        try
        {
            while (enumerator.MoveNext())
            {
                T item = enumerator.Current;
                lookup.Add(keySelector(item), elementSelector(item));
            }
        }
        finally
        {
            enumerator.Dispose();
        }

        return new VeloLookup<TKey, TElement>(lookup);
    }

    public static VeloSequence<TResult,
        JoinSource<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>,
        JoinEnumerator<TOuter, TInner, TKey, TResult, TOuterEnumerator, TInnerSource, TInnerEnumerator>>
        Join<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>(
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
        => new(new JoinSource<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>(
            outer.Source, inner.Source, outerKeySelector, innerKeySelector, resultSelector, comparer));

    public static VeloSequence<TResult,
        JoinSource<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator, EnumerableSource<TInner>, EnumerableEnumerator<TInner>>,
        JoinEnumerator<TOuter, TInner, TKey, TResult, TOuterEnumerator, EnumerableSource<TInner>, EnumerableEnumerator<TInner>>>
        Join<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator>(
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

            return outer.Join(inner.AsVelo(), outerKeySelector, innerKeySelector, resultSelector, comparer);
        }

    public static VeloSequence<(TOuter Outer, TInner Inner),
        JoinSource<TOuter, TInner, TKey, (TOuter Outer, TInner Inner), TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>,
        JoinEnumerator<TOuter, TInner, TKey, (TOuter Outer, TInner Inner), TOuterEnumerator, TInnerSource, TInnerEnumerator>>
        Join<TOuter, TInner, TKey, TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>(
            this VeloSequence<TOuter, TOuterSource, TOuterEnumerator> outer,
            VeloSequence<TInner, TInnerSource, TInnerEnumerator> inner,
            Func<TOuter, TKey> outerKeySelector,
            Func<TInner, TKey> innerKeySelector,
            IEqualityComparer<TKey>? comparer = null)
            where TOuterSource : struct, IVeloSource<TOuter, TOuterEnumerator>
            where TOuterEnumerator : struct, IVeloEnumerator<TOuter>
            where TInnerSource : struct, IVeloSource<TInner, TInnerEnumerator>
            where TInnerEnumerator : struct, IVeloEnumerator<TInner>
        => outer.Join(inner, outerKeySelector, innerKeySelector,
            static (outerItem, innerItem) => (outerItem, innerItem), comparer);

    public static VeloSequence<(TOuter Outer, TInner Inner),
        JoinSource<TOuter, TInner, TKey, (TOuter Outer, TInner Inner), TOuterSource, TOuterEnumerator, EnumerableSource<TInner>, EnumerableEnumerator<TInner>>,
        JoinEnumerator<TOuter, TInner, TKey, (TOuter Outer, TInner Inner), TOuterEnumerator, EnumerableSource<TInner>, EnumerableEnumerator<TInner>>>
        Join<TOuter, TInner, TKey, TOuterSource, TOuterEnumerator>(
            this VeloSequence<TOuter, TOuterSource, TOuterEnumerator> outer,
            IEnumerable<TInner> inner,
            Func<TOuter, TKey> outerKeySelector,
            Func<TInner, TKey> innerKeySelector,
            IEqualityComparer<TKey>? comparer = null)
        where TOuterSource : struct, IVeloSource<TOuter, TOuterEnumerator>
        where TOuterEnumerator : struct, IVeloEnumerator<TOuter>
    {
        ArgumentNullException.ThrowIfNull(inner);

        return outer.Join(inner.AsVelo(), outerKeySelector, innerKeySelector, comparer);
    }

    public static VeloSequence<TResult,
        GroupJoinSource<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>,
        GroupJoinEnumerator<TOuter, TInner, TKey, TResult, TOuterEnumerator, TInnerSource, TInnerEnumerator>>
        GroupJoin<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>(
            this VeloSequence<TOuter, TOuterSource, TOuterEnumerator> outer,
            VeloSequence<TInner, TInnerSource, TInnerEnumerator> inner,
            Func<TOuter, TKey> outerKeySelector,
            Func<TInner, TKey> innerKeySelector,
            Func<TOuter, IEnumerable<TInner>, TResult> resultSelector,
            IEqualityComparer<TKey>? comparer = null)
            where TOuterSource : struct, IVeloSource<TOuter, TOuterEnumerator>
            where TOuterEnumerator : struct, IVeloEnumerator<TOuter>
            where TInnerSource : struct, IVeloSource<TInner, TInnerEnumerator>
            where TInnerEnumerator : struct, IVeloEnumerator<TInner>
        => new(new GroupJoinSource<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>(
            outer.Source, inner.Source, outerKeySelector, innerKeySelector, resultSelector, comparer));

    public static VeloSequence<TResult,
        GroupJoinSource<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator, EnumerableSource<TInner>, EnumerableEnumerator<TInner>>,
        GroupJoinEnumerator<TOuter, TInner, TKey, TResult, TOuterEnumerator, EnumerableSource<TInner>, EnumerableEnumerator<TInner>>>
        GroupJoin<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator>(
            this VeloSequence<TOuter, TOuterSource, TOuterEnumerator> outer,
            IEnumerable<TInner> inner,
            Func<TOuter, TKey> outerKeySelector,
            Func<TInner, TKey> innerKeySelector,
            Func<TOuter, IEnumerable<TInner>, TResult> resultSelector,
            IEqualityComparer<TKey>? comparer = null)
        where TOuterSource : struct, IVeloSource<TOuter, TOuterEnumerator>
        where TOuterEnumerator : struct, IVeloEnumerator<TOuter>
    {
        ArgumentNullException.ThrowIfNull(inner);

        return outer.GroupJoin(inner.AsVelo(), outerKeySelector, innerKeySelector, resultSelector, comparer);
    }

    public static VeloSequence<IGrouping<TOuter, TInner>,
        GroupJoinSource<TOuter, TInner, TKey, IGrouping<TOuter, TInner>, TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>,
        GroupJoinEnumerator<TOuter, TInner, TKey, IGrouping<TOuter, TInner>, TOuterEnumerator, TInnerSource, TInnerEnumerator>>
        GroupJoin<TOuter, TInner, TKey, TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>(
            this VeloSequence<TOuter, TOuterSource, TOuterEnumerator> outer,
            VeloSequence<TInner, TInnerSource, TInnerEnumerator> inner,
            Func<TOuter, TKey> outerKeySelector,
            Func<TInner, TKey> innerKeySelector,
            IEqualityComparer<TKey>? comparer = null)
            where TOuterSource : struct, IVeloSource<TOuter, TOuterEnumerator>
            where TOuterEnumerator : struct, IVeloEnumerator<TOuter>
            where TInnerSource : struct, IVeloSource<TInner, TInnerEnumerator>
            where TInnerEnumerator : struct, IVeloEnumerator<TInner>
        => outer.GroupJoin(inner, outerKeySelector, innerKeySelector,
            static (outerItem, group) => (IGrouping<TOuter, TInner>)new VeloGroupJoinGrouping<TOuter, TInner>(outerItem, group), comparer);

    public static VeloSequence<IGrouping<TOuter, TInner>,
        GroupJoinSource<TOuter, TInner, TKey, IGrouping<TOuter, TInner>, TOuterSource, TOuterEnumerator, EnumerableSource<TInner>, EnumerableEnumerator<TInner>>,
        GroupJoinEnumerator<TOuter, TInner, TKey, IGrouping<TOuter, TInner>, TOuterEnumerator, EnumerableSource<TInner>, EnumerableEnumerator<TInner>>>
        GroupJoin<TOuter, TInner, TKey, TOuterSource, TOuterEnumerator>(
            this VeloSequence<TOuter, TOuterSource, TOuterEnumerator> outer,
            IEnumerable<TInner> inner,
            Func<TOuter, TKey> outerKeySelector,
            Func<TInner, TKey> innerKeySelector,
            IEqualityComparer<TKey>? comparer = null)
        where TOuterSource : struct, IVeloSource<TOuter, TOuterEnumerator>
        where TOuterEnumerator : struct, IVeloEnumerator<TOuter>
    {
        ArgumentNullException.ThrowIfNull(inner);

        return outer.GroupJoin(inner.AsVelo(), outerKeySelector, innerKeySelector, comparer);
    }
}