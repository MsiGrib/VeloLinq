using VeloLinq.Interfaces;
using VeloLinq.Structures.Parallel.Abstractions;
using VeloLinq.Structures.Parallel.Operators;
using VeloLinq.Structures.Parallel.Sources;

namespace VeloLinq.Extensions;

public static partial class VeloParallelExtensions
{
    public static VeloParallelSequence<IGrouping<TKey, T>,
        ParallelGroupBySource<T, TKey, T, TSource, TEnumerator>,
        ParallelArrayEnumerator<IGrouping<TKey, T>>>
        GroupBy<T, TKey, TSource, TEnumerator>(
            this VeloParallelSequence<T, TSource, TEnumerator> source,
            Func<T, TKey> keySelector)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.GroupBy(keySelector, (IEqualityComparer<TKey>?)null);

    public static VeloParallelSequence<IGrouping<TKey, T>,
        ParallelGroupBySource<T, TKey, T, TSource, TEnumerator>,
        ParallelArrayEnumerator<IGrouping<TKey, T>>>
        GroupBy<T, TKey, TSource, TEnumerator>(
            this VeloParallelSequence<T, TSource, TEnumerator> source,
            Func<T, TKey> keySelector,
            IEqualityComparer<TKey>? comparer)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new ParallelGroupBySource<T, TKey, T, TSource, TEnumerator>(
            source.Source, keySelector, static item => item, comparer, source.Options), source.Options);

    public static VeloParallelSequence<IGrouping<TKey, TElement>,
        ParallelGroupBySource<T, TKey, TElement, TSource, TEnumerator>,
        ParallelArrayEnumerator<IGrouping<TKey, TElement>>>
        GroupBy<T, TKey, TElement, TSource, TEnumerator>(
            this VeloParallelSequence<T, TSource, TEnumerator> source,
            Func<T, TKey> keySelector,
            Func<T, TElement> elementSelector)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.GroupBy(keySelector, elementSelector, (IEqualityComparer<TKey>?)null);

    public static VeloParallelSequence<IGrouping<TKey, TElement>,
        ParallelGroupBySource<T, TKey, TElement, TSource, TEnumerator>,
        ParallelArrayEnumerator<IGrouping<TKey, TElement>>>
        GroupBy<T, TKey, TElement, TSource, TEnumerator>(
            this VeloParallelSequence<T, TSource, TEnumerator> source,
            Func<T, TKey> keySelector,
            Func<T, TElement> elementSelector,
            IEqualityComparer<TKey>? comparer)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new ParallelGroupBySource<T, TKey, TElement, TSource, TEnumerator>(
            source.Source, keySelector, elementSelector, comparer, source.Options), source.Options);

    public static VeloParallelSequence<TResult,
        ParallelGroupByResultSource<T, TKey, T, TResult, TSource, TEnumerator>,
        ParallelArrayEnumerator<TResult>>
        GroupBy<T, TKey, TResult, TSource, TEnumerator>(
            this VeloParallelSequence<T, TSource, TEnumerator> source,
            Func<T, TKey> keySelector,
            Func<TKey, IEnumerable<T>, TResult> resultSelector)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.GroupBy(keySelector, resultSelector, null);

    public static VeloParallelSequence<TResult,
        ParallelGroupByResultSource<T, TKey, T, TResult, TSource, TEnumerator>,
        ParallelArrayEnumerator<TResult>>
        GroupBy<T, TKey, TResult, TSource, TEnumerator>(
            this VeloParallelSequence<T, TSource, TEnumerator> source,
            Func<T, TKey> keySelector,
            Func<TKey, IEnumerable<T>, TResult> resultSelector,
            IEqualityComparer<TKey>? comparer)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new ParallelGroupByResultSource<T, TKey, T, TResult, TSource, TEnumerator>(
            source.Source, keySelector, static item => item, resultSelector, comparer, source.Options), source.Options);

    public static VeloParallelSequence<TResult,
        ParallelGroupByResultSource<T, TKey, TElement, TResult, TSource, TEnumerator>,
        ParallelArrayEnumerator<TResult>>
        GroupBy<T, TKey, TElement, TResult, TSource, TEnumerator>(
            this VeloParallelSequence<T, TSource, TEnumerator> source,
            Func<T, TKey> keySelector,
            Func<T, TElement> elementSelector,
            Func<TKey, IEnumerable<TElement>, TResult> resultSelector)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.GroupBy(keySelector, elementSelector, resultSelector, null);

    public static VeloParallelSequence<TResult,
        ParallelGroupByResultSource<T, TKey, TElement, TResult, TSource, TEnumerator>,
        ParallelArrayEnumerator<TResult>>
        GroupBy<T, TKey, TElement, TResult, TSource, TEnumerator>(
            this VeloParallelSequence<T, TSource, TEnumerator> source,
            Func<T, TKey> keySelector,
            Func<T, TElement> elementSelector,
            Func<TKey, IEnumerable<TElement>, TResult> resultSelector,
            IEqualityComparer<TKey>? comparer)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new ParallelGroupByResultSource<T, TKey, TElement, TResult, TSource, TEnumerator>(
            source.Source, keySelector, elementSelector, resultSelector, comparer, source.Options), source.Options);

    public static VeloParallelSequence<TResult,
        ParallelJoinSource<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>,
        ParallelArrayEnumerator<TResult>>
        Join<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>(
            this VeloParallelSequence<TOuter, TOuterSource, TOuterEnumerator> outer,
            VeloParallelSequence<TInner, TInnerSource, TInnerEnumerator> inner,
            Func<TOuter, TKey> outerKeySelector,
            Func<TInner, TKey> innerKeySelector,
            Func<TOuter, TInner, TResult> resultSelector)
            where TOuterSource : struct, IVeloParallelSource<TOuter, TOuterEnumerator>
            where TOuterEnumerator : struct, IVeloEnumerator<TOuter>
            where TInnerSource : struct, IVeloParallelSource<TInner, TInnerEnumerator>
            where TInnerEnumerator : struct, IVeloEnumerator<TInner>
        => outer.Join(inner, outerKeySelector, innerKeySelector, resultSelector, null);

    public static VeloParallelSequence<TResult,
        ParallelJoinSource<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>,
        ParallelArrayEnumerator<TResult>>
        Join<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>(
            this VeloParallelSequence<TOuter, TOuterSource, TOuterEnumerator> outer,
            VeloParallelSequence<TInner, TInnerSource, TInnerEnumerator> inner,
            Func<TOuter, TKey> outerKeySelector,
            Func<TInner, TKey> innerKeySelector,
            Func<TOuter, TInner, TResult> resultSelector,
            IEqualityComparer<TKey>? comparer)
            where TOuterSource : struct, IVeloParallelSource<TOuter, TOuterEnumerator>
            where TOuterEnumerator : struct, IVeloEnumerator<TOuter>
            where TInnerSource : struct, IVeloParallelSource<TInner, TInnerEnumerator>
            where TInnerEnumerator : struct, IVeloEnumerator<TInner>
        => new(new ParallelJoinSource<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>(
            outer.Source, inner.Source, outerKeySelector, innerKeySelector, resultSelector, comparer, outer.Options), outer.Options);

    public static VeloParallelSequence<TResult,
        ParallelJoinSource<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator,
            ParallelEnumerableSource<TInner>, ParallelEnumerableEnumerator<TInner>>,
        ParallelArrayEnumerator<TResult>>
        Join<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator>(
            this VeloParallelSequence<TOuter, TOuterSource, TOuterEnumerator> outer,
            IEnumerable<TInner> inner,
            Func<TOuter, TKey> outerKeySelector,
            Func<TInner, TKey> innerKeySelector,
            Func<TOuter, TInner, TResult> resultSelector)
            where TOuterSource : struct, IVeloParallelSource<TOuter, TOuterEnumerator>
            where TOuterEnumerator : struct, IVeloEnumerator<TOuter>
    {
        ArgumentNullException.ThrowIfNull(inner);
        return outer.Join(inner.AsVeloParallel(), outerKeySelector, innerKeySelector, resultSelector, null);
    }

    public static VeloParallelSequence<TResult,
        ParallelJoinSource<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator,
            ParallelEnumerableSource<TInner>, ParallelEnumerableEnumerator<TInner>>,
        ParallelArrayEnumerator<TResult>>
        Join<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator>(
            this VeloParallelSequence<TOuter, TOuterSource, TOuterEnumerator> outer,
            IEnumerable<TInner> inner,
            Func<TOuter, TKey> outerKeySelector,
            Func<TInner, TKey> innerKeySelector,
            Func<TOuter, TInner, TResult> resultSelector,
            IEqualityComparer<TKey>? comparer)
            where TOuterSource : struct, IVeloParallelSource<TOuter, TOuterEnumerator>
            where TOuterEnumerator : struct, IVeloEnumerator<TOuter>
    {
        ArgumentNullException.ThrowIfNull(inner);
        return outer.Join(inner.AsVeloParallel(), outerKeySelector, innerKeySelector, resultSelector, comparer);
    }

    public static VeloParallelSequence<TResult,
        ParallelGroupJoinSource<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>,
        ParallelArrayEnumerator<TResult>>
        GroupJoin<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>(
            this VeloParallelSequence<TOuter, TOuterSource, TOuterEnumerator> outer,
            VeloParallelSequence<TInner, TInnerSource, TInnerEnumerator> inner,
            Func<TOuter, TKey> outerKeySelector,
            Func<TInner, TKey> innerKeySelector,
            Func<TOuter, IEnumerable<TInner>, TResult> resultSelector)
            where TOuterSource : struct, IVeloParallelSource<TOuter, TOuterEnumerator>
            where TOuterEnumerator : struct, IVeloEnumerator<TOuter>
            where TInnerSource : struct, IVeloParallelSource<TInner, TInnerEnumerator>
            where TInnerEnumerator : struct, IVeloEnumerator<TInner>
        => outer.GroupJoin(inner, outerKeySelector, innerKeySelector, resultSelector, null);

    public static VeloParallelSequence<TResult,
        ParallelGroupJoinSource<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>,
        ParallelArrayEnumerator<TResult>>
        GroupJoin<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>(
            this VeloParallelSequence<TOuter, TOuterSource, TOuterEnumerator> outer,
            VeloParallelSequence<TInner, TInnerSource, TInnerEnumerator> inner,
            Func<TOuter, TKey> outerKeySelector,
            Func<TInner, TKey> innerKeySelector,
            Func<TOuter, IEnumerable<TInner>, TResult> resultSelector,
            IEqualityComparer<TKey>? comparer)
            where TOuterSource : struct, IVeloParallelSource<TOuter, TOuterEnumerator>
            where TOuterEnumerator : struct, IVeloEnumerator<TOuter>
            where TInnerSource : struct, IVeloParallelSource<TInner, TInnerEnumerator>
            where TInnerEnumerator : struct, IVeloEnumerator<TInner>
        => new(new ParallelGroupJoinSource<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>(
            outer.Source, inner.Source, outerKeySelector, innerKeySelector, resultSelector, comparer, outer.Options), outer.Options);

    public static VeloParallelSequence<TResult,
        ParallelGroupJoinSource<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator,
            ParallelEnumerableSource<TInner>, ParallelEnumerableEnumerator<TInner>>,
        ParallelArrayEnumerator<TResult>>
        GroupJoin<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator>(
            this VeloParallelSequence<TOuter, TOuterSource, TOuterEnumerator> outer,
            IEnumerable<TInner> inner,
            Func<TOuter, TKey> outerKeySelector,
            Func<TInner, TKey> innerKeySelector,
            Func<TOuter, IEnumerable<TInner>, TResult> resultSelector)
            where TOuterSource : struct, IVeloParallelSource<TOuter, TOuterEnumerator>
            where TOuterEnumerator : struct, IVeloEnumerator<TOuter>
    {
        ArgumentNullException.ThrowIfNull(inner);
        return outer.GroupJoin(inner.AsVeloParallel(), outerKeySelector, innerKeySelector, resultSelector, null);
    }

    public static VeloParallelSequence<TResult,
        ParallelGroupJoinSource<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator,
            ParallelEnumerableSource<TInner>, ParallelEnumerableEnumerator<TInner>>,
        ParallelArrayEnumerator<TResult>>
        GroupJoin<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator>(
            this VeloParallelSequence<TOuter, TOuterSource, TOuterEnumerator> outer,
            IEnumerable<TInner> inner,
            Func<TOuter, TKey> outerKeySelector,
            Func<TInner, TKey> innerKeySelector,
            Func<TOuter, IEnumerable<TInner>, TResult> resultSelector,
            IEqualityComparer<TKey>? comparer)
            where TOuterSource : struct, IVeloParallelSource<TOuter, TOuterEnumerator>
            where TOuterEnumerator : struct, IVeloEnumerator<TOuter>
    {
        ArgumentNullException.ThrowIfNull(inner);
        return outer.GroupJoin(inner.AsVeloParallel(), outerKeySelector, innerKeySelector, resultSelector, comparer);
    }
}
