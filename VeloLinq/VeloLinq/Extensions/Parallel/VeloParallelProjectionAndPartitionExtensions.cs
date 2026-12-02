using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Parallel.Abstractions;
using VeloLinq.Structures.Parallel.Operators;
using VeloLinq.Structures.Parallel.Sources;

namespace VeloLinq.Extensions;

public static partial class VeloParallelExtensions
{
    /// <summary>
    /// Projects each element of a parallel sequence to an <see cref="IEnumerable{T}"/> and flattens the resulting sequences into one parallel sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TResult">The type of the elements of the sequence returned by <paramref name="selector"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence of values to project.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>A <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> whose elements are the result of invoking the one-to-many transform function on each element of <paramref name="source"/>.</returns>
    /// <example>
    /// <code>
    /// int[] flattened = lists.AsVeloParallel().SelectMany(x =&gt; x).ToArray();
    /// </code>
    /// </example>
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

    /// <summary>
    /// Projects each element of a parallel sequence to an <see cref="IEnumerable{T}"/>, flattens the resulting sequences, and invokes a result selector function on each element therein.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TCollection">The type of the intermediate elements collected by <paramref name="collectionSelector"/>.</typeparam>
    /// <typeparam name="TResult">The type of the elements of the resulting sequence.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence of values to project.</param>
    /// <param name="collectionSelector">A transform function to apply to each element of the input sequence.</param>
    /// <param name="resultSelector">A transform function to apply to each element of the intermediate sequence.</param>
    /// <returns>A <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> whose elements are the result of invoking <paramref name="collectionSelector"/> and <paramref name="resultSelector"/>.</returns>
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

    /// <summary>
    /// Projects each element of a parallel sequence to an <see cref="IEnumerable{T}"/> by incorporating the element's zero-based index and flattens the resulting sequences.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TResult">The type of the elements of the sequence returned by <paramref name="selector"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence of values to project.</param>
    /// <param name="selector">A transform function to apply to each source element and its zero-based index.</param>
    /// <returns>A <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> whose elements are the result of invoking the one-to-many transform function on each element and its index.</returns>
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

    /// <summary>
    /// Projects each element of a parallel sequence to an <see cref="IEnumerable{T}"/> by incorporating its zero-based index, flattens the resulting sequences, and invokes a result selector function on each element.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TCollection">The type of the intermediate elements collected by <paramref name="collectionSelector"/>.</typeparam>
    /// <typeparam name="TResult">The type of the elements of the resulting sequence.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence of values to project.</param>
    /// <param name="collectionSelector">A transform function to apply to each element and its zero-based index.</param>
    /// <param name="resultSelector">A transform function to apply to each element of the intermediate sequence.</param>
    /// <returns>A <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> whose elements are the result of invoking <paramref name="collectionSelector"/> and <paramref name="resultSelector"/>.</returns>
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

    /// <summary>
    /// Bypasses a specified number of elements in a parallel sequence and then returns the remaining elements.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence to return elements from.</param>
    /// <param name="count">The number of elements to skip before returning the remaining elements.</param>
    /// <returns>A <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> containing the elements that occur after the specified index in <paramref name="source"/>.</returns>
    public static VeloParallelSequence<T, ParallelSkipSource<T, TSource, TEnumerator>,
        ParallelSkipEnumerator<T, TEnumerator>>
        Skip<T, TSource, TEnumerator>(
            this VeloParallelSequence<T, TSource, TEnumerator> source,
            int count)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new ParallelSkipSource<T, TSource, TEnumerator>(source.Source, count, source.Options), source.Options);

    /// <summary>
    /// Returns a specified number of contiguous elements from the start of a parallel sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence to return elements from.</param>
    /// <param name="count">The number of elements to return.</param>
    /// <returns>A <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> containing the specified number of elements from the start of <paramref name="source"/>.</returns>
    public static VeloParallelSequence<T, ParallelTakeSource<T, TSource, TEnumerator>,
        ParallelTakeEnumerator<T, TEnumerator>>
        Take<T, TSource, TEnumerator>(
            this VeloParallelSequence<T, TSource, TEnumerator> source,
            int count)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new ParallelTakeSource<T, TSource, TEnumerator>(source.Source, count, source.Options), source.Options);

    /// <summary>
    /// Bypasses elements in a parallel sequence as long as a value-type predicate is true and then returns the remaining elements.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <typeparam name="TPredicate">The value type implementing <see cref="IPredicate{T}"/>.</typeparam>
    /// <param name="source">The parallel sequence to return elements from.</param>
    /// <param name="predicate">The predicate struct to test each element for a condition.</param>
    /// <returns>A <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> starting at the first element that does not pass <paramref name="predicate"/>.</returns>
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

    /// <summary>
    /// Bypasses elements in a parallel sequence as long as a specified condition is true and then returns the remaining elements.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence to return elements from.</param>
    /// <param name="predicate">A function to test each element for a condition.</param>
    /// <returns>A <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> starting at the first element that does not pass <paramref name="predicate"/>.</returns>
    public static VeloParallelSequence<T, ParallelSkipWhileSource<T, TSource, TEnumerator, DelegatePredicate<T>>,
        ParallelSkipWhileEnumerator<T, TEnumerator, DelegatePredicate<T>>>
        SkipWhile<T, TSource, TEnumerator>(
            this VeloParallelSequence<T, TSource, TEnumerator> source,
            Func<T, bool> predicate)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.SkipWhile(new DelegatePredicate<T>(predicate));

    /// <summary>
    /// Bypasses elements in a parallel sequence as long as a specified condition is true, incorporating each element's index, and then returns the remaining elements.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence to return elements from.</param>
    /// <param name="predicate">A function to test each element and its zero-based index for a condition.</param>
    /// <returns>A <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> starting at the first element that does not pass <paramref name="predicate"/>.</returns>
    public static VeloParallelSequence<T, ParallelSkipWhileSource<T, TSource, TEnumerator, IndexedDelegatePredicate<T>>,
        ParallelSkipWhileEnumerator<T, TEnumerator, IndexedDelegatePredicate<T>>>
        SkipWhile<T, TSource, TEnumerator>(
            this VeloParallelSequence<T, TSource, TEnumerator> source,
            Func<T, int, bool> predicate)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.SkipWhile(new IndexedDelegatePredicate<T>(predicate));

    /// <summary>
    /// Returns elements from a parallel sequence as long as a value-type predicate is true.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <typeparam name="TPredicate">The value type implementing <see cref="IPredicate{T}"/>.</typeparam>
    /// <param name="source">The parallel sequence to return elements from.</param>
    /// <param name="predicate">The predicate struct to test each element for a condition.</param>
    /// <returns>A <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> containing elements from <paramref name="source"/> that occur before the element at which the test no longer passes.</returns>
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

    /// <summary>
    /// Returns elements from a parallel sequence as long as a specified condition is true.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence to return elements from.</param>
    /// <param name="predicate">A function to test each element for a condition.</param>
    /// <returns>A <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> containing elements from <paramref name="source"/> that occur before the element at which the test no longer passes.</returns>
    public static VeloParallelSequence<T, ParallelTakeWhileSource<T, TSource, TEnumerator, DelegatePredicate<T>>,
        ParallelTakeWhileEnumerator<T, TEnumerator, DelegatePredicate<T>>>
        TakeWhile<T, TSource, TEnumerator>(
            this VeloParallelSequence<T, TSource, TEnumerator> source,
            Func<T, bool> predicate)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.TakeWhile(new DelegatePredicate<T>(predicate));

    /// <summary>
    /// Returns elements from a parallel sequence as long as a specified condition is true, incorporating each element's index.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence to return elements from.</param>
    /// <param name="predicate">A function to test each element and its zero-based index for a condition.</param>
    /// <returns>A <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> containing elements from <paramref name="source"/> that occur before the element at which the test no longer passes.</returns>
    public static VeloParallelSequence<T, ParallelTakeWhileSource<T, TSource, TEnumerator, IndexedDelegatePredicate<T>>,
        ParallelTakeWhileEnumerator<T, TEnumerator, IndexedDelegatePredicate<T>>>
        TakeWhile<T, TSource, TEnumerator>(
            this VeloParallelSequence<T, TSource, TEnumerator> source,
            Func<T, int, bool> predicate)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.TakeWhile(new IndexedDelegatePredicate<T>(predicate));

    /// <summary>
    /// Concatenates two parallel sequences.
    /// </summary>
    /// <typeparam name="T">The type of the elements in the sequences.</typeparam>
    /// <typeparam name="TFirstSource">The type of the first parallel source.</typeparam>
    /// <typeparam name="TFirstEnumerator">The type of the first source enumerator.</typeparam>
    /// <typeparam name="TSecondSource">The type of the second parallel source.</typeparam>
    /// <typeparam name="TSecondEnumerator">The type of the second source enumerator.</typeparam>
    /// <param name="first">The first parallel sequence to concatenate.</param>
    /// <param name="second">The parallel sequence to concatenate to the first sequence.</param>
    /// <returns>A <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> containing the concatenated elements of the two input sequences.</returns>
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

    /// <summary>
    /// Concatenates an <see cref="IEnumerable{T}"/> to a parallel sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements in the sequences.</typeparam>
    /// <typeparam name="TFirstSource">The type of the first parallel source.</typeparam>
    /// <typeparam name="TFirstEnumerator">The type of the first source enumerator.</typeparam>
    /// <param name="first">The first parallel sequence to concatenate.</param>
    /// <param name="second">The sequence to concatenate to the first sequence.</param>
    /// <returns>A <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> containing the concatenated elements of the two input sequences.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="second"/> is <see langword="null"/>.</exception>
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

    /// <summary>
    /// Returns the elements of a parallel sequence or the type parameter's default value in a singleton collection if the sequence is empty.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence to return a default value for if it is empty.</param>
    /// <returns>A <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> containing <paramref name="source"/>, or a single default value if <paramref name="source"/> is empty.</returns>
    public static VeloParallelSequence<T, ParallelDefaultIfEmptySource<T, TSource, TEnumerator>,
        ParallelDefaultIfEmptyEnumerator<T, TEnumerator>>
        DefaultIfEmpty<T, TSource, TEnumerator>(
            this VeloParallelSequence<T, TSource, TEnumerator> source)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new ParallelDefaultIfEmptySource<T, TSource, TEnumerator>(source.Source, default!, source.Options), source.Options);

    /// <summary>
    /// Returns the elements of a parallel sequence or the specified value in a singleton collection if the sequence is empty.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence to return a default value for if it is empty.</param>
    /// <param name="defaultValue">The value to return if <paramref name="source"/> is empty.</param>
    /// <returns>A <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> containing <paramref name="source"/>, or a single <paramref name="defaultValue"/> if <paramref name="source"/> is empty.</returns>
    public static VeloParallelSequence<T, ParallelDefaultIfEmptySource<T, TSource, TEnumerator>,
        ParallelDefaultIfEmptyEnumerator<T, TEnumerator>>
        DefaultIfEmpty<T, TSource, TEnumerator>(
            this VeloParallelSequence<T, TSource, TEnumerator> source,
            T defaultValue)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new ParallelDefaultIfEmptySource<T, TSource, TEnumerator>(source.Source, defaultValue, source.Options), source.Options);

    /// <summary>
    /// Inverts the order of the elements in a parallel sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence to reverse.</param>
    /// <returns>A <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> whose elements correspond to those of <paramref name="source"/> in reverse order.</returns>
    public static VeloParallelSequence<T, ParallelReverseSource<T, TSource, TEnumerator>,
        ParallelReverseEnumerator<T, TEnumerator>>
        Reverse<T, TSource, TEnumerator>(
            this VeloParallelSequence<T, TSource, TEnumerator> source)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new ParallelReverseSource<T, TSource, TEnumerator>(source.Source, source.Options), source.Options);

    /// <summary>
    /// Applies a specified function to the corresponding elements of two parallel sequences, producing a sequence of the results.
    /// </summary>
    /// <typeparam name="TFirst">The type of the elements of the first parallel sequence.</typeparam>
    /// <typeparam name="TSecond">The type of the elements of the second parallel sequence.</typeparam>
    /// <typeparam name="TResult">The type of the elements of the result sequence.</typeparam>
    /// <typeparam name="TFirstSource">The type of the first parallel source.</typeparam>
    /// <typeparam name="TFirstEnumerator">The type of the first source enumerator.</typeparam>
    /// <typeparam name="TSecondSource">The type of the second parallel source.</typeparam>
    /// <typeparam name="TSecondEnumerator">The type of the second source enumerator.</typeparam>
    /// <param name="first">The first parallel sequence to merge.</param>
    /// <param name="second">The second parallel sequence to merge.</param>
    /// <param name="resultSelector">A function that specifies how to merge the elements from the two sequences.</param>
    /// <returns>A <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> containing merged elements of the two input sequences.</returns>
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

    /// <summary>
    /// Applies a specified function to the corresponding elements of a parallel sequence and an <see cref="IEnumerable{T}"/>, producing a sequence of the results.
    /// </summary>
    /// <typeparam name="TFirst">The type of the elements of the first parallel sequence.</typeparam>
    /// <typeparam name="TSecond">The type of the elements of the second sequence.</typeparam>
    /// <typeparam name="TResult">The type of the elements of the result sequence.</typeparam>
    /// <typeparam name="TFirstSource">The type of the first parallel source.</typeparam>
    /// <typeparam name="TFirstEnumerator">The type of the first source enumerator.</typeparam>
    /// <param name="first">The first parallel sequence to merge.</param>
    /// <param name="second">The second sequence to merge.</param>
    /// <param name="resultSelector">A function that specifies how to merge the elements from the two sequences.</param>
    /// <returns>A <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> containing merged elements of the two input sequences.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="second"/> is <see langword="null"/>.</exception>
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
