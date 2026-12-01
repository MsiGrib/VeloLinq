using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Operators;
using VeloLinq.Structures.Sources;

namespace VeloLinq.Extensions;

public static partial class VeloExtensions
{
    public static VeloSequence<int, RangeSource, RangeEnumerator> Range(int start, int count)
        => new(new RangeSource(start, count));

    public static VeloSequence<T, RepeatSource<T>, RepeatEnumerator<T>> Repeat<T>(T element, int count)
        => new(new RepeatSource<T>(element, count));

    public static VeloSequence<T, ArraySource<T>, ArrayEnumerator<T>> Empty<T>()
        => Array.Empty<T>().AsVelo();

    public static VeloSequence<T, EnumerableSource<T>, EnumerableEnumerator<T>> AsVelo<T>(this IEnumerable<T> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return new VeloSequence<T, EnumerableSource<T>, EnumerableEnumerator<T>>(new EnumerableSource<T>(source));
    }

    public static VeloSequence<object?, EnumerableSource<object?>, EnumerableEnumerator<object?>> AsVelo(
        this System.Collections.IEnumerable source)
    {
        ArgumentNullException.ThrowIfNull(source);
        IEnumerable<object?> typed = Enumerable.Cast<object?>(source);

        return new VeloSequence<object?, EnumerableSource<object?>, EnumerableEnumerator<object?>>(new EnumerableSource<object?>(typed));
    }

    public static VeloSequence<T, ConcatSource<T, TFirstSource, TFirstEnumerator, EnumerableSource<T>, EnumerableEnumerator<T>>,
        ConcatEnumerator<T, TFirstEnumerator, EnumerableSource<T>, EnumerableEnumerator<T>>>
        Concat<T, TFirstSource, TFirstEnumerator>(
            this VeloSequence<T, TFirstSource, TFirstEnumerator> first,
            IEnumerable<T> second)
        where TFirstSource : struct, IVeloSource<T, TFirstEnumerator>
        where TFirstEnumerator : struct, IVeloEnumerator<T>
    {
        ArgumentNullException.ThrowIfNull(second);
        VeloSequence<T, EnumerableSource<T>, EnumerableEnumerator<T>> secondSequence = second.AsVelo();

        return first.Concat(secondSequence);
    }

    public static VeloSequence<TResult, SelectManySource<T, TResult, TResult, TSource, TEnumerator>,
        SelectManyEnumerator<T, TResult, TResult, TEnumerator>>
        SelectMany<T, TResult, TSource, TEnumerator>(
            this VeloSequence<T, TSource, TEnumerator> source,
            Func<T, IEnumerable<TResult>> collectionSelector)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new SelectManySource<T, TResult, TResult, TSource, TEnumerator>(
            source.Source, collectionSelector, static (_, item) => item));

    public static VeloSequence<TResult, SelectManySource<T, TCollection, TResult, TSource, TEnumerator>,
        SelectManyEnumerator<T, TCollection, TResult, TEnumerator>>
        SelectMany<T, TCollection, TResult, TSource, TEnumerator>(
            this VeloSequence<T, TSource, TEnumerator> source,
            Func<T, IEnumerable<TCollection>> collectionSelector,
            Func<T, TCollection, TResult> resultSelector)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new SelectManySource<T, TCollection, TResult, TSource, TEnumerator>(source.Source, collectionSelector, resultSelector));

    public static VeloSequence<TResult, IndexedSelectManySource<T, TResult, TResult, TSource, TEnumerator>,
        IndexedSelectManyEnumerator<T, TResult, TResult, TEnumerator>>
        SelectMany<T, TResult, TSource, TEnumerator>(
            this VeloSequence<T, TSource, TEnumerator> source,
            Func<T, int, IEnumerable<TResult>> collectionSelector)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new IndexedSelectManySource<T, TResult, TResult, TSource, TEnumerator>(
            source.Source, collectionSelector, static (_, item) => item));

    public static VeloSequence<TResult, IndexedSelectManySource<T, TCollection, TResult, TSource, TEnumerator>,
        IndexedSelectManyEnumerator<T, TCollection, TResult, TEnumerator>>
        SelectMany<T, TCollection, TResult, TSource, TEnumerator>(
            this VeloSequence<T, TSource, TEnumerator> source,
            Func<T, int, IEnumerable<TCollection>> collectionSelector,
            Func<T, TCollection, TResult> resultSelector)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new IndexedSelectManySource<T, TCollection, TResult, TSource, TEnumerator>(source.Source, collectionSelector, resultSelector));

    public static VeloSequence<T, ExceptSource<T, TSource, TEnumerator>, ExceptEnumerator<T, TEnumerator>>
        Except<T, TSource, TEnumerator>(
            this VeloSequence<T, TSource, TEnumerator> source,
            IEnumerable<T> second,
            IEqualityComparer<T>? comparer = null)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new ExceptSource<T, TSource, TEnumerator>(source.Source, second, comparer));

    public static VeloSequence<T, IntersectSource<T, TSource, TEnumerator>, IntersectEnumerator<T, TEnumerator>>
        Intersect<T, TSource, TEnumerator>(
            this VeloSequence<T, TSource, TEnumerator> source,
            IEnumerable<T> second,
            IEqualityComparer<T>? comparer = null)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new IntersectSource<T, TSource, TEnumerator>(source.Source, second, comparer));

    public static VeloSequence<T, DistinctSource<T, ConcatSource<T, TSource, TEnumerator, EnumerableSource<T>, EnumerableEnumerator<T>>,
        ConcatEnumerator<T, TEnumerator, EnumerableSource<T>, EnumerableEnumerator<T>>>,
        DistinctEnumerator<T, ConcatEnumerator<T, TEnumerator, EnumerableSource<T>, EnumerableEnumerator<T>>>>
        Union<T, TSource, TEnumerator>(
            this VeloSequence<T, TSource, TEnumerator> source,
            IEnumerable<T> second,
            IEqualityComparer<T>? comparer = null)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.Concat(second).Distinct(comparer);

    public static VeloSequence<T, ExceptBySource<T, TKey, TSource, TEnumerator>, ExceptByEnumerator<T, TKey, TEnumerator>>
        ExceptBy<T, TKey, TSource, TEnumerator>(
            this VeloSequence<T, TSource, TEnumerator> source,
            IEnumerable<TKey> second,
            Func<T, TKey> keySelector,
            IEqualityComparer<TKey>? comparer = null)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new ExceptBySource<T, TKey, TSource, TEnumerator>(source.Source, second, keySelector, comparer));

    public static VeloSequence<T, IntersectBySource<T, TKey, TSource, TEnumerator>, IntersectByEnumerator<T, TKey, TEnumerator>>
        IntersectBy<T, TKey, TSource, TEnumerator>(
            this VeloSequence<T, TSource, TEnumerator> source,
            IEnumerable<TKey> second,
            Func<T, TKey> keySelector,
            IEqualityComparer<TKey>? comparer = null)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new IntersectBySource<T, TKey, TSource, TEnumerator>(source.Source, second, keySelector, comparer));

    public static VeloSequence<T,
        DistinctBySource<T, TKey, ConcatSource<T, TSource, TEnumerator, EnumerableSource<T>, EnumerableEnumerator<T>>,
            ConcatEnumerator<T, TEnumerator, EnumerableSource<T>, EnumerableEnumerator<T>>>,
        DistinctByEnumerator<T, TKey, ConcatEnumerator<T, TEnumerator, EnumerableSource<T>, EnumerableEnumerator<T>>>>
        UnionBy<T, TKey, TSource, TEnumerator>(
            this VeloSequence<T, TSource, TEnumerator> source,
            IEnumerable<T> second,
            Func<T, TKey> keySelector,
            IEqualityComparer<TKey>? comparer = null)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.Concat(second).DistinctBy(keySelector, comparer);

    public static VeloSequence<T, DistinctBySource<T, TKey, TSource, TEnumerator>, DistinctByEnumerator<T, TKey, TEnumerator>>
        DistinctBy<T, TKey, TSource, TEnumerator>(
            this VeloSequence<T, TSource, TEnumerator> source,
            Func<T, TKey> keySelector,
            IEqualityComparer<TKey>? comparer = null)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new DistinctBySource<T, TKey, TSource, TEnumerator>(source.Source, keySelector, comparer));

    public static VeloSequence<T, SkipLastSource<T, TSource, TEnumerator>, SkipLastEnumerator<T, TEnumerator>>
        SkipLast<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, int count)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new SkipLastSource<T, TSource, TEnumerator>(source.Source, count));

    public static VeloSequence<T, TakeLastSource<T, TSource, TEnumerator>, TakeLastEnumerator<T, TEnumerator>>
        TakeLast<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, int count)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new TakeLastSource<T, TSource, TEnumerator>(source.Source, count));

    public static VeloSequence<T,
        DistinctSource<T, ConcatSource<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>, ConcatEnumerator<T, TFirstEnumerator, TSecondSource, TSecondEnumerator>>,
        DistinctEnumerator<T, ConcatEnumerator<T, TFirstEnumerator, TSecondSource, TSecondEnumerator>>>
        Union<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>(
            this VeloSequence<T, TFirstSource, TFirstEnumerator> first,
            VeloSequence<T, TSecondSource, TSecondEnumerator> second,
            IEqualityComparer<T>? comparer = null)
            where TFirstSource : struct, IVeloSource<T, TFirstEnumerator>
            where TFirstEnumerator : struct, IVeloEnumerator<T>
            where TSecondSource : struct, IVeloSource<T, TSecondEnumerator>
            where TSecondEnumerator : struct, IVeloEnumerator<T>
        => first.Concat(second).Distinct(comparer);

    public static VeloSequence<(TFirst First, TSecond Second),
        ZipSource<TFirst, TSecond, (TFirst First, TSecond Second), TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator, ZipDelegateSelector<TFirst, TSecond, (TFirst First, TSecond Second)>>,
        ZipEnumerator<TFirst, TSecond, (TFirst First, TSecond Second), TFirstEnumerator, TSecondEnumerator, ZipDelegateSelector<TFirst, TSecond, (TFirst First, TSecond Second)>>> Zip<TFirst, TSecond, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>(
            this VeloSequence<TFirst, TFirstSource, TFirstEnumerator> first,
            VeloSequence<TSecond, TSecondSource, TSecondEnumerator> second)
            where TFirstSource : struct, IVeloSource<TFirst, TFirstEnumerator>
            where TFirstEnumerator : struct, IVeloEnumerator<TFirst>
            where TSecondSource : struct, IVeloSource<TSecond, TSecondEnumerator>
            where TSecondEnumerator : struct, IVeloEnumerator<TSecond>
        => first.Zip(second, static (left, right) => (left, right));

    public static VeloSequence<TResult,
        ZipSource<TFirst, TSecond, TResult, TFirstSource, TFirstEnumerator, EnumerableSource<TSecond>, EnumerableEnumerator<TSecond>, ZipDelegateSelector<TFirst, TSecond, TResult>>,
        ZipEnumerator<TFirst, TSecond, TResult, TFirstEnumerator, EnumerableEnumerator<TSecond>, ZipDelegateSelector<TFirst, TSecond, TResult>>>
        Zip<TFirst, TSecond, TResult, TFirstSource, TFirstEnumerator>(
            this VeloSequence<TFirst, TFirstSource, TFirstEnumerator> first,
            IEnumerable<TSecond> second,
            Func<TFirst, TSecond, TResult> resultSelector)
        where TFirstSource : struct, IVeloSource<TFirst, TFirstEnumerator>
        where TFirstEnumerator : struct, IVeloEnumerator<TFirst>
    {
        ArgumentNullException.ThrowIfNull(second);

        return first.Zip(second.AsVelo(), resultSelector);
    }

    public static VeloSequence
        <
        (TFirst First, TSecond Second),
        ZipSource
        <
            TFirst,
            TSecond,
            (TFirst First, TSecond Second),
            TFirstSource,
            TFirstEnumerator,
            EnumerableSource<TSecond>,
            EnumerableEnumerator<TSecond>,
            ZipDelegateSelector<TFirst, TSecond, (TFirst First, TSecond Second)>
        >,
        ZipEnumerator
        <
            TFirst,
            TSecond,
            (TFirst First, TSecond Second),
            TFirstEnumerator,
            EnumerableEnumerator<TSecond>,
            ZipDelegateSelector<TFirst, TSecond, (TFirst First, TSecond Second)>>
        >
        Zip<TFirst, TSecond, TFirstSource, TFirstEnumerator>(
            this VeloSequence<TFirst, TFirstSource, TFirstEnumerator> first,
            IEnumerable<TSecond> second)
            where TFirstSource : struct, IVeloSource<TFirst, TFirstEnumerator>
            where TFirstEnumerator : struct, IVeloEnumerator<TFirst>
        => first.Zip(second, static (left, right) => (left, right));

    public static T ElementAt<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, Index index)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        int offset;

        if (!index.IsFromEnd)
        {
            offset = index.Value;
        }
        else if (source.Info.ExactCount is int exactCount)
        {
            offset = index.GetOffset(exactCount);
        }
        else
        {
            T[] items = source.ToArray();
            offset = index.GetOffset(items.Length);

            if ((uint)offset >= (uint)items.Length)
                throw new ArgumentOutOfRangeException(nameof(index));

            return items[offset];
        }

        return source.ElementAt(offset);
    }

    public static T ElementAtOrDefault<T, TSource, TEnumerator>(
        this VeloSequence<T, TSource, TEnumerator> source,
        Index index,
        T defaultValue = default!)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        int offset;

        if (!index.IsFromEnd)
        {
            offset = index.Value;
        }
        else if (source.Info.ExactCount is int exactCount)
        {
            offset = index.GetOffset(exactCount);
        }
        else
        {
            T[] items = source.ToArray();
            offset = index.GetOffset(items.Length);

            return (uint)offset < (uint)items.Length ? items[offset] : defaultValue;
        }

        return source.ElementAtOrDefault(offset, defaultValue);
    }
}