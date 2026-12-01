using System.Numerics;
using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Operators;
using VeloLinq.Structures.Sources;

namespace VeloLinq.Extensions;

public static partial class VeloExtensions
{
    public static VeloSequence<(int Index, T Item),
        SelectSource<T, (int Index, T Item), TSource, TEnumerator,
            IndexedDelegateSelector<T, (int Index, T Item)>>,
        SelectEnumerator<T, (int Index, T Item), TEnumerator,
            IndexedDelegateSelector<T, (int Index, T Item)>>> Index<T, TSource, TEnumerator>(
            this VeloSequence<T, TSource, TEnumerator> source)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(static (item, index) => (index, item));

    public static VeloSequence<T, ShuffleSource<T, TSource, TEnumerator>, ShuffleEnumerator<T, TEnumerator>>
        Shuffle<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new ShuffleSource<T, TSource, TEnumerator>(source.Source));

    public static VeloSequence<T, InfiniteSequenceSource<T>, InfiniteSequenceEnumerator<T>>
        InfiniteSequence<T>(T start, T step)
            where T : IAdditionOperators<T, T, T>
        => new(new InfiniteSequenceSource<T>(start, step));

    public static VeloSequence<T, SequenceSource<T>, SequenceEnumerator<T>>
        Sequence<T>(T start, T endInclusive, T step)
        where T : INumber<T>
    {
        ArgumentNullException.ThrowIfNull(start);
        ArgumentNullException.ThrowIfNull(endInclusive);
        ArgumentNullException.ThrowIfNull(step);

        if (T.IsNaN(start))
            throw new ArgumentOutOfRangeException(nameof(start));

        if (T.IsNaN(endInclusive))
            throw new ArgumentOutOfRangeException(nameof(endInclusive));

        if (T.IsNaN(step))
            throw new ArgumentOutOfRangeException(nameof(step));

        int sign = T.Sign(step);

        if (sign > 0 && endInclusive < start)
            throw new ArgumentOutOfRangeException(nameof(endInclusive));

        if (sign < 0 && endInclusive > start)
            throw new ArgumentOutOfRangeException(nameof(endInclusive));

        if (sign == 0 && endInclusive != start)
            throw new ArgumentOutOfRangeException(nameof(step));

        return new(new SequenceSource<T>(start, endInclusive, step, sign >= 0));
    }

    public static VeloSequence<TResult,
        FullJoinSource<TOuter, TInner, TKey, TResult,
            TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>,
        FullJoinEnumerator<TOuter, TInner, TKey, TResult,
            TOuterEnumerator, TInnerSource, TInnerEnumerator>>
        FullJoin<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>(
            this VeloSequence<TOuter, TOuterSource, TOuterEnumerator> outer,
            VeloSequence<TInner, TInnerSource, TInnerEnumerator> inner,
            Func<TOuter, TKey> outerKeySelector,
            Func<TInner, TKey> innerKeySelector,
            Func<TOuter?, TInner?, TResult> resultSelector,
            IEqualityComparer<TKey>? comparer = null)
            where TOuterSource : struct, IVeloSource<TOuter, TOuterEnumerator>
            where TOuterEnumerator : struct, IVeloEnumerator<TOuter>
            where TInnerSource : struct, IVeloSource<TInner, TInnerEnumerator>
            where TInnerEnumerator : struct, IVeloEnumerator<TInner>
        => new(new FullJoinSource<TOuter, TInner, TKey, TResult,
            TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>(
            outer.Source, inner.Source, outerKeySelector, innerKeySelector, resultSelector, comparer));

    public static VeloSequence<(TOuter? Outer, TInner? Inner),
        FullJoinSource<TOuter, TInner, TKey, (TOuter? Outer, TInner? Inner),
            TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>,
        FullJoinEnumerator<TOuter, TInner, TKey, (TOuter? Outer, TInner? Inner),
            TOuterEnumerator, TInnerSource, TInnerEnumerator>>
        FullJoin<TOuter, TInner, TKey, TOuterSource, TOuterEnumerator, TInnerSource, TInnerEnumerator>(
            this VeloSequence<TOuter, TOuterSource, TOuterEnumerator> outer,
            VeloSequence<TInner, TInnerSource, TInnerEnumerator> inner,
            Func<TOuter, TKey> outerKeySelector,
            Func<TInner, TKey> innerKeySelector,
            IEqualityComparer<TKey>? comparer = null)
            where TOuterSource : struct, IVeloSource<TOuter, TOuterEnumerator>
            where TOuterEnumerator : struct, IVeloEnumerator<TOuter>
            where TInnerSource : struct, IVeloSource<TInner, TInnerEnumerator>
            where TInnerEnumerator : struct, IVeloEnumerator<TInner>
        => outer.FullJoin(inner, outerKeySelector, innerKeySelector,
            static (outerItem, innerItem) => (outerItem, innerItem), comparer);

    public static VeloSequence<TResult,
        FullJoinSource<TOuter, TInner, TKey, TResult,
            TOuterSource, TOuterEnumerator, EnumerableSource<TInner>, EnumerableEnumerator<TInner>>,
        FullJoinEnumerator<TOuter, TInner, TKey, TResult,
            TOuterEnumerator, EnumerableSource<TInner>, EnumerableEnumerator<TInner>>>
        FullJoin<TOuter, TInner, TKey, TResult, TOuterSource, TOuterEnumerator>(
            this VeloSequence<TOuter, TOuterSource, TOuterEnumerator> outer,
            IEnumerable<TInner> inner,
            Func<TOuter, TKey> outerKeySelector,
            Func<TInner, TKey> innerKeySelector,
            Func<TOuter?, TInner?, TResult> resultSelector,
            IEqualityComparer<TKey>? comparer = null)
        where TOuterSource : struct, IVeloSource<TOuter, TOuterEnumerator>
        where TOuterEnumerator : struct, IVeloEnumerator<TOuter>
    {
        ArgumentNullException.ThrowIfNull(inner);

        return outer.FullJoin(inner.AsVelo(), outerKeySelector, innerKeySelector, resultSelector, comparer);
    }

    public static VeloSequence<(TOuter? Outer, TInner? Inner),
        FullJoinSource<TOuter, TInner, TKey, (TOuter? Outer, TInner? Inner),
            TOuterSource, TOuterEnumerator, EnumerableSource<TInner>, EnumerableEnumerator<TInner>>,
        FullJoinEnumerator<TOuter, TInner, TKey, (TOuter? Outer, TInner? Inner),
            TOuterEnumerator, EnumerableSource<TInner>, EnumerableEnumerator<TInner>>>
        FullJoin<TOuter, TInner, TKey, TOuterSource, TOuterEnumerator>(
            this VeloSequence<TOuter, TOuterSource, TOuterEnumerator> outer,
            IEnumerable<TInner> inner,
            Func<TOuter, TKey> outerKeySelector,
            Func<TInner, TKey> innerKeySelector,
            IEqualityComparer<TKey>? comparer = null)
        where TOuterSource : struct, IVeloSource<TOuter, TOuterEnumerator>
        where TOuterEnumerator : struct, IVeloEnumerator<TOuter>
    {
        ArgumentNullException.ThrowIfNull(inner);

        return outer.FullJoin(inner.AsVelo(), outerKeySelector, innerKeySelector, comparer);
    }
}
