using System.Collections;
using System.Collections.Concurrent;
using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Parallel.Abstractions;
using VeloLinq.Structures.Parallel.Operators;
using VeloLinq.Structures.Parallel.Sources;
using VeloLinq.Structures.Sources;

namespace VeloLinq.Extensions;

/// <summary>
/// Provides parallel LINQ-style extension methods for <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/>
/// and entry-point conversions from standard collections and <see cref="VeloSequence{T, TSource, TEnumerator}"/>.
/// </summary>
public static partial class VeloParallelExtensions
{
    /// <summary>
    /// Enables parallelization of a query over an array.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <param name="source">The array to wrap as a parallel sequence.</param>
    /// <returns>A <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> over <paramref name="source"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="source"/> is <see langword="null"/>.</exception>
    /// <example>
    /// <code>
    /// int[] numbers = { 1, 2, 3, 4, 5 };
    /// int[] evens = numbers.AsVeloParallel().Where(x =&gt; x % 2 == 0).ToArray();
    /// </code>
    /// </example>
    public static VeloParallelSequence<T, ParallelArraySource<T>, ParallelArrayEnumerator<T>> AsVeloParallel<T>(this T[] source)
    {
        ArgumentNullException.ThrowIfNull(source);
        return new(new ParallelArraySource<T>(source), ParallelQueryOptions.Default);
    }

    /// <summary>
    /// Enables parallelization of a query over a <see cref="List{T}"/>.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <param name="source">The list to wrap as a parallel sequence.</param>
    /// <returns>A <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> over <paramref name="source"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="source"/> is <see langword="null"/>.</exception>
    public static VeloParallelSequence<T, ParallelListSource<T>, ParallelListEnumerator<T>> AsVeloParallel<T>(this List<T> source)
    {
        ArgumentNullException.ThrowIfNull(source);
        return new(new ParallelListSource<T>(source), ParallelQueryOptions.Default);
    }

    /// <summary>
    /// Enables parallelization of a query over an <see cref="IEnumerable{T}"/>.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <param name="source">The sequence to wrap as a parallel sequence.</param>
    /// <returns>A <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> over <paramref name="source"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="source"/> is <see langword="null"/>.</exception>
    /// <example>
    /// <code>
    /// IEnumerable&lt;int&gt; items = Enumerable.Range(0, 100);
    /// int sum = items.AsVeloParallel().Where(x =&gt; x &gt; 10).Sum();
    /// </code>
    /// </example>
    public static VeloParallelSequence<T, ParallelEnumerableSource<T>, ParallelEnumerableEnumerator<T>> AsVeloParallel<T>(
        this IEnumerable<T> source)
    {
        ArgumentNullException.ThrowIfNull(source);
        return new(new ParallelEnumerableSource<T>(source), ParallelQueryOptions.Default);
    }

    /// <summary>
    /// Enables parallelization of a query over a non-generic <see cref="IEnumerable"/>.
    /// </summary>
    /// <param name="source">The non-generic sequence to wrap as a parallel sequence.</param>
    /// <returns>A <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> of boxed elements from <paramref name="source"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="source"/> is <see langword="null"/>.</exception>
    public static VeloParallelSequence<object?, ParallelNonGenericEnumerableSource, ParallelNonGenericEnumerableEnumerator>
        AsVeloParallel(this IEnumerable source)
    {
        ArgumentNullException.ThrowIfNull(source);
        return new(new ParallelNonGenericEnumerableSource(source), ParallelQueryOptions.Default);
    }

    /// <summary>
    /// Enables parallelization of a query over a <see cref="Partitioner{T}"/>.
    /// </summary>
    /// <typeparam name="T">The type of the elements produced by <paramref name="source"/>.</typeparam>
    /// <param name="source">The partitioner to wrap as a parallel sequence.</param>
    /// <returns>A <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> backed by <paramref name="source"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="source"/> is <see langword="null"/>.</exception>
    public static VeloParallelSequence<T, ParallelPartitionerSource<T>, ParallelPartitionerEnumerator<T>>
        AsVeloParallel<T>(this Partitioner<T> source)
    {
        ArgumentNullException.ThrowIfNull(source);
        return new(new ParallelPartitionerSource<T>(source), ParallelQueryOptions.Default);
    }

    /// <summary>
    /// Converts a sequential array-backed <see cref="VeloSequence{T, TSource, TEnumerator}"/> to a parallel sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements in the sequence.</typeparam>
    /// <param name="source">The sequential array-backed sequence to parallelize.</param>
    /// <returns>A <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> over the underlying array.</returns>
    public static VeloParallelSequence<T, ParallelArraySource<T>, ParallelArrayEnumerator<T>>
        AsParallel<T>(this VeloSequence<T, ArraySource<T>, ArrayEnumerator<T>> source)
        => new(new ParallelArraySource<T>(source.Source.Items), ParallelQueryOptions.Default);

    /// <summary>
    /// Converts a sequential list-backed <see cref="VeloSequence{T, TSource, TEnumerator}"/> to a parallel sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements in the sequence.</typeparam>
    /// <param name="source">The sequential list-backed sequence to parallelize.</param>
    /// <returns>A <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> over the underlying list.</returns>
    public static VeloParallelSequence<T, ParallelListSource<T>, ParallelListEnumerator<T>>
        AsParallel<T>(this VeloSequence<T, ListSource<T>, ListEnumerator<T>> source)
        => new(new ParallelListSource<T>(source.Source.Items), ParallelQueryOptions.Default);

    /// <summary>
    /// Converts a sequential range <see cref="VeloSequence{T, TSource, TEnumerator}"/> to a parallel sequence.
    /// </summary>
    /// <param name="source">The sequential range sequence to parallelize.</param>
    /// <returns>A <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> over the integer range.</returns>
    public static VeloParallelSequence<int, ParallelRangeSource, ParallelRangeEnumerator>
        AsParallel(this VeloSequence<int, RangeSource, RangeEnumerator> source)
        => new(new ParallelRangeSource(source.Source.Start, source.Source.ItemCount), ParallelQueryOptions.Default);

    /// <summary>
    /// Converts a sequential repeat <see cref="VeloSequence{T, TSource, TEnumerator}"/> to a parallel sequence.
    /// </summary>
    /// <typeparam name="T">The type of the repeated element.</typeparam>
    /// <param name="source">The sequential repeat sequence to parallelize.</param>
    /// <returns>A <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> over the repeated element.</returns>
    public static VeloParallelSequence<T, ParallelRepeatSource<T>, ParallelRepeatEnumerator<T>>
        AsParallel<T>(this VeloSequence<T, RepeatSource<T>, RepeatEnumerator<T>> source)
        => new(new ParallelRepeatSource<T>(source.Source.Element, source.Source.ItemCount), ParallelQueryOptions.Default);

    /// <summary>
    /// Converts an arbitrary <see cref="VeloSequence{T, TSource, TEnumerator}"/> to a parallel sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements in the sequence.</typeparam>
    /// <typeparam name="TSource">The type of the sequential source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the sequential enumerator.</typeparam>
    /// <param name="source">The sequential sequence to parallelize.</param>
    /// <returns>A <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> adapting <paramref name="source"/>.</returns>
    public static VeloParallelSequence<T, ParallelSequenceAdapterSource<T, TSource, TEnumerator>,
        ParallelSequenceAdapterEnumerator<T, TSource, TEnumerator>>
        AsParallel<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => new(new ParallelSequenceAdapterSource<T, TSource, TEnumerator>(source.Source), ParallelQueryOptions.Default);

    /// <summary>
    /// Converts an arbitrary <see cref="VeloSequence{T, TSource, TEnumerator}"/> to a parallel sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements in the sequence.</typeparam>
    /// <typeparam name="TSource">The type of the sequential source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the sequential enumerator.</typeparam>
    /// <param name="source">The sequential sequence to parallelize.</param>
    /// <returns>A <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> adapting <paramref name="source"/>.</returns>
    public static VeloParallelSequence<T, ParallelSequenceAdapterSource<T, TSource, TEnumerator>,
        ParallelSequenceAdapterEnumerator<T, TSource, TEnumerator>>
        AsVeloParallel<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.AsParallel();

    /// <summary>
    /// Enables preservation of element order for the remainder of the parallel query.
    /// </summary>
    /// <typeparam name="T">The type of the elements in the sequence.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence to configure.</param>
    /// <returns>A <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> with order preservation enabled.</returns>
    /// <example>
    /// <code>
    /// int[] result = data.AsVeloParallel().AsOrdered().Select(x =&gt; x * 2).ToArray();
    /// </code>
    /// </example>
    public static VeloParallelSequence<T, TSource, TEnumerator> AsOrdered<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => new(source.Source, source.Options.WithOrdered(true));

    /// <summary>
    /// Disables preservation of element order for the remainder of the parallel query.
    /// </summary>
    /// <typeparam name="T">The type of the elements in the sequence.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence to configure.</param>
    /// <returns>A <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> with order preservation disabled.</returns>
    public static VeloParallelSequence<T, TSource, TEnumerator> AsUnordered<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => new(source.Source, source.Options.WithOrdered(false));

    /// <summary>
    /// Associates a <see cref="CancellationToken"/> with the parallel query.
    /// </summary>
    /// <typeparam name="T">The type of the elements in the sequence.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence to configure.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests during query execution.</param>
    /// <returns>A <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> configured with <paramref name="cancellationToken"/>.</returns>
    public static VeloParallelSequence<T, TSource, TEnumerator> WithCancellation<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        CancellationToken cancellationToken)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => new(source.Source, source.Options.WithCancellation(cancellationToken));

    /// <summary>
    /// Sets the maximum degree of parallelism for the parallel query.
    /// </summary>
    /// <typeparam name="T">The type of the elements in the sequence.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence to configure.</param>
    /// <param name="degreeOfParallelism">The maximum number of concurrently executing tasks to use.</param>
    /// <returns>A <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> configured with <paramref name="degreeOfParallelism"/>.</returns>
    public static VeloParallelSequence<T, TSource, TEnumerator> WithDegreeOfParallelism<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        int degreeOfParallelism)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => new(source.Source, source.Options.WithDegreeOfParallelism(degreeOfParallelism));

    /// <summary>
    /// Sets the execution mode for the parallel query.
    /// </summary>
    /// <typeparam name="T">The type of the elements in the sequence.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence to configure.</param>
    /// <param name="executionMode">The <see cref="ParallelExecutionMode"/> to apply when executing the query.</param>
    /// <returns>A <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> configured with <paramref name="executionMode"/>.</returns>
    public static VeloParallelSequence<T, TSource, TEnumerator> WithExecutionMode<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        ParallelExecutionMode executionMode)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => new(source.Source, source.Options.WithExecutionMode(executionMode));

    /// <summary>
    /// Sets the merge options for buffering and yielding results from the parallel query.
    /// </summary>
    /// <typeparam name="T">The type of the elements in the sequence.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence to configure.</param>
    /// <param name="mergeOptions">The <see cref="ParallelMergeOptions"/> to apply to the query output.</param>
    /// <returns>A <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> configured with <paramref name="mergeOptions"/>.</returns>
    public static VeloParallelSequence<T, TSource, TEnumerator> WithMergeOptions<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        ParallelMergeOptions mergeOptions)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => new(source.Source, source.Options.WithMergeOptions(mergeOptions));

    /// <summary>
    /// Converts a parallel sequence back into a sequential <see cref="IEnumerable{T}"/>.
    /// </summary>
    /// <typeparam name="T">The type of the elements in the sequence.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence to enumerate sequentially.</param>
    /// <returns>An <see cref="IEnumerable{T}"/> that yields the results of <paramref name="source"/>.</returns>
    public static IEnumerable<T> AsSequential<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => VeloParallelTerminals.AsSequential<T, TSource, TEnumerator>(source.Source, source.Options);

    /// <summary>
    /// Returns the input parallel sequence typed as <see cref="IEnumerable{T}"/>.
    /// </summary>
    /// <typeparam name="T">The type of the elements in the sequence.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence to expose as <see cref="IEnumerable{T}"/>.</param>
    /// <returns>An <see cref="IEnumerable{T}"/> that enumerates the results of <paramref name="source"/>.</returns>
    public static IEnumerable<T> AsEnumerable<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => VeloParallelTerminals.AsEnumerable<T, TSource, TEnumerator>(source.Source, source.Options);

    /// <summary>
    /// Filters a parallel sequence using a value-type predicate.
    /// </summary>
    /// <typeparam name="T">The type of the elements in the sequence.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <typeparam name="TPredicate">The value type implementing <see cref="IPredicate{T}"/>.</typeparam>
    /// <param name="source">The parallel sequence to filter.</param>
    /// <param name="predicate">The predicate struct to test each element.</param>
    /// <returns>A <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> containing elements that satisfy <paramref name="predicate"/>.</returns>
    public static VeloParallelSequence<T, ParallelWhereSource<T, TSource, TEnumerator, TPredicate>,
        ParallelWhereEnumerator<T, TEnumerator, TPredicate>>
        Where<T, TSource, TEnumerator, TPredicate>(
            this VeloParallelSequence<T, TSource, TEnumerator> source,
            TPredicate predicate)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
            where TPredicate : struct, IPredicate<T>
        => new(new ParallelWhereSource<T, TSource, TEnumerator, TPredicate>(source.Source, predicate), source.Options);

    /// <summary>
    /// Filters a parallel sequence of values based on a predicate.
    /// </summary>
    /// <typeparam name="T">The type of the elements in the sequence.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence to filter.</param>
    /// <param name="predicate">A function to test each element for a condition.</param>
    /// <returns>A <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> containing elements that satisfy <paramref name="predicate"/>.</returns>
    /// <example>
    /// <code>
    /// int[] positives = numbers.AsVeloParallel().Where(x =&gt; x &gt; 0).ToArray();
    /// </code>
    /// </example>
    public static VeloParallelSequence<T, ParallelWhereSource<T, TSource, TEnumerator, DelegatePredicate<T>>,
        ParallelWhereEnumerator<T, TEnumerator, DelegatePredicate<T>>>
        Where<T, TSource, TEnumerator>(
            this VeloParallelSequence<T, TSource, TEnumerator> source,
            Func<T, bool> predicate)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.Where(new DelegatePredicate<T>(predicate));

    /// <summary>
    /// Filters a parallel sequence of values based on a predicate that incorporates the element's zero-based index.
    /// </summary>
    /// <typeparam name="T">The type of the elements in the sequence.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence to filter.</param>
    /// <param name="predicate">A function to test each element and its zero-based index for a condition.</param>
    /// <returns>A <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> containing elements that satisfy <paramref name="predicate"/>.</returns>
    public static VeloParallelSequence<T, ParallelIndexedWhereSource<T, TSource, TEnumerator>,
        ParallelIndexedWhereEnumerator<T, TEnumerator>>
        Where<T, TSource, TEnumerator>(
            this VeloParallelSequence<T, TSource, TEnumerator> source,
            Func<T, int, bool> predicate)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new ParallelIndexedWhereSource<T, TSource, TEnumerator>(source.Source, predicate, source.Options), source.Options);

    /// <summary>
    /// Projects each element of a parallel sequence into a new form using a wrapped value-type selector.
    /// </summary>
    /// <typeparam name="T">The type of the elements in the source sequence.</typeparam>
    /// <typeparam name="TResult">The type of the value returned by <paramref name="selector"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <typeparam name="TSelector">The value type implementing <see cref="ISelector{T, TResult}"/>.</typeparam>
    /// <param name="source">The parallel sequence to project.</param>
    /// <param name="selector">The selector wrapper to transform each element.</param>
    /// <returns>A <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> whose elements are the result of invoking <paramref name="selector"/> on each element.</returns>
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

    /// <summary>
    /// Projects each element of a parallel sequence into a new form using an <see cref="ISelector{T, TResult}"/> instance.
    /// </summary>
    /// <typeparam name="T">The type of the elements in the source sequence.</typeparam>
    /// <typeparam name="TResult">The type of the value returned by <paramref name="selector"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence to project.</param>
    /// <param name="selector">The selector instance to transform each element.</param>
    /// <returns>A <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> whose elements are the result of invoking <paramref name="selector"/> on each element.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="selector"/> is <see langword="null"/>.</exception>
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

    /// <summary>
    /// Projects each element of a parallel sequence into a new form.
    /// </summary>
    /// <typeparam name="T">The type of the elements in the source sequence.</typeparam>
    /// <typeparam name="TResult">The type of the value returned by <paramref name="selector"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence to project.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>A <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> whose elements are the result of invoking <paramref name="selector"/> on each element.</returns>
    /// <example>
    /// <code>
    /// int[] squares = numbers.AsVeloParallel().Select(x =&gt; x * x).ToArray();
    /// </code>
    /// </example>
    public static VeloParallelSequence<TResult,
        ParallelSelectSource<T, TResult, TSource, TEnumerator, VeloSelector<T, TResult, DelegateSelector<T, TResult>>>,
        ParallelSelectEnumerator<T, TResult, TEnumerator, VeloSelector<T, TResult, DelegateSelector<T, TResult>>>>
        Select<T, TResult, TSource, TEnumerator>(
            this VeloParallelSequence<T, TSource, TEnumerator> source,
            Func<T, TResult> selector)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.Select(VeloSelector.Create<T, TResult, DelegateSelector<T, TResult>>(new DelegateSelector<T, TResult>(selector)));

    /// <summary>
    /// Projects each element of a parallel sequence into a new form by incorporating the element's zero-based index.
    /// </summary>
    /// <typeparam name="T">The type of the elements in the source sequence.</typeparam>
    /// <typeparam name="TResult">The type of the value returned by <paramref name="selector"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence to project.</param>
    /// <param name="selector">A transform function to apply to each source element and its zero-based index.</param>
    /// <returns>A <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> whose elements are the result of invoking <paramref name="selector"/> on each element and its index.</returns>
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
