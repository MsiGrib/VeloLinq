using System.Collections;
using System.Collections.Concurrent;
using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Parallel.Abstractions;
using VeloLinq.Structures.Parallel.Operators;
using VeloLinq.Structures.Parallel.Sources;
using VeloLinq.Structures.Sources;

namespace VeloLinq.Extensions;

public static partial class VeloParallelExtensions
{
    public static VeloParallelSequence<T, ParallelArraySource<T>, ParallelArrayEnumerator<T>> AsVeloParallel<T>(this T[] source)
    {
        ArgumentNullException.ThrowIfNull(source);
        return new(new ParallelArraySource<T>(source), ParallelQueryOptions.Default);
    }

    public static VeloParallelSequence<T, ParallelListSource<T>, ParallelListEnumerator<T>> AsVeloParallel<T>(this List<T> source)
    {
        ArgumentNullException.ThrowIfNull(source);
        return new(new ParallelListSource<T>(source), ParallelQueryOptions.Default);
    }

    public static VeloParallelSequence<T, ParallelEnumerableSource<T>, ParallelEnumerableEnumerator<T>> AsVeloParallel<T>(
        this IEnumerable<T> source)
    {
        ArgumentNullException.ThrowIfNull(source);
        return new(new ParallelEnumerableSource<T>(source), ParallelQueryOptions.Default);
    }

    public static VeloParallelSequence<object?, ParallelNonGenericEnumerableSource, ParallelNonGenericEnumerableEnumerator>
        AsVeloParallel(this IEnumerable source)
    {
        ArgumentNullException.ThrowIfNull(source);
        return new(new ParallelNonGenericEnumerableSource(source), ParallelQueryOptions.Default);
    }

    public static VeloParallelSequence<T, ParallelPartitionerSource<T>, ParallelPartitionerEnumerator<T>>
        AsVeloParallel<T>(this Partitioner<T> source)
    {
        ArgumentNullException.ThrowIfNull(source);
        return new(new ParallelPartitionerSource<T>(source), ParallelQueryOptions.Default);
    }

    public static VeloParallelSequence<T, ParallelArraySource<T>, ParallelArrayEnumerator<T>>
        AsParallel<T>(this VeloSequence<T, ArraySource<T>, ArrayEnumerator<T>> source)
        => new(new ParallelArraySource<T>(source.Source.Items), ParallelQueryOptions.Default);

    public static VeloParallelSequence<T, ParallelListSource<T>, ParallelListEnumerator<T>>
        AsParallel<T>(this VeloSequence<T, ListSource<T>, ListEnumerator<T>> source)
        => new(new ParallelListSource<T>(source.Source.Items), ParallelQueryOptions.Default);

    public static VeloParallelSequence<int, ParallelRangeSource, ParallelRangeEnumerator>
        AsParallel(this VeloSequence<int, RangeSource, RangeEnumerator> source)
        => new(new ParallelRangeSource(source.Source.Start, source.Source.ItemCount), ParallelQueryOptions.Default);

    public static VeloParallelSequence<T, ParallelRepeatSource<T>, ParallelRepeatEnumerator<T>>
        AsParallel<T>(this VeloSequence<T, RepeatSource<T>, RepeatEnumerator<T>> source)
        => new(new ParallelRepeatSource<T>(source.Source.Element, source.Source.ItemCount), ParallelQueryOptions.Default);

    public static VeloParallelSequence<T, ParallelSequenceAdapterSource<T, TSource, TEnumerator>,
        ParallelSequenceAdapterEnumerator<T, TSource, TEnumerator>>
        AsParallel<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => new(new ParallelSequenceAdapterSource<T, TSource, TEnumerator>(source.Source), ParallelQueryOptions.Default);

    public static VeloParallelSequence<T, ParallelSequenceAdapterSource<T, TSource, TEnumerator>,
        ParallelSequenceAdapterEnumerator<T, TSource, TEnumerator>>
        AsVeloParallel<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.AsParallel();

    public static VeloParallelSequence<T, TSource, TEnumerator> AsOrdered<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => new(source.Source, source.Options.WithOrdered(true));

    public static VeloParallelSequence<T, TSource, TEnumerator> AsUnordered<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => new(source.Source, source.Options.WithOrdered(false));

    public static VeloParallelSequence<T, TSource, TEnumerator> WithCancellation<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        CancellationToken cancellationToken)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => new(source.Source, source.Options.WithCancellation(cancellationToken));

    public static VeloParallelSequence<T, TSource, TEnumerator> WithDegreeOfParallelism<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        int degreeOfParallelism)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => new(source.Source, source.Options.WithDegreeOfParallelism(degreeOfParallelism));

    public static VeloParallelSequence<T, TSource, TEnumerator> WithExecutionMode<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        ParallelExecutionMode executionMode)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => new(source.Source, source.Options.WithExecutionMode(executionMode));

    public static VeloParallelSequence<T, TSource, TEnumerator> WithMergeOptions<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        ParallelMergeOptions mergeOptions)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => new(source.Source, source.Options.WithMergeOptions(mergeOptions));

    public static IEnumerable<T> AsSequential<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => VeloParallelTerminals.AsSequential<T, TSource, TEnumerator>(source.Source, source.Options);

    public static IEnumerable<T> AsEnumerable<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => VeloParallelTerminals.AsEnumerable<T, TSource, TEnumerator>(source.Source, source.Options);

    public static VeloParallelSequence<T, ParallelWhereSource<T, TSource, TEnumerator, TPredicate>,
        ParallelWhereEnumerator<T, TEnumerator, TPredicate>>
        Where<T, TSource, TEnumerator, TPredicate>(
            this VeloParallelSequence<T, TSource, TEnumerator> source,
            TPredicate predicate)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
            where TPredicate : struct, IPredicate<T>
        => new(new ParallelWhereSource<T, TSource, TEnumerator, TPredicate>(source.Source, predicate), source.Options);

    public static VeloParallelSequence<T, ParallelWhereSource<T, TSource, TEnumerator, DelegatePredicate<T>>,
        ParallelWhereEnumerator<T, TEnumerator, DelegatePredicate<T>>>
        Where<T, TSource, TEnumerator>(
            this VeloParallelSequence<T, TSource, TEnumerator> source,
            Func<T, bool> predicate)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.Where(new DelegatePredicate<T>(predicate));

    public static VeloParallelSequence<T, ParallelIndexedWhereSource<T, TSource, TEnumerator>,
        ParallelIndexedWhereEnumerator<T, TEnumerator>>
        Where<T, TSource, TEnumerator>(
            this VeloParallelSequence<T, TSource, TEnumerator> source,
            Func<T, int, bool> predicate)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new ParallelIndexedWhereSource<T, TSource, TEnumerator>(source.Source, predicate, source.Options), source.Options);

    public static VeloParallelSequence<TResult,
        ParallelSelectSource<T, TResult, TSource, TEnumerator, VeloSelector<T, TResult, TSelector>>,
        ParallelSelectEnumerator<T, TResult, TEnumerator, VeloSelector<T, TResult, TSelector>>>
        Select<T, TResult, TSource, TEnumerator, TSelector>(
            this VeloParallelSequence<T, TSource, TEnumerator> source,
            VeloSelector<T, TResult, TSelector> selector)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
            where TSelector : struct, ISelector<T, TResult>
        => new(new ParallelSelectSource<T, TResult, TSource, TEnumerator, VeloSelector<T, TResult, TSelector>>(
            source.Source, selector), source.Options);

    public static VeloParallelSequence<TResult,
        ParallelSelectSource<T, TResult, TSource, TEnumerator, ISelector<T, TResult>>,
        ParallelSelectEnumerator<T, TResult, TEnumerator, ISelector<T, TResult>>>
        Select<T, TResult, TSource, TEnumerator>(
            this VeloParallelSequence<T, TSource, TEnumerator> source,
            ISelector<T, TResult> selector)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
    {
        ArgumentNullException.ThrowIfNull(selector);
        return new(new ParallelSelectSource<T, TResult, TSource, TEnumerator, ISelector<T, TResult>>(
            source.Source, selector), source.Options);
    }

    public static VeloParallelSequence<TResult,
        ParallelSelectSource<T, TResult, TSource, TEnumerator, VeloSelector<T, TResult, DelegateSelector<T, TResult>>>,
        ParallelSelectEnumerator<T, TResult, TEnumerator, VeloSelector<T, TResult, DelegateSelector<T, TResult>>>>
        Select<T, TResult, TSource, TEnumerator>(
            this VeloParallelSequence<T, TSource, TEnumerator> source,
            Func<T, TResult> selector)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(VeloSelector.Create<T, TResult, DelegateSelector<T, TResult>>(new DelegateSelector<T, TResult>(selector)));

    public static VeloParallelSequence<TResult,
        ParallelIndexedSelectSource<T, TResult, TSource, TEnumerator>,
        ParallelIndexedSelectEnumerator<T, TResult, TEnumerator>>
        Select<T, TResult, TSource, TEnumerator>(
            this VeloParallelSequence<T, TSource, TEnumerator> source,
            Func<T, int, TResult> selector)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new ParallelIndexedSelectSource<T, TResult, TSource, TEnumerator>(
            source.Source, selector, source.Options), source.Options);
}
