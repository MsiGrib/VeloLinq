using VeloLinq.Interfaces;
using VeloLinq.Structures.Parallel.Abstractions;
using VeloLinq.Structures.Parallel.Operators;
using VeloLinq.Structures.Parallel.Sources;

namespace VeloLinq.Extensions;

public static partial class VeloParallelExtensions
{
    public static VeloParallelSequence<T,
        ParallelOrderedSource<T, TSource, TEnumerator, ParallelOrderByBuilder<T, TKey>>,
        ParallelArrayEnumerator<T>>
        OrderBy<T, TKey, TSource, TEnumerator>(
            this VeloParallelSequence<T, TSource, TEnumerator> source,
            Func<T, TKey> keySelector)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.OrderBy(keySelector, null);

    public static VeloParallelSequence<T,
        ParallelOrderedSource<T, TSource, TEnumerator, ParallelOrderByBuilder<T, TKey>>,
        ParallelArrayEnumerator<T>>
        OrderBy<T, TKey, TSource, TEnumerator>(
            this VeloParallelSequence<T, TSource, TEnumerator> source,
            Func<T, TKey> keySelector,
            IComparer<TKey>? comparer)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
    {
        ParallelQueryOptions orderedOptions = source.Options.WithOrdered(true);
        var builder = new ParallelOrderByBuilder<T, TKey>(keySelector, comparer, descending: false);
        return new(new ParallelOrderedSource<T, TSource, TEnumerator, ParallelOrderByBuilder<T, TKey>>(
            source.Source, builder, orderedOptions), orderedOptions);
    }

    public static VeloParallelSequence<T,
        ParallelOrderedSource<T, TSource, TEnumerator, ParallelOrderByBuilder<T, TKey>>,
        ParallelArrayEnumerator<T>>
        OrderByDescending<T, TKey, TSource, TEnumerator>(
            this VeloParallelSequence<T, TSource, TEnumerator> source,
            Func<T, TKey> keySelector)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.OrderByDescending(keySelector, null);

    public static VeloParallelSequence<T,
        ParallelOrderedSource<T, TSource, TEnumerator, ParallelOrderByBuilder<T, TKey>>,
        ParallelArrayEnumerator<T>>
        OrderByDescending<T, TKey, TSource, TEnumerator>(
            this VeloParallelSequence<T, TSource, TEnumerator> source,
            Func<T, TKey> keySelector,
            IComparer<TKey>? comparer)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
    {
        ParallelQueryOptions orderedOptions = source.Options.WithOrdered(true);
        var builder = new ParallelOrderByBuilder<T, TKey>(keySelector, comparer, descending: true);
        return new(new ParallelOrderedSource<T, TSource, TEnumerator, ParallelOrderByBuilder<T, TKey>>(
            source.Source, builder, orderedOptions), orderedOptions);
    }

    public static VeloParallelSequence<T,
        ParallelOrderedSource<T, TSource, TEnumerator, ParallelThenByBuilder<T, TKey, TPreviousBuilder>>,
        ParallelArrayEnumerator<T>>
        ThenBy<T, TKey, TSource, TEnumerator, TPreviousBuilder>(
            this VeloParallelSequence<T,
                ParallelOrderedSource<T, TSource, TEnumerator, TPreviousBuilder>,
                ParallelArrayEnumerator<T>> source,
            Func<T, TKey> keySelector)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
            where TPreviousBuilder : struct, IParallelSortBuilder<T>
        => source.ThenBy(keySelector, null);

    public static VeloParallelSequence<T,
        ParallelOrderedSource<T, TSource, TEnumerator, ParallelThenByBuilder<T, TKey, TPreviousBuilder>>,
        ParallelArrayEnumerator<T>>
        ThenBy<T, TKey, TSource, TEnumerator, TPreviousBuilder>(
            this VeloParallelSequence<T,
                ParallelOrderedSource<T, TSource, TEnumerator, TPreviousBuilder>,
                ParallelArrayEnumerator<T>> source,
            Func<T, TKey> keySelector,
            IComparer<TKey>? comparer)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
            where TPreviousBuilder : struct, IParallelSortBuilder<T>
    {
        var builder = new ParallelThenByBuilder<T, TKey, TPreviousBuilder>(
            source.Source.Builder, keySelector, comparer, descending: false);
        return new(new ParallelOrderedSource<T, TSource, TEnumerator, ParallelThenByBuilder<T, TKey, TPreviousBuilder>>(
            source.Source.InnerSource, builder, source.Options), source.Options);
    }

    public static VeloParallelSequence<T,
        ParallelOrderedSource<T, TSource, TEnumerator, ParallelThenByBuilder<T, TKey, TPreviousBuilder>>,
        ParallelArrayEnumerator<T>>
        ThenByDescending<T, TKey, TSource, TEnumerator, TPreviousBuilder>(
            this VeloParallelSequence<T,
                ParallelOrderedSource<T, TSource, TEnumerator, TPreviousBuilder>,
                ParallelArrayEnumerator<T>> source,
            Func<T, TKey> keySelector)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
            where TPreviousBuilder : struct, IParallelSortBuilder<T>
        => source.ThenByDescending(keySelector, null);

    public static VeloParallelSequence<T,
        ParallelOrderedSource<T, TSource, TEnumerator, ParallelThenByBuilder<T, TKey, TPreviousBuilder>>,
        ParallelArrayEnumerator<T>>
        ThenByDescending<T, TKey, TSource, TEnumerator, TPreviousBuilder>(
            this VeloParallelSequence<T,
                ParallelOrderedSource<T, TSource, TEnumerator, TPreviousBuilder>,
                ParallelArrayEnumerator<T>> source,
            Func<T, TKey> keySelector,
            IComparer<TKey>? comparer)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
            where TPreviousBuilder : struct, IParallelSortBuilder<T>
    {
        var builder = new ParallelThenByBuilder<T, TKey, TPreviousBuilder>(
            source.Source.Builder, keySelector, comparer, descending: true);
        return new(new ParallelOrderedSource<T, TSource, TEnumerator, ParallelThenByBuilder<T, TKey, TPreviousBuilder>>(
            source.Source.InnerSource, builder, source.Options), source.Options);
    }
}
