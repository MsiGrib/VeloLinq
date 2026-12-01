using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Operators;

namespace VeloLinq.Extensions;

public static partial class VeloExtensions
{
    public static VeloSequence<T, WhereSource<T, TSource, TEnumerator, IndexedDelegatePredicate<T>>, WhereEnumerator<T, TEnumerator, IndexedDelegatePredicate<T>>>
        Where<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, Func<T, int, bool> predicate)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.Where(new IndexedDelegatePredicate<T>(predicate));

    public static VeloSequence<TResult, SelectSource<T, TResult, TSource, TEnumerator, IndexedDelegateSelector<T, TResult>>, SelectEnumerator<T, TResult, TEnumerator, IndexedDelegateSelector<T, TResult>>>
        Select<T, TResult, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, Func<T, int, TResult> selector)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        ArgumentNullException.ThrowIfNull(selector);

        return new(
            new SelectSource<T, TResult, TSource, TEnumerator, IndexedDelegateSelector<T, TResult>>(
                source.Source,
                new IndexedDelegateSelector<T, TResult>(selector)
            )
        );
    }

    public static VeloSequence<T, SkipWhileSource<T, TSource, TEnumerator, TPredicate>, SkipWhileEnumerator<T, TEnumerator, TPredicate>>
        SkipWhile<T, TSource, TEnumerator, TPredicate>(this VeloSequence<T, TSource, TEnumerator> source, TPredicate predicate)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
            where TPredicate : struct, IPredicate<T>
        => new(new SkipWhileSource<T, TSource, TEnumerator, TPredicate>(source.Source, predicate));

    public static VeloSequence<T, SkipWhileSource<T, TSource, TEnumerator, DelegatePredicate<T>>, SkipWhileEnumerator<T, TEnumerator, DelegatePredicate<T>>>
        SkipWhile<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, Func<T, bool> predicate)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.SkipWhile(new DelegatePredicate<T>(predicate));

    public static VeloSequence<T, SkipWhileSource<T, TSource, TEnumerator, IndexedDelegatePredicate<T>>, SkipWhileEnumerator<T, TEnumerator, IndexedDelegatePredicate<T>>>
        SkipWhile<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, Func<T, int, bool> predicate)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.SkipWhile(new IndexedDelegatePredicate<T>(predicate));

    public static VeloSequence<T, TakeWhileSource<T, TSource, TEnumerator, TPredicate>, TakeWhileEnumerator<T, TEnumerator, TPredicate>>
        TakeWhile<T, TSource, TEnumerator, TPredicate>(this VeloSequence<T, TSource, TEnumerator> source, TPredicate predicate)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
            where TPredicate : struct, IPredicate<T>
        => new(new TakeWhileSource<T, TSource, TEnumerator, TPredicate>(source.Source, predicate));

    public static VeloSequence<T, TakeWhileSource<T, TSource, TEnumerator, DelegatePredicate<T>>, TakeWhileEnumerator<T, TEnumerator, DelegatePredicate<T>>>
        TakeWhile<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, Func<T, bool> predicate)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.TakeWhile(new DelegatePredicate<T>(predicate));

    public static VeloSequence<T, TakeWhileSource<T, TSource, TEnumerator, IndexedDelegatePredicate<T>>, TakeWhileEnumerator<T, TEnumerator, IndexedDelegatePredicate<T>>>
        TakeWhile<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, Func<T, int, bool> predicate)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.TakeWhile(new IndexedDelegatePredicate<T>(predicate));

    public static VeloSequence<T, AppendSource<T, TSource, TEnumerator>, AppendEnumerator<T, TEnumerator>>
        Append<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, T element)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new AppendSource<T, TSource, TEnumerator>(source.Source, element));

    public static VeloSequence<T, PrependSource<T, TSource, TEnumerator>, PrependEnumerator<T, TEnumerator>>
        Prepend<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, T element)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new PrependSource<T, TSource, TEnumerator>(source.Source, element));

    public static VeloSequence<T, ConcatSource<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>, ConcatEnumerator<T, TFirstEnumerator, TSecondSource, TSecondEnumerator>>
        Concat<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>(
            this VeloSequence<T, TFirstSource, TFirstEnumerator> first,
            VeloSequence<T, TSecondSource, TSecondEnumerator> second)
            where TFirstSource : struct, IVeloSource<T, TFirstEnumerator>
            where TFirstEnumerator : struct, IVeloEnumerator<T>
            where TSecondSource : struct, IVeloSource<T, TSecondEnumerator>
            where TSecondEnumerator : struct, IVeloEnumerator<T>
        => new(new ConcatSource<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>(first.Source, second.Source));

    public static VeloSequence<T, DefaultIfEmptySource<T, TSource, TEnumerator>, DefaultIfEmptyEnumerator<T, TEnumerator>>
        DefaultIfEmpty<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, T defaultValue = default!)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new DefaultIfEmptySource<T, TSource, TEnumerator>(source.Source, defaultValue));

    public static VeloSequence<T, DistinctSource<T, TSource, TEnumerator>, DistinctEnumerator<T, TEnumerator>>
        Distinct<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, IEqualityComparer<T>? comparer = null)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new DistinctSource<T, TSource, TEnumerator>(source.Source, comparer));

    public static VeloSequence<T, ReverseSource<T, TSource, TEnumerator>, ReverseEnumerator<T, TSource, TEnumerator>>
        Reverse<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new ReverseSource<T, TSource, TEnumerator>(source.Source));

    public static VeloSequence<TResult, ZipSource<TFirst, TSecond, TResult, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator, ZipDelegateSelector<TFirst, TSecond, TResult>>,
        ZipEnumerator<TFirst, TSecond, TResult, TFirstEnumerator, TSecondEnumerator, ZipDelegateSelector<TFirst, TSecond, TResult>>>
        Zip<TFirst, TSecond, TResult, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>(
            this VeloSequence<TFirst, TFirstSource, TFirstEnumerator> first,
            VeloSequence<TSecond, TSecondSource, TSecondEnumerator> second,
            Func<TFirst, TSecond, TResult> resultSelector)
        where TFirstSource : struct, IVeloSource<TFirst, TFirstEnumerator>
        where TFirstEnumerator : struct, IVeloEnumerator<TFirst>
        where TSecondSource : struct, IVeloSource<TSecond, TSecondEnumerator>
        where TSecondEnumerator : struct, IVeloEnumerator<TSecond>
    {
        ArgumentNullException.ThrowIfNull(resultSelector);
        var selector = new ZipDelegateSelector<TFirst, TSecond, TResult>(resultSelector);

        return new(
            new ZipSource<
                TFirst,
                TSecond,
                TResult,
                TFirstSource,
                TFirstEnumerator,
                TSecondSource,
                TSecondEnumerator,
                ZipDelegateSelector<TFirst, TSecond, TResult>>
            (
                first.Source,
                second.Source,
                selector
            )
        );
    }

    public static VeloSequence<T[], ChunkSource<T, TSource, TEnumerator>, ChunkEnumerator<T, TEnumerator>>
        Chunk<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, int size)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new ChunkSource<T, TSource, TEnumerator>(source.Source, size));
}
