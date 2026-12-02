using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Operators;

namespace VeloLinq.Extensions;

public static partial class VeloExtensions
{
    /// <summary>
    /// Filters a sequence of values based on a predicate that incorporates each element's index.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence to filter.</param>
    /// <param name="predicate">A function to test each source element for a condition; the second parameter represents the index of the source element.</param>
    /// <returns>A <see cref="VeloSequence{T, TSource, TEnumerator}"/> that contains elements from the input sequence that satisfy the condition.</returns>
    public static VeloSequence<T, WhereSource<T, TSource, TEnumerator, IndexedDelegatePredicate<T>>, WhereEnumerator<T, TEnumerator, IndexedDelegatePredicate<T>>>
        Where<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, Func<T, int, bool> predicate)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.Where(new IndexedDelegatePredicate<T>(predicate));

    /// <summary>
    /// Projects each element of a sequence into a new form by incorporating the element's index.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TResult">The type of the value returned by <paramref name="selector"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence of values to invoke a transform function on.</param>
    /// <param name="selector">A transform function to apply to each source element; the second parameter represents the index of the source element.</param>
    /// <returns>A <see cref="VeloSequence{T, TSource, TEnumerator}"/> whose elements are the result of invoking the transform function on each element of <paramref name="source"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="selector"/> is <see langword="null"/>.</exception>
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

    /// <summary>
    /// Bypasses elements in a sequence as long as a value-type predicate is satisfied and then returns the remaining elements.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <typeparam name="TPredicate">The value-type predicate implementing <see cref="IPredicate{T}"/>.</typeparam>
    /// <param name="source">A sequence to return elements from.</param>
    /// <param name="predicate">A value-type predicate to test each element for a condition.</param>
    /// <returns>A sequence that contains the elements from the input sequence starting at the first element that does not pass the test.</returns>
    public static VeloSequence<T, SkipWhileSource<T, TSource, TEnumerator, TPredicate>, SkipWhileEnumerator<T, TEnumerator, TPredicate>>
        SkipWhile<T, TSource, TEnumerator, TPredicate>(this VeloSequence<T, TSource, TEnumerator> source, TPredicate predicate)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
            where TPredicate : struct, IPredicate<T>
        => new(new SkipWhileSource<T, TSource, TEnumerator, TPredicate>(source.Source, predicate));

    /// <summary>
    /// Bypasses elements in a sequence as long as a specified condition is true and then returns the remaining elements.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence to return elements from.</param>
    /// <param name="predicate">A function to test each element for a condition.</param>
    /// <returns>A sequence that contains the elements from the input sequence starting at the first element that does not pass the test.</returns>
    public static VeloSequence<T, SkipWhileSource<T, TSource, TEnumerator, DelegatePredicate<T>>, SkipWhileEnumerator<T, TEnumerator, DelegatePredicate<T>>>
        SkipWhile<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, Func<T, bool> predicate)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.SkipWhile(new DelegatePredicate<T>(predicate));

    /// <summary>
    /// Bypasses elements in a sequence as long as a specified condition is true and then returns the remaining elements, incorporating each element's index.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence to return elements from.</param>
    /// <param name="predicate">A function to test each source element for a condition; the second parameter represents the index of the source element.</param>
    /// <returns>A sequence that contains the elements from the input sequence starting at the first element that does not pass the test.</returns>
    public static VeloSequence<T, SkipWhileSource<T, TSource, TEnumerator, IndexedDelegatePredicate<T>>, SkipWhileEnumerator<T, TEnumerator, IndexedDelegatePredicate<T>>>
        SkipWhile<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, Func<T, int, bool> predicate)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.SkipWhile(new IndexedDelegatePredicate<T>(predicate));

    /// <summary>
    /// Returns elements from a sequence as long as a value-type predicate is satisfied.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <typeparam name="TPredicate">The value-type predicate implementing <see cref="IPredicate{T}"/>.</typeparam>
    /// <param name="source">A sequence to return elements from.</param>
    /// <param name="predicate">A value-type predicate to test each element for a condition.</param>
    /// <returns>A sequence that contains the elements from the input sequence that occur before the element at which the test no longer passes.</returns>
    public static VeloSequence<T, TakeWhileSource<T, TSource, TEnumerator, TPredicate>, TakeWhileEnumerator<T, TEnumerator, TPredicate>>
        TakeWhile<T, TSource, TEnumerator, TPredicate>(this VeloSequence<T, TSource, TEnumerator> source, TPredicate predicate)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
            where TPredicate : struct, IPredicate<T>
        => new(new TakeWhileSource<T, TSource, TEnumerator, TPredicate>(source.Source, predicate));

    /// <summary>
    /// Returns elements from a sequence as long as a specified condition is true.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence to return elements from.</param>
    /// <param name="predicate">A function to test each element for a condition.</param>
    /// <returns>A sequence that contains the elements from the input sequence that occur before the element at which the test no longer passes.</returns>
    public static VeloSequence<T, TakeWhileSource<T, TSource, TEnumerator, DelegatePredicate<T>>, TakeWhileEnumerator<T, TEnumerator, DelegatePredicate<T>>>
        TakeWhile<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, Func<T, bool> predicate)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.TakeWhile(new DelegatePredicate<T>(predicate));

    /// <summary>
    /// Returns elements from a sequence as long as a specified condition is true, incorporating each element's index.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence to return elements from.</param>
    /// <param name="predicate">A function to test each source element for a condition; the second parameter represents the index of the source element.</param>
    /// <returns>A sequence that contains the elements from the input sequence that occur before the element at which the test no longer passes.</returns>
    public static VeloSequence<T, TakeWhileSource<T, TSource, TEnumerator, IndexedDelegatePredicate<T>>, TakeWhileEnumerator<T, TEnumerator, IndexedDelegatePredicate<T>>>
        TakeWhile<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, Func<T, int, bool> predicate)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.TakeWhile(new IndexedDelegatePredicate<T>(predicate));

    /// <summary>
    /// Appends a value to the end of the sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence of values.</param>
    /// <param name="element">The value to append to <paramref name="source"/>.</param>
    /// <returns>A new sequence that ends with <paramref name="element"/>.</returns>
    public static VeloSequence<T, AppendSource<T, TSource, TEnumerator>, AppendEnumerator<T, TEnumerator>>
        Append<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, T element)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new AppendSource<T, TSource, TEnumerator>(source.Source, element));

    /// <summary>
    /// Adds a value to the beginning of the sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence of values.</param>
    /// <param name="element">The value to prepend to <paramref name="source"/>.</param>
    /// <returns>A new sequence that begins with <paramref name="element"/>.</returns>
    public static VeloSequence<T, PrependSource<T, TSource, TEnumerator>, PrependEnumerator<T, TEnumerator>>
        Prepend<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, T element)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new PrependSource<T, TSource, TEnumerator>(source.Source, element));

    /// <summary>
    /// Concatenates two sequences.
    /// </summary>
    /// <typeparam name="T">The type of the elements of the input sequences.</typeparam>
    /// <typeparam name="TFirstSource">The value-type source of the first sequence.</typeparam>
    /// <typeparam name="TFirstEnumerator">The value-type enumerator of the first sequence.</typeparam>
    /// <typeparam name="TSecondSource">The value-type source of the second sequence.</typeparam>
    /// <typeparam name="TSecondEnumerator">The value-type enumerator of the second sequence.</typeparam>
    /// <param name="first">The first sequence to concatenate.</param>
    /// <param name="second">The sequence to concatenate to the first sequence.</param>
    /// <returns>A sequence that contains the concatenated elements of the two input sequences.</returns>
    public static VeloSequence<T, ConcatSource<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>, ConcatEnumerator<T, TFirstEnumerator, TSecondSource, TSecondEnumerator>>
        Concat<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>(
            this VeloSequence<T, TFirstSource, TFirstEnumerator> first,
            VeloSequence<T, TSecondSource, TSecondEnumerator> second)
            where TFirstSource : struct, IVeloSource<T, TFirstEnumerator>
            where TFirstEnumerator : struct, IVeloEnumerator<T>
            where TSecondSource : struct, IVeloSource<T, TSecondEnumerator>
            where TSecondEnumerator : struct, IVeloEnumerator<T>
        => new(new ConcatSource<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>(first.Source, second.Source));

    /// <summary>
    /// Returns the elements of the specified sequence or the specified value in a singleton collection if the sequence is empty.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">The sequence to return a default value for if it is empty.</param>
    /// <param name="defaultValue">The value to return if the sequence is empty.</param>
    /// <returns>A sequence that contains <paramref name="defaultValue"/> if <paramref name="source"/> is empty; otherwise, <paramref name="source"/>.</returns>
    public static VeloSequence<T, DefaultIfEmptySource<T, TSource, TEnumerator>, DefaultIfEmptyEnumerator<T, TEnumerator>>
        DefaultIfEmpty<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, T defaultValue = default!)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new DefaultIfEmptySource<T, TSource, TEnumerator>(source.Source, defaultValue));

    /// <summary>
    /// Returns distinct elements from a sequence by using a specified or default equality comparer.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">The sequence to remove duplicate elements from.</param>
    /// <param name="comparer">An <see cref="IEqualityComparer{T}"/> to compare values, or <see langword="null"/> to use the default equality comparer.</param>
    /// <returns>A sequence that contains distinct elements from the source sequence.</returns>
    public static VeloSequence<T, DistinctSource<T, TSource, TEnumerator>, DistinctEnumerator<T, TEnumerator>>
        Distinct<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, IEqualityComparer<T>? comparer = null)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new DistinctSource<T, TSource, TEnumerator>(source.Source, comparer));

    /// <summary>
    /// Inverts the order of the elements in a sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence of values to reverse.</param>
    /// <returns>A sequence whose elements correspond to those of the input sequence in reverse order.</returns>
    public static VeloSequence<T, ReverseSource<T, TSource, TEnumerator>, ReverseEnumerator<T, TSource, TEnumerator>>
        Reverse<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new ReverseSource<T, TSource, TEnumerator>(source.Source));

    /// <summary>
    /// Applies a specified function to the corresponding elements of two sequences, producing a sequence of the results.
    /// </summary>
    /// <typeparam name="TFirst">The type of the elements of the first input sequence.</typeparam>
    /// <typeparam name="TSecond">The type of the elements of the second input sequence.</typeparam>
    /// <typeparam name="TResult">The type of the elements of the result sequence.</typeparam>
    /// <typeparam name="TFirstSource">The value-type source of the first sequence.</typeparam>
    /// <typeparam name="TFirstEnumerator">The value-type enumerator of the first sequence.</typeparam>
    /// <typeparam name="TSecondSource">The value-type source of the second sequence.</typeparam>
    /// <typeparam name="TSecondEnumerator">The value-type enumerator of the second sequence.</typeparam>
    /// <param name="first">The first sequence to merge.</param>
    /// <param name="second">The second sequence to merge.</param>
    /// <param name="resultSelector">A function that specifies how to merge the elements from the two sequences.</param>
    /// <returns>A sequence that contains merged elements of the two input sequences.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="resultSelector"/> is <see langword="null"/>.</exception>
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

    /// <summary>
    /// Splits the elements of a sequence into chunks of size at most <paramref name="size"/>.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">The sequence to split into chunks.</param>
    /// <param name="size">The maximum size of each chunk.</param>
    /// <returns>A sequence that contains the elements of the input sequence split into chunks of size <paramref name="size"/>.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="size"/> is less than 1.</exception>
    public static VeloSequence<T[], ChunkSource<T, TSource, TEnumerator>, ChunkEnumerator<T, TEnumerator>>
        Chunk<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, int size)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new ChunkSource<T, TSource, TEnumerator>(source.Source, size));
}
