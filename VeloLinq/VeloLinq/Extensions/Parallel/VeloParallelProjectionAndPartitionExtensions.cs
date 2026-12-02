using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Parallel.Abstractions;
using VeloLinq.Structures.Parallel.Operators;
using VeloLinq.Structures.Parallel.Sources;

namespace VeloLinq.Extensions;

public static partial class VeloParallelExtensions
{
    public static VeloParallelSequence<TResult,
        ParallelSelectManySource<T, TResult, TResult, TSource, TEnumerator>,
        ParallelSelectManyEnumerator<T, TResult, TResult, TEnumerator>>
        SelectMany<T, TResult, TSource, TEnumerator>(
            this VeloParallelSequence<T, TSource, TEnumerator> source,
            Func<T, IEnumerable<TResult>> selector)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new ParallelSelectManySource<T, TResult, TResult, TSource, TEnumerator>(
            source.Source, selector, static (_, item) => item, source.Options), source.Options);

    public static VeloParallelSequence<TResult,
        ParallelSelectManySource<T, TCollection, TResult, TSource, TEnumerator>,
        ParallelSelectManyEnumerator<T, TCollection, TResult, TEnumerator>>
        SelectMany<T, TCollection, TResult, TSource, TEnumerator>(
            this VeloParallelSequence<T, TSource, TEnumerator> source,
            Func<T, IEnumerable<TCollection>> collectionSelector,
            Func<T, TCollection, TResult> resultSelector)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new ParallelSelectManySource<T, TCollection, TResult, TSource, TEnumerator>(
            source.Source, collectionSelector, resultSelector, source.Options), source.Options);

    public static VeloParallelSequence<TResult,
        ParallelIndexedSelectManySource<T, TResult, TResult, TSource, TEnumerator>,
        ParallelIndexedSelectManyEnumerator<T, TResult, TResult, TEnumerator>>
        SelectMany<T, TResult, TSource, TEnumerator>(
            this VeloParallelSequence<T, TSource, TEnumerator> source,
            Func<T, int, IEnumerable<TResult>> selector)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new ParallelIndexedSelectManySource<T, TResult, TResult, TSource, TEnumerator>(
            source.Source, selector, static (_, item) => item, source.Options), source.Options);

    public static VeloParallelSequence<TResult,
        ParallelIndexedSelectManySource<T, TCollection, TResult, TSource, TEnumerator>,
        ParallelIndexedSelectManyEnumerator<T, TCollection, TResult, TEnumerator>>
        SelectMany<T, TCollection, TResult, TSource, TEnumerator>(
            this VeloParallelSequence<T, TSource, TEnumerator> source,
            Func<T, int, IEnumerable<TCollection>> collectionSelector,
            Func<T, TCollection, TResult> resultSelector)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new ParallelIndexedSelectManySource<T, TCollection, TResult, TSource, TEnumerator>(
            source.Source, collectionSelector, resultSelector, source.Options), source.Options);

    public static VeloParallelSequence<T, ParallelSkipSource<T, TSource, TEnumerator>,
        ParallelSkipEnumerator<T, TEnumerator>>
        Skip<T, TSource, TEnumerator>(
            this VeloParallelSequence<T, TSource, TEnumerator> source,
            int count)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new ParallelSkipSource<T, TSource, TEnumerator>(source.Source, count, source.Options), source.Options);

    public static VeloParallelSequence<T, ParallelTakeSource<T, TSource, TEnumerator>,
        ParallelTakeEnumerator<T, TEnumerator>>
        Take<T, TSource, TEnumerator>(
            this VeloParallelSequence<T, TSource, TEnumerator> source,
            int count)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new ParallelTakeSource<T, TSource, TEnumerator>(source.Source, count, source.Options), source.Options);

    public static VeloParallelSequence<T, ParallelSkipWhileSource<T, TSource, TEnumerator, TPredicate>,
        ParallelSkipWhileEnumerator<T, TEnumerator, TPredicate>>
        SkipWhile<T, TSource, TEnumerator, TPredicate>(
            this VeloParallelSequence<T, TSource, TEnumerator> source,
            TPredicate predicate)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
            where TPredicate : struct, IPredicate<T>
        => new(new ParallelSkipWhileSource<T, TSource, TEnumerator, TPredicate>(
            source.Source, predicate, source.Options), source.Options);

    public static VeloParallelSequence<T, ParallelSkipWhileSource<T, TSource, TEnumerator, DelegatePredicate<T>>,
        ParallelSkipWhileEnumerator<T, TEnumerator, DelegatePredicate<T>>>
        SkipWhile<T, TSource, TEnumerator>(
            this VeloParallelSequence<T, TSource, TEnumerator> source,
            Func<T, bool> predicate)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.SkipWhile(new DelegatePredicate<T>(predicate));

    public static VeloParallelSequence<T, ParallelSkipWhileSource<T, TSource, TEnumerator, IndexedDelegatePredicate<T>>,
        ParallelSkipWhileEnumerator<T, TEnumerator, IndexedDelegatePredicate<T>>>
        SkipWhile<T, TSource, TEnumerator>(
            this VeloParallelSequence<T, TSource, TEnumerator> source,
            Func<T, int, bool> predicate)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.SkipWhile(new IndexedDelegatePredicate<T>(predicate));

    public static VeloParallelSequence<T, ParallelTakeWhileSource<T, TSource, TEnumerator, TPredicate>,
        ParallelTakeWhileEnumerator<T, TEnumerator, TPredicate>>
        TakeWhile<T, TSource, TEnumerator, TPredicate>(
            this VeloParallelSequence<T, TSource, TEnumerator> source,
            TPredicate predicate)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
            where TPredicate : struct, IPredicate<T>
        => new(new ParallelTakeWhileSource<T, TSource, TEnumerator, TPredicate>(
            source.Source, predicate, source.Options), source.Options);

    public static VeloParallelSequence<T, ParallelTakeWhileSource<T, TSource, TEnumerator, DelegatePredicate<T>>,
        ParallelTakeWhileEnumerator<T, TEnumerator, DelegatePredicate<T>>>
        TakeWhile<T, TSource, TEnumerator>(
            this VeloParallelSequence<T, TSource, TEnumerator> source,
            Func<T, bool> predicate)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.TakeWhile(new DelegatePredicate<T>(predicate));

    public static VeloParallelSequence<T, ParallelTakeWhileSource<T, TSource, TEnumerator, IndexedDelegatePredicate<T>>,
        ParallelTakeWhileEnumerator<T, TEnumerator, IndexedDelegatePredicate<T>>>
        TakeWhile<T, TSource, TEnumerator>(
            this VeloParallelSequence<T, TSource, TEnumerator> source,
            Func<T, int, bool> predicate)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.TakeWhile(new IndexedDelegatePredicate<T>(predicate));

    public static VeloParallelSequence<T,
        ParallelConcatSource<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>,
        ParallelConcatEnumerator<T, TFirstEnumerator, TSecondEnumerator>>
        Concat<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>(
            this VeloParallelSequence<T, TFirstSource, TFirstEnumerator> first,
            VeloParallelSequence<T, TSecondSource, TSecondEnumerator> second)
            where TFirstSource : struct, IVeloParallelSource<T, TFirstEnumerator>
            where TFirstEnumerator : struct, IVeloEnumerator<T>
            where TSecondSource : struct, IVeloParallelSource<T, TSecondEnumerator>
            where TSecondEnumerator : struct, IVeloEnumerator<T>
        => new(new ParallelConcatSource<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>(
            first.Source, second.Source, first.Options), first.Options);

    public static VeloParallelSequence<T,
        ParallelConcatSource<T, TFirstSource, TFirstEnumerator, ParallelEnumerableSource<T>, ParallelEnumerableEnumerator<T>>,
        ParallelConcatEnumerator<T, TFirstEnumerator, ParallelEnumerableEnumerator<T>>>
        Concat<T, TFirstSource, TFirstEnumerator>(
            this VeloParallelSequence<T, TFirstSource, TFirstEnumerator> first,
            IEnumerable<T> second)
            where TFirstSource : struct, IVeloParallelSource<T, TFirstEnumerator>
            where TFirstEnumerator : struct, IVeloEnumerator<T>
    {
        ArgumentNullException.ThrowIfNull(second);
        return first.Concat(second.AsVeloParallel());
    }

    public static VeloParallelSequence<T, ParallelDefaultIfEmptySource<T, TSource, TEnumerator>,
        ParallelDefaultIfEmptyEnumerator<T, TEnumerator>>
        DefaultIfEmpty<T, TSource, TEnumerator>(
            this VeloParallelSequence<T, TSource, TEnumerator> source)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new ParallelDefaultIfEmptySource<T, TSource, TEnumerator>(source.Source, default!, source.Options), source.Options);

    public static VeloParallelSequence<T, ParallelDefaultIfEmptySource<T, TSource, TEnumerator>,
        ParallelDefaultIfEmptyEnumerator<T, TEnumerator>>
        DefaultIfEmpty<T, TSource, TEnumerator>(
            this VeloParallelSequence<T, TSource, TEnumerator> source,
            T defaultValue)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new ParallelDefaultIfEmptySource<T, TSource, TEnumerator>(source.Source, defaultValue, source.Options), source.Options);

    public static VeloParallelSequence<T, ParallelReverseSource<T, TSource, TEnumerator>,
        ParallelReverseEnumerator<T, TEnumerator>>
        Reverse<T, TSource, TEnumerator>(
            this VeloParallelSequence<T, TSource, TEnumerator> source)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new ParallelReverseSource<T, TSource, TEnumerator>(source.Source, source.Options), source.Options);

    public static VeloParallelSequence<TResult,
        ParallelZipSource<TFirst, TSecond, TResult, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>,
        ParallelZipEnumerator<TFirst, TSecond, TResult, TFirstEnumerator, TSecondEnumerator>>
        Zip<TFirst, TSecond, TResult, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>(
            this VeloParallelSequence<TFirst, TFirstSource, TFirstEnumerator> first,
            VeloParallelSequence<TSecond, TSecondSource, TSecondEnumerator> second,
            Func<TFirst, TSecond, TResult> resultSelector)
            where TFirstSource : struct, IVeloParallelSource<TFirst, TFirstEnumerator>
            where TFirstEnumerator : struct, IVeloEnumerator<TFirst>
            where TSecondSource : struct, IVeloParallelSource<TSecond, TSecondEnumerator>
            where TSecondEnumerator : struct, IVeloEnumerator<TSecond>
        => new(new ParallelZipSource<TFirst, TSecond, TResult, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>(
            first.Source, second.Source, resultSelector, first.Options), first.Options);

    public static VeloParallelSequence<TResult,
        ParallelZipSource<TFirst, TSecond, TResult, TFirstSource, TFirstEnumerator,
            ParallelEnumerableSource<TSecond>, ParallelEnumerableEnumerator<TSecond>>,
        ParallelZipEnumerator<TFirst, TSecond, TResult, TFirstEnumerator, ParallelEnumerableEnumerator<TSecond>>>
        Zip<TFirst, TSecond, TResult, TFirstSource, TFirstEnumerator>(
            this VeloParallelSequence<TFirst, TFirstSource, TFirstEnumerator> first,
            IEnumerable<TSecond> second,
            Func<TFirst, TSecond, TResult> resultSelector)
            where TFirstSource : struct, IVeloParallelSource<TFirst, TFirstEnumerator>
            where TFirstEnumerator : struct, IVeloEnumerator<TFirst>
    {
        ArgumentNullException.ThrowIfNull(second);
        return first.Zip(second.AsVeloParallel(), resultSelector);
    }
}
