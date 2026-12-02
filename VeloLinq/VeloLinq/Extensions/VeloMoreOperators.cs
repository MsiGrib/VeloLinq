using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Operators;
using VeloLinq.Structures.Sources;

namespace VeloLinq.Extensions;

public static partial class VeloExtensions
{
    /// <summary>
    /// Generates a sequence of integral numbers within a specified range.
    /// </summary>
    /// <param name="start">The value of the first integer in the sequence.</param>
    /// <param name="count">The number of sequential integers to generate.</param>
    /// <returns>A sequence that contains a range of sequential integral numbers.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="count"/> is less than 0, or <paramref name="start"/> + <paramref name="count"/> - 1 exceeds <see cref="int.MaxValue"/>.</exception>
    /// <example>
    /// <code>
    /// int[] numbers = VeloExtensions.Range(1, 5).ToArray(); // [1, 2, 3, 4, 5]
    /// </code>
    /// </example>
    public static VeloSequence<int, RangeSource, RangeEnumerator> Range(int start, int count)
        => new(new RangeSource(start, count));

    /// <summary>
    /// Generates a sequence that contains one repeated value.
    /// </summary>
    /// <typeparam name="T">The type of the value to be repeated in the result sequence.</typeparam>
    /// <param name="element">The value to be repeated.</param>
    /// <param name="count">The number of times to repeat the value in the generated sequence.</param>
    /// <returns>A sequence that contains a repeated value.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="count"/> is less than 0.</exception>
    public static VeloSequence<T, RepeatSource<T>, RepeatEnumerator<T>> Repeat<T>(T element, int count)
        => new(new RepeatSource<T>(element, count));

    /// <summary>
    /// Returns an empty sequence that has the specified type argument.
    /// </summary>
    /// <typeparam name="T">The type to assign to the elements of the returned sequence.</typeparam>
    /// <returns>An empty <see cref="VeloSequence{T, TSource, TEnumerator}"/>.</returns>
    public static VeloSequence<T, ArraySource<T>, ArrayEnumerator<T>> Empty<T>()
        => Array.Empty<T>().AsVelo();

    /// <summary>
    /// Wraps an <see cref="IEnumerable{T}"/> as a <see cref="VeloSequence{T, TSource, TEnumerator}"/>.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <param name="source">The enumerable sequence to wrap.</param>
    /// <returns>A <see cref="VeloSequence{T, TSource, TEnumerator}"/> backed by <paramref name="source"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="source"/> is <see langword="null"/>.</exception>
    /// <example>
    /// <code>
    /// var seq = Enumerable.Range(1, 10).AsVelo().Where(x =&gt; x % 2 == 0).ToArray();
    /// </code>
    /// </example>
    public static VeloSequence<T, EnumerableSource<T>, EnumerableEnumerator<T>> AsVelo<T>(this IEnumerable<T> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return new VeloSequence<T, EnumerableSource<T>, EnumerableEnumerator<T>>(new EnumerableSource<T>(source));
    }

    /// <summary>
    /// Concatenates an <see cref="IEnumerable{T}"/> to a <see cref="VeloSequence{T, TSource, TEnumerator}"/>.
    /// </summary>
    /// <typeparam name="T">The type of the elements of the input sequences.</typeparam>
    /// <typeparam name="TFirstSource">The value-type source of the first sequence.</typeparam>
    /// <typeparam name="TFirstEnumerator">The value-type enumerator of the first sequence.</typeparam>
    /// <param name="first">The first sequence to concatenate.</param>
    /// <param name="second">The enumerable sequence to concatenate to the first sequence.</param>
    /// <returns>A sequence that contains the concatenated elements of the two input sequences.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="second"/> is <see langword="null"/>.</exception>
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

    /// <summary>
    /// Projects each element of a sequence to an <see cref="IEnumerable{T}"/> and flattens the resulting sequences into one sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TResult">The type of the elements of the sequence returned by <paramref name="collectionSelector"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence of values to project.</param>
    /// <param name="collectionSelector">A transform function to apply to each element.</param>
    /// <returns>A sequence whose elements are the result of invoking the one-to-many transform function on each element of the input sequence.</returns>
    public static VeloSequence<TResult, SelectManySource<T, TResult, TResult, TSource, TEnumerator>,
        SelectManyEnumerator<T, TResult, TResult, TEnumerator>>
        SelectMany<T, TResult, TSource, TEnumerator>(
            this VeloSequence<T, TSource, TEnumerator> source,
            Func<T, IEnumerable<TResult>> collectionSelector)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new SelectManySource<T, TResult, TResult, TSource, TEnumerator>(
            source.Source, collectionSelector, static (_, item) => item));

    /// <summary>
    /// Projects each element of a sequence to an <see cref="IEnumerable{T}"/>, flattens the resulting sequences, and invokes a result selector function on each element therein.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TCollection">The type of the intermediate elements collected by <paramref name="collectionSelector"/>.</typeparam>
    /// <typeparam name="TResult">The type of the elements of the resulting sequence.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence of values to project.</param>
    /// <param name="collectionSelector">A transform function to apply to each element of the input sequence.</param>
    /// <param name="resultSelector">A transform function to apply to each element of the intermediate sequence.</param>
    /// <returns>A sequence whose elements are the result of invoking the one-to-many transform function and then mapping each element with <paramref name="resultSelector"/>.</returns>
    public static VeloSequence<TResult, SelectManySource<T, TCollection, TResult, TSource, TEnumerator>,
        SelectManyEnumerator<T, TCollection, TResult, TEnumerator>>
        SelectMany<T, TCollection, TResult, TSource, TEnumerator>(
            this VeloSequence<T, TSource, TEnumerator> source,
            Func<T, IEnumerable<TCollection>> collectionSelector,
            Func<T, TCollection, TResult> resultSelector)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new SelectManySource<T, TCollection, TResult, TSource, TEnumerator>(source.Source, collectionSelector, resultSelector));

    /// <summary>
    /// Projects each element of a sequence to an <see cref="IEnumerable{T}"/> by incorporating the element's index and flattens the resulting sequences.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TResult">The type of the elements of the sequence returned by <paramref name="collectionSelector"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence of values to project.</param>
    /// <param name="collectionSelector">A transform function to apply to each source element; the second parameter represents the index of the source element.</param>
    /// <returns>A flattened sequence of projected elements.</returns>
    public static VeloSequence<TResult, IndexedSelectManySource<T, TResult, TResult, TSource, TEnumerator>,
        IndexedSelectManyEnumerator<T, TResult, TResult, TEnumerator>>
        SelectMany<T, TResult, TSource, TEnumerator>(
            this VeloSequence<T, TSource, TEnumerator> source,
            Func<T, int, IEnumerable<TResult>> collectionSelector)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new IndexedSelectManySource<T, TResult, TResult, TSource, TEnumerator>(
            source.Source, collectionSelector, static (_, item) => item));

    /// <summary>
    /// Projects each element of a sequence to an <see cref="IEnumerable{T}"/> by incorporating the element's index, flattens the resulting sequences, and invokes a result selector function.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TCollection">The type of the intermediate elements collected by <paramref name="collectionSelector"/>.</typeparam>
    /// <typeparam name="TResult">The type of the elements of the resulting sequence.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence of values to project.</param>
    /// <param name="collectionSelector">A transform function to apply to each source element; the second parameter represents the index of the source element.</param>
    /// <param name="resultSelector">A transform function to apply to each element of the intermediate sequence.</param>
    /// <returns>A flattened sequence of transformed elements.</returns>
    public static VeloSequence<TResult, IndexedSelectManySource<T, TCollection, TResult, TSource, TEnumerator>,
        IndexedSelectManyEnumerator<T, TCollection, TResult, TEnumerator>>
        SelectMany<T, TCollection, TResult, TSource, TEnumerator>(
            this VeloSequence<T, TSource, TEnumerator> source,
            Func<T, int, IEnumerable<TCollection>> collectionSelector,
            Func<T, TCollection, TResult> resultSelector)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new IndexedSelectManySource<T, TCollection, TResult, TSource, TEnumerator>(source.Source, collectionSelector, resultSelector));

    /// <summary>
    /// Produces the set difference of two sequences.
    /// </summary>
    /// <typeparam name="T">The type of the elements of the input sequences.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence whose elements that are not also in <paramref name="second"/> will be returned.</param>
    /// <param name="second">A sequence whose elements that also occur in the first sequence will cause those elements to be removed from the returned sequence.</param>
    /// <param name="comparer">An optional <see cref="IEqualityComparer{T}"/> to compare values.</param>
    /// <returns>A sequence that contains the set difference of the elements of two sequences.</returns>
    public static VeloSequence<T, ExceptSource<T, TSource, TEnumerator>, ExceptEnumerator<T, TEnumerator>>
        Except<T, TSource, TEnumerator>(
            this VeloSequence<T, TSource, TEnumerator> source,
            IEnumerable<T> second,
            IEqualityComparer<T>? comparer = null)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new ExceptSource<T, TSource, TEnumerator>(source.Source, second, comparer));

    /// <summary>
    /// Produces the set intersection of two sequences.
    /// </summary>
    /// <typeparam name="T">The type of the elements of the input sequences.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence whose distinct elements that also appear in <paramref name="second"/> will be returned.</param>
    /// <param name="second">A sequence whose distinct elements that also appear in the first sequence will be returned.</param>
    /// <param name="comparer">An optional <see cref="IEqualityComparer{T}"/> to compare values.</param>
    /// <returns>A sequence that contains the elements that form the set intersection of two sequences.</returns>
    public static VeloSequence<T, IntersectSource<T, TSource, TEnumerator>, IntersectEnumerator<T, TEnumerator>>
        Intersect<T, TSource, TEnumerator>(
            this VeloSequence<T, TSource, TEnumerator> source,
            IEnumerable<T> second,
            IEqualityComparer<T>? comparer = null)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new IntersectSource<T, TSource, TEnumerator>(source.Source, second, comparer));

    /// <summary>
    /// Produces the set union of a sequence and an <see cref="IEnumerable{T}"/>.
    /// </summary>
    /// <typeparam name="T">The type of the elements of the input sequences.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence whose distinct elements form the first set for the union.</param>
    /// <param name="second">An enumerable sequence whose distinct elements form the second set for the union.</param>
    /// <param name="comparer">An optional <see cref="IEqualityComparer{T}"/> to compare values.</param>
    /// <returns>A sequence that contains the elements from both input sequences, excluding duplicates.</returns>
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

    /// <summary>
    /// Produces the set difference of two sequences according to a specified key selector function.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TKey">The type of key to identify elements by.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence whose elements that are not in <paramref name="second"/> will be returned.</param>
    /// <param name="second">A sequence of keys whose matching elements in <paramref name="source"/> will be excluded.</param>
    /// <param name="keySelector">A function to extract the key for each element.</param>
    /// <param name="comparer">An optional <see cref="IEqualityComparer{T}"/> to compare keys.</param>
    /// <returns>A sequence that contains the set difference of the elements of two sequences.</returns>
    public static VeloSequence<T, ExceptBySource<T, TKey, TSource, TEnumerator>, ExceptByEnumerator<T, TKey, TEnumerator>>
        ExceptBy<T, TKey, TSource, TEnumerator>(
            this VeloSequence<T, TSource, TEnumerator> source,
            IEnumerable<TKey> second,
            Func<T, TKey> keySelector,
            IEqualityComparer<TKey>? comparer = null)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new ExceptBySource<T, TKey, TSource, TEnumerator>(source.Source, second, keySelector, comparer));

    /// <summary>
    /// Produces the set intersection of two sequences according to a specified key selector function.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TKey">The type of key to identify elements by.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence whose distinct elements that also appear in <paramref name="second"/> will be returned.</param>
    /// <param name="second">A sequence of keys whose matching elements in <paramref name="source"/> will be returned.</param>
    /// <param name="keySelector">A function to extract the key for each element.</param>
    /// <param name="comparer">An optional <see cref="IEqualityComparer{T}"/> to compare keys.</param>
    /// <returns>A sequence that contains the elements that form the set intersection of two sequences.</returns>
    public static VeloSequence<T, IntersectBySource<T, TKey, TSource, TEnumerator>, IntersectByEnumerator<T, TKey, TEnumerator>>
        IntersectBy<T, TKey, TSource, TEnumerator>(
            this VeloSequence<T, TSource, TEnumerator> source,
            IEnumerable<TKey> second,
            Func<T, TKey> keySelector,
            IEqualityComparer<TKey>? comparer = null)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new IntersectBySource<T, TKey, TSource, TEnumerator>(source.Source, second, keySelector, comparer));

    /// <summary>
    /// Produces the set union of two sequences according to a specified key selector function.
    /// </summary>
    /// <typeparam name="T">The type of the elements of the input sequences.</typeparam>
    /// <typeparam name="TKey">The type of key to identify elements by.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence whose distinct elements form the first set for the union.</param>
    /// <param name="second">An enumerable sequence whose distinct elements form the second set for the union.</param>
    /// <param name="keySelector">A function to extract the key for each element.</param>
    /// <param name="comparer">An optional <see cref="IEqualityComparer{T}"/> to compare keys.</param>
    /// <returns>A sequence that contains the elements from both input sequences, excluding key duplicates.</returns>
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

    /// <summary>
    /// Returns distinct elements from a sequence according to a specified key selector function.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TKey">The type of key to distinguish elements by.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">The sequence to remove duplicate elements from.</param>
    /// <param name="keySelector">A function to extract the key for each element.</param>
    /// <param name="comparer">An optional <see cref="IEqualityComparer{T}"/> to compare keys.</param>
    /// <returns>A sequence that contains distinct elements from the source sequence.</returns>
    public static VeloSequence<T, DistinctBySource<T, TKey, TSource, TEnumerator>, DistinctByEnumerator<T, TKey, TEnumerator>>
        DistinctBy<T, TKey, TSource, TEnumerator>(
            this VeloSequence<T, TSource, TEnumerator> source,
            Func<T, TKey> keySelector,
            IEqualityComparer<TKey>? comparer = null)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new DistinctBySource<T, TKey, TSource, TEnumerator>(source.Source, keySelector, comparer));

    /// <summary>
    /// Returns a new sequence that contains the elements from <paramref name="source"/> with the last <paramref name="count"/> elements omitted.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">The sequence to omit elements from.</param>
    /// <param name="count">The number of elements to omit from the end of the sequence.</param>
    /// <returns>A new sequence that contains the elements from <paramref name="source"/> minus the last <paramref name="count"/> elements.</returns>
    public static VeloSequence<T, SkipLastSource<T, TSource, TEnumerator>, SkipLastEnumerator<T, TEnumerator>>
        SkipLast<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, int count)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new SkipLastSource<T, TSource, TEnumerator>(source.Source, count));

    /// <summary>
    /// Returns a new sequence that contains the last <paramref name="count"/> elements from <paramref name="source"/>.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">The sequence to take elements from.</param>
    /// <param name="count">The number of elements to take from the end of the sequence.</param>
    /// <returns>A new sequence that contains the last <paramref name="count"/> elements from <paramref name="source"/>.</returns>
    public static VeloSequence<T, TakeLastSource<T, TSource, TEnumerator>, TakeLastEnumerator<T, TEnumerator>>
        TakeLast<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, int count)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new TakeLastSource<T, TSource, TEnumerator>(source.Source, count));

    /// <summary>
    /// Produces the set union of two <see cref="VeloSequence{T, TSource, TEnumerator}"/> sequences.
    /// </summary>
    /// <typeparam name="T">The type of the elements of the input sequences.</typeparam>
    /// <typeparam name="TFirstSource">The value-type source of the first sequence.</typeparam>
    /// <typeparam name="TFirstEnumerator">The value-type enumerator of the first sequence.</typeparam>
    /// <typeparam name="TSecondSource">The value-type source of the second sequence.</typeparam>
    /// <typeparam name="TSecondEnumerator">The value-type enumerator of the second sequence.</typeparam>
    /// <param name="first">A sequence whose distinct elements form the first set for the union.</param>
    /// <param name="second">A sequence whose distinct elements form the second set for the union.</param>
    /// <param name="comparer">An optional <see cref="IEqualityComparer{T}"/> to compare values.</param>
    /// <returns>A sequence that contains the elements from both input sequences, excluding duplicates.</returns>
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

    /// <summary>
    /// Produces a sequence of tuples with elements from the two specified sequences.
    /// </summary>
    /// <typeparam name="TFirst">The type of the elements of the first input sequence.</typeparam>
    /// <typeparam name="TSecond">The type of the elements of the second input sequence.</typeparam>
    /// <typeparam name="TFirstSource">The value-type source of the first sequence.</typeparam>
    /// <typeparam name="TFirstEnumerator">The value-type enumerator of the first sequence.</typeparam>
    /// <typeparam name="TSecondSource">The value-type source of the second sequence.</typeparam>
    /// <typeparam name="TSecondEnumerator">The value-type enumerator of the second sequence.</typeparam>
    /// <param name="first">The first sequence to merge.</param>
    /// <param name="second">The second sequence to merge.</param>
    /// <returns>A sequence of <c>(First, Second)</c> tuples.</returns>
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

    /// <summary>
    /// Applies a specified function to the corresponding elements of a sequence and an <see cref="IEnumerable{T}"/>, producing a sequence of the results.
    /// </summary>
    /// <typeparam name="TFirst">The type of the elements of the first input sequence.</typeparam>
    /// <typeparam name="TSecond">The type of the elements of the second input sequence.</typeparam>
    /// <typeparam name="TResult">The type of the elements of the result sequence.</typeparam>
    /// <typeparam name="TFirstSource">The value-type source of the first sequence.</typeparam>
    /// <typeparam name="TFirstEnumerator">The value-type enumerator of the first sequence.</typeparam>
    /// <param name="first">The first sequence to merge.</param>
    /// <param name="second">The enumerable sequence to merge.</param>
    /// <param name="resultSelector">A function that specifies how to merge the elements from the two sequences.</param>
    /// <returns>A sequence that contains merged elements of the two input sequences.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="second"/> or <paramref name="resultSelector"/> is <see langword="null"/>.</exception>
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

    /// <summary>
    /// Produces a sequence of tuples with elements from a sequence and an <see cref="IEnumerable{T}"/>.
    /// </summary>
    /// <typeparam name="TFirst">The type of the elements of the first input sequence.</typeparam>
    /// <typeparam name="TSecond">The type of the elements of the second input sequence.</typeparam>
    /// <typeparam name="TFirstSource">The value-type source of the first sequence.</typeparam>
    /// <typeparam name="TFirstEnumerator">The value-type enumerator of the first sequence.</typeparam>
    /// <param name="first">The first sequence to merge.</param>
    /// <param name="second">The enumerable sequence to merge.</param>
    /// <returns>A sequence of <c>(First, Second)</c> tuples.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="second"/> is <see langword="null"/>.</exception>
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

    /// <summary>
    /// Returns the element at a specified <see cref="Index"/> in a sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence to return an element from.</param>
    /// <param name="index">The index (from the start or end) of the element to retrieve.</param>
    /// <returns>The element at the specified position in the source sequence.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="index"/> is outside the bounds of <paramref name="source"/>.</exception>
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

    /// <summary>
    /// Returns the element at a specified <see cref="Index"/> in a sequence or a default value if the index is out of range.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence to return an element from.</param>
    /// <param name="index">The index (from the start or end) of the element to retrieve.</param>
    /// <param name="defaultValue">The default value to return if <paramref name="index"/> is out of range.</param>
    /// <returns>The element at the specified position in the source sequence, or <paramref name="defaultValue"/> if the index is outside the bounds.</returns>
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
