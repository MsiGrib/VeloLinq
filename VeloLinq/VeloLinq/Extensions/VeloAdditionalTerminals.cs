using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Extensions;

public static partial class VeloExtensions
{
    /// <summary>
    /// Returns a number that represents how many elements in the specified sequence satisfy a condition using a value-type predicate.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <typeparam name="TPredicate">The predicate type implementing <see cref="IPredicate{T}"/>.</typeparam>
    /// <param name="source">A sequence that contains elements to be tested and counted.</param>
    /// <param name="predicate">A value-type predicate to test each element for a condition.</param>
    /// <returns>A number that represents how many elements in the sequence satisfy the condition in the predicate.</returns>
    public static int Count<T, TSource, TEnumerator, TPredicate>(this VeloSequence<T, TSource, TEnumerator> source, TPredicate predicate)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : IPredicate<T>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.Count<T, TEnumerator, TPredicate>(ref enumerator, predicate);
    }

    /// <summary>
    /// Returns a number that represents how many elements in the specified sequence satisfy a condition.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence that contains elements to be tested and counted.</param>
    /// <param name="predicate">A function to test each element for a condition.</param>
    /// <returns>A number that represents how many elements in the sequence satisfy the condition in the predicate function.</returns>
    public static int Count<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, Func<T, bool> predicate)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.Count(new DelegatePredicate<T>(predicate));

    /// <summary>
    /// Returns an <see cref="long"/> that represents the total number of elements in a sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence that contains elements to be counted.</param>
    /// <returns>The number of elements in the source sequence.</returns>
    public static long LongCount<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        if (source.Info.ExactCount is int exact)
            return exact;

        if (source.Info.IsKnownEmpty)
            return 0L;

        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.LongCount<T, TEnumerator>(ref enumerator);
    }

    /// <summary>
    /// Returns a <see cref="long"/> that represents how many elements in a sequence satisfy a condition using a value-type predicate.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <typeparam name="TPredicate">The predicate type implementing <see cref="IPredicate{T}"/>.</typeparam>
    /// <param name="source">A sequence that contains elements to be tested and counted.</param>
    /// <param name="predicate">A value-type predicate to test each element for a condition.</param>
    /// <returns>A <see cref="long"/> that represents how many elements in the sequence satisfy the condition.</returns>
    public static long LongCount<T, TSource, TEnumerator, TPredicate>(this VeloSequence<T, TSource, TEnumerator> source, TPredicate predicate)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : IPredicate<T>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.LongCount<T, TEnumerator, TPredicate>(ref enumerator, predicate);
    }

    /// <summary>
    /// Returns a <see cref="long"/> that represents how many elements in a sequence satisfy a condition.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence that contains elements to be tested and counted.</param>
    /// <param name="predicate">A function to test each element for a condition.</param>
    /// <returns>A <see cref="long"/> that represents how many elements in the sequence satisfy the condition.</returns>
    public static long LongCount<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, Func<T, bool> predicate)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.LongCount(new DelegatePredicate<T>(predicate));

    /// <summary>
    /// Attempts to determine the number of elements in a sequence without forcing an enumeration.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence that contains elements to be counted.</param>
    /// <param name="count">When this method returns, contains the count of <paramref name="source"/> if known without enumerating, or zero otherwise.</param>
    /// <returns><see langword="true"/> if the count of <paramref name="source"/> can be determined without enumeration; otherwise, <see langword="false"/>.</returns>
    public static bool TryGetNonEnumeratedCount<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, out int count)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        SequenceInfo info = source.Info;

        if (info.ExactCount is int exact)
        {
            count = exact;

            return true;
        }

        if (info.IsKnownEmpty)
        {
            count = 0;

            return true;
        }

        count = 0;

        return false;
    }

    /// <summary>
    /// Returns the only element of a sequence, and throws an exception if there is not exactly one element in the sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence to return the single element of.</param>
    /// <returns>The single element of the input sequence.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the sequence contains zero or more than one element.</exception>
    public static T Single<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.Single<T, TEnumerator>(ref enumerator);
    }

    /// <summary>
    /// Returns the only element of a sequence that satisfies a value-type predicate, and throws an exception if more than one such element exists.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <typeparam name="TPredicate">The predicate type implementing <see cref="IPredicate{T}"/>.</typeparam>
    /// <param name="source">A sequence to return a single element from.</param>
    /// <param name="predicate">A value-type predicate to test an element for a condition.</param>
    /// <returns>The single element of the input sequence that satisfies the condition.</returns>
    /// <exception cref="InvalidOperationException">Thrown when no element or more than one element satisfies the condition.</exception>
    public static T Single<T, TSource, TEnumerator, TPredicate>(this VeloSequence<T, TSource, TEnumerator> source, TPredicate predicate)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : IPredicate<T>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.Single<T, TEnumerator, TPredicate>(ref enumerator, predicate);
    }

    /// <summary>
    /// Returns the only element of a sequence that satisfies a specified condition, and throws an exception if more than one such element exists.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence to return a single element from.</param>
    /// <param name="predicate">A function to test an element for a condition.</param>
    /// <returns>The single element of the input sequence that satisfies a condition.</returns>
    /// <exception cref="InvalidOperationException">Thrown when no element or more than one element satisfies the condition.</exception>
    public static T Single<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, Func<T, bool> predicate)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.Single(new DelegatePredicate<T>(predicate));

    /// <summary>
    /// Returns the only element of a sequence, or a specified default value if the sequence is empty; this method throws an exception if there is more than one element in the sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence to return the single element of.</param>
    /// <param name="defaultValue">The default value to return if the sequence is empty.</param>
    /// <returns>The single element of the input sequence, or <paramref name="defaultValue"/> if the sequence contains no elements.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the input sequence contains more than one element.</exception>
    public static T SingleOrDefault<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, T defaultValue = default!)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.SingleOrDefault(ref enumerator, defaultValue);
    }

    /// <summary>
    /// Returns the only element of a sequence that satisfies a value-type predicate, or a default value if no such element exists; this method throws an exception if more than one element satisfies the condition.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <typeparam name="TPredicate">The predicate type implementing <see cref="IPredicate{T}"/>.</typeparam>
    /// <param name="source">A sequence to return a single element from.</param>
    /// <param name="predicate">A value-type predicate to test an element for a condition.</param>
    /// <param name="defaultValue">The default value to return if no element satisfies the condition.</param>
    /// <returns>The single element that satisfies the condition, or <paramref name="defaultValue"/> if no such element is found.</returns>
    /// <exception cref="InvalidOperationException">Thrown when more than one element satisfies the condition.</exception>
    public static T SingleOrDefault<T, TSource, TEnumerator, TPredicate>(
        this VeloSequence<T, TSource, TEnumerator> source,
        TPredicate predicate,
        T defaultValue = default!)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : IPredicate<T>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.SingleOrDefault(ref enumerator, predicate, defaultValue);
    }

    /// <summary>
    /// Returns the only element of a sequence that satisfies a specified condition, or a default value if no such element exists; this method throws an exception if more than one element satisfies the condition.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence to return a single element from.</param>
    /// <param name="predicate">A function to test an element for a condition.</param>
    /// <param name="defaultValue">The default value to return if no element satisfies the condition.</param>
    /// <returns>The single element that satisfies the condition, or <paramref name="defaultValue"/> if no such element is found.</returns>
    /// <exception cref="InvalidOperationException">Thrown when more than one element satisfies the condition.</exception>
    public static T SingleOrDefault<T, TSource, TEnumerator>(
            this VeloSequence<T, TSource, TEnumerator> source,
            Func<T, bool> predicate,
            T defaultValue = default!)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.SingleOrDefault(new DelegatePredicate<T>(predicate), defaultValue);

    /// <summary>
    /// Applies an accumulator function over a sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence to aggregate over.</param>
    /// <param name="accumulator">An accumulator function to be invoked on each element.</param>
    /// <returns>The final accumulator value.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="accumulator"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">Thrown when <paramref name="source"/> contains no elements.</exception>
    public static T Aggregate<T, TSource, TEnumerator>(
        this VeloSequence<T, TSource, TEnumerator> source,
        Func<T, T, T> accumulator)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        ArgumentNullException.ThrowIfNull(accumulator);
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.Aggregate(ref enumerator, accumulator);
    }

    /// <summary>
    /// Applies an accumulator function over a sequence using a specified seed value.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <typeparam name="TAccumulate">The type of the accumulator value.</typeparam>
    /// <param name="source">A sequence to aggregate over.</param>
    /// <param name="seed">The initial accumulator value.</param>
    /// <param name="accumulator">An accumulator function to be invoked on each element.</param>
    /// <returns>The final accumulator value.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="accumulator"/> is <see langword="null"/>.</exception>
    public static TAccumulate Aggregate<T, TSource, TEnumerator, TAccumulate>(
        this VeloSequence<T, TSource, TEnumerator> source,
        TAccumulate seed,
        Func<TAccumulate, T, TAccumulate> accumulator)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        ArgumentNullException.ThrowIfNull(accumulator);
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.Aggregate(ref enumerator, seed, accumulator);
    }

    /// <summary>
    /// Applies an accumulator function over a sequence using a specified seed value and transforms the final accumulator value into a result value.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <typeparam name="TAccumulate">The type of the accumulator value.</typeparam>
    /// <typeparam name="TResult">The type of the resulting value.</typeparam>
    /// <param name="source">A sequence to aggregate over.</param>
    /// <param name="seed">The initial accumulator value.</param>
    /// <param name="accumulator">An accumulator function to be invoked on each element.</param>
    /// <param name="resultSelector">A function to transform the final accumulator value into the result value.</param>
    /// <returns>The transformed final accumulator value.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="accumulator"/> or <paramref name="resultSelector"/> is <see langword="null"/>.</exception>
    public static TResult Aggregate<T, TSource, TEnumerator, TAccumulate, TResult>(
        this VeloSequence<T, TSource, TEnumerator> source,
        TAccumulate seed,
        Func<TAccumulate, T, TAccumulate> accumulator,
        Func<TAccumulate, TResult> resultSelector)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        ArgumentNullException.ThrowIfNull(accumulator);
        ArgumentNullException.ThrowIfNull(resultSelector);
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.Aggregate(ref enumerator, seed, accumulator, resultSelector);
    }

    /// <summary>
    /// Creates a <see cref="List{T}"/> from a sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">The sequence to create a <see cref="List{T}"/> from.</param>
    /// <returns>A <see cref="List{T}"/> that contains elements from the input sequence.</returns>
    public static List<T> ToList<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        TEnumerator enumerator = source.GetEnumerator();
        return VeloTerminals.ToList<T, TEnumerator>(ref enumerator, source.Info.ExactCount);
    }

    /// <summary>
    /// Creates a <see cref="HashSet{T}"/> from a sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">The sequence to create a <see cref="HashSet{T}"/> from.</param>
    /// <param name="comparer">An optional <see cref="IEqualityComparer{T}"/> to compare elements.</param>
    /// <returns>A <see cref="HashSet{T}"/> that contains distinct elements from the input sequence.</returns>
    public static HashSet<T> ToHashSet<T, TSource, TEnumerator>(
        this VeloSequence<T, TSource, TEnumerator> source,
        IEqualityComparer<T>? comparer = null)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.ToHashSet(ref enumerator, comparer, source.Info.ExactCount);
    }

    /// <summary>
    /// Creates a <see cref="Dictionary{TKey, TValue}"/> from a sequence according to a specified key selector function.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TKey">The type of the key returned by <paramref name="keySelector"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">The sequence to create a <see cref="Dictionary{TKey, TValue}"/> from.</param>
    /// <param name="keySelector">A function to extract a key from each element.</param>
    /// <param name="comparer">An optional <see cref="IEqualityComparer{T}"/> to compare keys.</param>
    /// <returns>A <see cref="Dictionary{TKey, TValue}"/> that contains keys and values.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="keySelector"/> is <see langword="null"/>.</exception>
    public static Dictionary<TKey, T> ToDictionary<T, TKey, TSource, TEnumerator>(
        this VeloSequence<T, TSource, TEnumerator> source,
        Func<T, TKey> keySelector,
        IEqualityComparer<TKey>? comparer = null)
        where TKey : notnull
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        ArgumentNullException.ThrowIfNull(keySelector);
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.ToDictionary(ref enumerator, keySelector, comparer, source.Info.ExactCount);
    }

    /// <summary>
    /// Creates a <see cref="Dictionary{TKey, TValue}"/> from a sequence according to specified key and element selector functions.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TKey">The type of the key returned by <paramref name="keySelector"/>.</typeparam>
    /// <typeparam name="TElement">The type of the value returned by <paramref name="elementSelector"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">The sequence to create a <see cref="Dictionary{TKey, TValue}"/> from.</param>
    /// <param name="keySelector">A function to extract a key from each element.</param>
    /// <param name="elementSelector">A transform function to produce a result element value from each element.</param>
    /// <param name="comparer">An optional <see cref="IEqualityComparer{T}"/> to compare keys.</param>
    /// <returns>A <see cref="Dictionary{TKey, TValue}"/> that contains keys and projected values.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="keySelector"/> or <paramref name="elementSelector"/> is <see langword="null"/>.</exception>
    public static Dictionary<TKey, TElement> ToDictionary<T, TKey, TElement, TSource, TEnumerator>(
        this VeloSequence<T, TSource, TEnumerator> source,
        Func<T, TKey> keySelector,
        Func<T, TElement> elementSelector,
        IEqualityComparer<TKey>? comparer = null)
        where TKey : notnull
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        ArgumentNullException.ThrowIfNull(keySelector);
        ArgumentNullException.ThrowIfNull(elementSelector);
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.ToDictionary(ref enumerator, keySelector, elementSelector, comparer, source.Info.ExactCount);
    }

    /// <summary>
    /// Determines whether two sequences are equal by comparing their elements using an equality comparer.
    /// </summary>
    /// <typeparam name="T">The type of the elements of the input sequences.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">The first sequence to compare.</param>
    /// <param name="second">The enumerable sequence to compare to the first sequence.</param>
    /// <param name="comparer">An optional <see cref="IEqualityComparer{T}"/> to use to compare elements.</param>
    /// <returns><see langword="true"/> if the two source sequences are of equal length and their corresponding elements compare equal; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="second"/> is <see langword="null"/>.</exception>
    public static bool SequenceEqual<T, TSource, TEnumerator>(
        this VeloSequence<T, TSource, TEnumerator> source,
        IEnumerable<T> second,
        IEqualityComparer<T>? comparer = null)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        ArgumentNullException.ThrowIfNull(second);
        if (source.Info.ExactCount is int firstCount &&
            Enumerable.TryGetNonEnumeratedCount(second, out int secondCount) &&
            firstCount != secondCount)
        {
            return false;
        }

        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.SequenceEqual(ref enumerator, second, comparer);
    }

    /// <summary>
    /// Determines whether two <see cref="VeloSequence{T, TSource, TEnumerator}"/> sequences are equal by comparing their elements using an equality comparer.
    /// </summary>
    /// <typeparam name="T">The type of the elements of the input sequences.</typeparam>
    /// <typeparam name="TFirstSource">The value-type source of the first sequence.</typeparam>
    /// <typeparam name="TFirstEnumerator">The value-type enumerator of the first sequence.</typeparam>
    /// <typeparam name="TSecondSource">The value-type source of the second sequence.</typeparam>
    /// <typeparam name="TSecondEnumerator">The value-type enumerator of the second sequence.</typeparam>
    /// <param name="first">The first sequence to compare.</param>
    /// <param name="second">The second sequence to compare.</param>
    /// <param name="comparer">An optional <see cref="IEqualityComparer{T}"/> to use to compare elements.</param>
    /// <returns><see langword="true"/> if the two sequences are of equal length and their corresponding elements compare equal; otherwise, <see langword="false"/>.</returns>
    public static bool SequenceEqual<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>(
        this VeloSequence<T, TFirstSource, TFirstEnumerator> first,
        VeloSequence<T, TSecondSource, TSecondEnumerator> second,
        IEqualityComparer<T>? comparer = null)
        where TFirstSource : struct, IVeloSource<T, TFirstEnumerator>
        where TFirstEnumerator : struct, IVeloEnumerator<T>
        where TSecondSource : struct, IVeloSource<T, TSecondEnumerator>
        where TSecondEnumerator : struct, IVeloEnumerator<T>
    {
        if (first.Info.ExactCount is int firstCount &&
            second.Info.ExactCount is int secondCount &&
            firstCount != secondCount)
        {
            return false;
        }

        TFirstEnumerator firstEnumerator = first.GetEnumerator();
        TSecondEnumerator secondEnumerator;

        try
        {
            secondEnumerator = second.GetEnumerator();
        }
        catch
        {
            firstEnumerator.Dispose();

            throw;
        }

        return VeloTerminals.SequenceEqual(ref firstEnumerator, ref secondEnumerator, comparer);
    }

    /// <summary>
    /// Determines whether a sequence contains a specified element by using a specified <see cref="IEqualityComparer{T}"/>.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence in which to locate a value.</param>
    /// <param name="value">The value to locate in the sequence.</param>
    /// <param name="comparer">An equality comparer to compare values, or <see langword="null"/> to use the default equality comparer.</param>
    /// <returns><see langword="true"/> if the source sequence contains an element that has the specified value; otherwise, <see langword="false"/>.</returns>
    public static bool Contains<T, TSource, TEnumerator>(
        this VeloSequence<T, TSource, TEnumerator> source,
        T value,
        IEqualityComparer<T>? comparer)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        comparer ??= EqualityComparer<T>.Default;
        TEnumerator enumerator = source.GetEnumerator();

        try
        {
            while (enumerator.MoveNext())
            {
                if (comparer.Equals(enumerator.Current, value))
                    return true;
            }

            return false;
        }
        finally
        {
            enumerator.Dispose();
        }
    }

    /// <summary>
    /// Returns the minimum value in a sequence according to a specified key selector function.
    /// </summary>
    /// <typeparam name="TSource">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TKey">The type of key to compare elements by.</typeparam>
    /// <typeparam name="TSourceType">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence of values to determine the minimum value of.</param>
    /// <param name="keySelector">A function to extract the key for each element.</param>
    /// <param name="comparer">An optional <see cref="IComparer{T}"/> to compare keys.</param>
    /// <returns>The value with the minimum key in the sequence, or <see langword="null"/> if the sequence is empty and <typeparamref name="TSource"/> is nullable.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="keySelector"/> is <see langword="null"/>.</exception>
    public static TSource? MinBy<TSource, TKey, TSourceType, TEnumerator>(
        this VeloSequence<TSource, TSourceType, TEnumerator> source,
        Func<TSource, TKey> keySelector,
        IComparer<TKey>? comparer = null)
        where TSourceType : struct, IVeloSource<TSource, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<TSource>
    {
        ArgumentNullException.ThrowIfNull(keySelector);
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.MinBy(ref enumerator, keySelector, comparer, maximum: false);
    }

    /// <summary>
    /// Returns the maximum value in a sequence according to a specified key selector function.
    /// </summary>
    /// <typeparam name="TSource">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TKey">The type of key to compare elements by.</typeparam>
    /// <typeparam name="TSourceType">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">A sequence of values to determine the maximum value of.</param>
    /// <param name="keySelector">A function to extract the key for each element.</param>
    /// <param name="comparer">An optional <see cref="IComparer{T}"/> to compare keys.</param>
    /// <returns>The value with the maximum key in the sequence, or <see langword="null"/> if the sequence is empty and <typeparamref name="TSource"/> is nullable.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="keySelector"/> is <see langword="null"/>.</exception>
    public static TSource? MaxBy<TSource, TKey, TSourceType, TEnumerator>(
        this VeloSequence<TSource, TSourceType, TEnumerator> source,
        Func<TSource, TKey> keySelector,
        IComparer<TKey>? comparer = null)
        where TSourceType : struct, IVeloSource<TSource, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<TSource>
    {
        ArgumentNullException.ThrowIfNull(keySelector);
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.MinBy(ref enumerator, keySelector, comparer, maximum: true);
    }

    /// <summary>
    /// Returns an <see cref="long"/> that represents the total number of elements in a span-backed sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The ref-struct-compatible sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The ref-struct-compatible enumerator.</typeparam>
    /// <param name="source">A span-backed sequence that contains elements to be counted.</param>
    /// <returns>The number of elements in the source sequence.</returns>
    public static long LongCount<T, TSource, TEnumerator>(this VeloSpanSequence<T, TSource, TEnumerator> source)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        if (source.Info.ExactCount is int exact)
            return exact;

        if (source.Info.IsKnownEmpty)
            return 0L;

        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.LongCount<T, TEnumerator>(ref enumerator);
    }

    /// <summary>
    /// Returns the only element of a span-backed sequence, and throws an exception if there is not exactly one element in the sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The ref-struct-compatible sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The ref-struct-compatible enumerator.</typeparam>
    /// <param name="source">A span-backed sequence to return the single element of.</param>
    /// <returns>The single element of the input sequence.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the sequence contains zero or more than one element.</exception>
    public static T Single<T, TSource, TEnumerator>(this VeloSpanSequence<T, TSource, TEnumerator> source)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.Single<T, TEnumerator>(ref enumerator);
    }

    /// <summary>
    /// Returns the only element of a span-backed sequence, or a specified default value if the sequence is empty; this method throws an exception if there is more than one element in the sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The ref-struct-compatible sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The ref-struct-compatible enumerator.</typeparam>
    /// <param name="source">A span-backed sequence to return the single element of.</param>
    /// <param name="defaultValue">The default value to return if the sequence is empty.</param>
    /// <returns>The single element of the input sequence, or <paramref name="defaultValue"/> if the sequence contains no elements.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the input sequence contains more than one element.</exception>
    public static T SingleOrDefault<T, TSource, TEnumerator>(
        this VeloSpanSequence<T, TSource, TEnumerator> source,
        T defaultValue = default!)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.SingleOrDefault(ref enumerator, defaultValue);
    }

    /// <summary>
    /// Applies an accumulator function over a span-backed sequence using a specified seed value.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The ref-struct-compatible sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The ref-struct-compatible enumerator.</typeparam>
    /// <typeparam name="TAccumulate">The type of the accumulator value.</typeparam>
    /// <param name="source">A span-backed sequence to aggregate over.</param>
    /// <param name="seed">The initial accumulator value.</param>
    /// <param name="accumulator">An accumulator function to be invoked on each element.</param>
    /// <returns>The final accumulator value.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="accumulator"/> is <see langword="null"/>.</exception>
    public static TAccumulate Aggregate<T, TSource, TEnumerator, TAccumulate>(
        this VeloSpanSequence<T, TSource, TEnumerator> source,
        TAccumulate seed,
        Func<TAccumulate, T, TAccumulate> accumulator)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        ArgumentNullException.ThrowIfNull(accumulator);
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.Aggregate(ref enumerator, seed, accumulator);
    }

    /// <summary>
    /// Creates a <see cref="List{T}"/> from a span-backed sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The ref-struct-compatible sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The ref-struct-compatible enumerator.</typeparam>
    /// <param name="source">The span-backed sequence to create a <see cref="List{T}"/> from.</param>
    /// <returns>A <see cref="List{T}"/> that contains elements from the input sequence.</returns>
    public static List<T> ToList<T, TSource, TEnumerator>(this VeloSpanSequence<T, TSource, TEnumerator> source)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.ToList<T, TEnumerator>(ref enumerator, source.Info.ExactCount);
    }

    /// <summary>
    /// Returns a number that represents how many elements in a span-backed sequence satisfy a condition using a value-type predicate.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The ref-struct-compatible sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The ref-struct-compatible enumerator.</typeparam>
    /// <typeparam name="TPredicate">The predicate type implementing <see cref="IPredicate{T}"/>.</typeparam>
    /// <param name="source">A span-backed sequence that contains elements to be tested and counted.</param>
    /// <param name="predicate">A value-type predicate to test each element for a condition.</param>
    /// <returns>A number that represents how many elements in the sequence satisfy the condition in the predicate.</returns>
    public static int Count<T, TSource, TEnumerator, TPredicate>(
        this VeloSpanSequence<T, TSource, TEnumerator> source,
        TPredicate predicate)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
        where TPredicate : IPredicate<T>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.Count<T, TEnumerator, TPredicate>(ref enumerator, predicate);
    }

    /// <summary>
    /// Returns a number that represents how many elements in a span-backed sequence satisfy a condition.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The ref-struct-compatible sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The ref-struct-compatible enumerator.</typeparam>
    /// <param name="source">A span-backed sequence that contains elements to be tested and counted.</param>
    /// <param name="predicate">A function to test each element for a condition.</param>
    /// <returns>A number that represents how many elements in the sequence satisfy the condition in the predicate function.</returns>
    public static int Count<T, TSource, TEnumerator>(
            this VeloSpanSequence<T, TSource, TEnumerator> source,
            Func<T, bool> predicate)
            where TSource : IVeloSource<T, TEnumerator>, allows ref struct
            where TEnumerator : IVeloEnumerator<T>, allows ref struct
        => source.Count(new DelegatePredicate<T>(predicate));

    /// <summary>
    /// Returns a <see cref="long"/> that represents how many elements in a span-backed sequence satisfy a condition using a value-type predicate.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The ref-struct-compatible sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The ref-struct-compatible enumerator.</typeparam>
    /// <typeparam name="TPredicate">The predicate type implementing <see cref="IPredicate{T}"/>.</typeparam>
    /// <param name="source">A span-backed sequence that contains elements to be tested and counted.</param>
    /// <param name="predicate">A value-type predicate to test each element for a condition.</param>
    /// <returns>A <see cref="long"/> that represents how many elements in the sequence satisfy the condition.</returns>
    public static long LongCount<T, TSource, TEnumerator, TPredicate>(
        this VeloSpanSequence<T, TSource, TEnumerator> source,
        TPredicate predicate)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
        where TPredicate : IPredicate<T>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.LongCount<T, TEnumerator, TPredicate>(ref enumerator, predicate);
    }

    /// <summary>
    /// Returns a <see cref="long"/> that represents how many elements in a span-backed sequence satisfy a condition.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The ref-struct-compatible sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The ref-struct-compatible enumerator.</typeparam>
    /// <param name="source">A span-backed sequence that contains elements to be tested and counted.</param>
    /// <param name="predicate">A function to test each element for a condition.</param>
    /// <returns>A <see cref="long"/> that represents how many elements in the sequence satisfy the condition.</returns>
    public static long LongCount<T, TSource, TEnumerator>(
            this VeloSpanSequence<T, TSource, TEnumerator> source,
            Func<T, bool> predicate)
            where TSource : IVeloSource<T, TEnumerator>, allows ref struct
            where TEnumerator : IVeloEnumerator<T>, allows ref struct
        => source.LongCount(new DelegatePredicate<T>(predicate));

    /// <summary>
    /// Attempts to determine the number of elements in a span-backed sequence without forcing an enumeration.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The ref-struct-compatible sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The ref-struct-compatible enumerator.</typeparam>
    /// <param name="source">A span-backed sequence that contains elements to be counted.</param>
    /// <param name="count">When this method returns, contains the count of <paramref name="source"/> if known without enumerating, or zero otherwise.</param>
    /// <returns><see langword="true"/> if the count of <paramref name="source"/> can be determined without enumeration; otherwise, <see langword="false"/>.</returns>
    public static bool TryGetNonEnumeratedCount<T, TSource, TEnumerator>(
        this VeloSpanSequence<T, TSource, TEnumerator> source,
        out int count)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        SequenceInfo info = source.Info;

        if (info.ExactCount is int exact)
        {
            count = exact;

            return true;
        }

        if (info.IsKnownEmpty)
        {
            count = 0;

            return true;
        }

        count = 0;

        return false;
    }

    /// <summary>
    /// Returns the only element of a span-backed sequence that satisfies a value-type predicate, and throws an exception if more than one such element exists.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The ref-struct-compatible sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The ref-struct-compatible enumerator.</typeparam>
    /// <typeparam name="TPredicate">The predicate type implementing <see cref="IPredicate{T}"/>.</typeparam>
    /// <param name="source">A span-backed sequence to return a single element from.</param>
    /// <param name="predicate">A value-type predicate to test an element for a condition.</param>
    /// <returns>The single element of the input sequence that satisfies the condition.</returns>
    /// <exception cref="InvalidOperationException">Thrown when no element or more than one element satisfies the condition.</exception>
    public static T Single<T, TSource, TEnumerator, TPredicate>(
        this VeloSpanSequence<T, TSource, TEnumerator> source,
        TPredicate predicate)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
        where TPredicate : IPredicate<T>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.Single<T, TEnumerator, TPredicate>(ref enumerator, predicate);
    }

    /// <summary>
    /// Returns the only element of a span-backed sequence that satisfies a specified condition, and throws an exception if more than one such element exists.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The ref-struct-compatible sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The ref-struct-compatible enumerator.</typeparam>
    /// <param name="source">A span-backed sequence to return a single element from.</param>
    /// <param name="predicate">A function to test an element for a condition.</param>
    /// <returns>The single element of the input sequence that satisfies a condition.</returns>
    /// <exception cref="InvalidOperationException">Thrown when no element or more than one element satisfies the condition.</exception>
    public static T Single<T, TSource, TEnumerator>(
            this VeloSpanSequence<T, TSource, TEnumerator> source,
            Func<T, bool> predicate)
            where TSource : IVeloSource<T, TEnumerator>, allows ref struct
            where TEnumerator : IVeloEnumerator<T>, allows ref struct
        => source.Single(new DelegatePredicate<T>(predicate));

    /// <summary>
    /// Returns the only element of a span-backed sequence that satisfies a value-type predicate, or a default value if no such element exists; this method throws an exception if more than one element satisfies the condition.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The ref-struct-compatible sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The ref-struct-compatible enumerator.</typeparam>
    /// <typeparam name="TPredicate">The predicate type implementing <see cref="IPredicate{T}"/>.</typeparam>
    /// <param name="source">A span-backed sequence to return a single element from.</param>
    /// <param name="predicate">A value-type predicate to test an element for a condition.</param>
    /// <param name="defaultValue">The default value to return if no element satisfies the condition.</param>
    /// <returns>The single element that satisfies the condition, or <paramref name="defaultValue"/> if no such element is found.</returns>
    /// <exception cref="InvalidOperationException">Thrown when more than one element satisfies the condition.</exception>
    public static T SingleOrDefault<T, TSource, TEnumerator, TPredicate>(
        this VeloSpanSequence<T, TSource, TEnumerator> source,
        TPredicate predicate,
        T defaultValue = default!)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
        where TPredicate : IPredicate<T>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.SingleOrDefault(ref enumerator, predicate, defaultValue);
    }

    /// <summary>
    /// Returns the only element of a span-backed sequence that satisfies a specified condition, or a default value if no such element exists; this method throws an exception if more than one element satisfies the condition.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The ref-struct-compatible sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The ref-struct-compatible enumerator.</typeparam>
    /// <param name="source">A span-backed sequence to return a single element from.</param>
    /// <param name="predicate">A function to test an element for a condition.</param>
    /// <param name="defaultValue">The default value to return if no element satisfies the condition.</param>
    /// <returns>The single element that satisfies the condition, or <paramref name="defaultValue"/> if no such element is found.</returns>
    /// <exception cref="InvalidOperationException">Thrown when more than one element satisfies the condition.</exception>
    public static T SingleOrDefault<T, TSource, TEnumerator>(
            this VeloSpanSequence<T, TSource, TEnumerator> source,
            Func<T, bool> predicate,
            T defaultValue = default!)
            where TSource : IVeloSource<T, TEnumerator>, allows ref struct
            where TEnumerator : IVeloEnumerator<T>, allows ref struct
        => source.SingleOrDefault(new DelegatePredicate<T>(predicate), defaultValue);

    /// <summary>
    /// Applies an accumulator function over a span-backed sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The ref-struct-compatible sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The ref-struct-compatible enumerator.</typeparam>
    /// <param name="source">A span-backed sequence to aggregate over.</param>
    /// <param name="accumulator">An accumulator function to be invoked on each element.</param>
    /// <returns>The final accumulator value.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="accumulator"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">Thrown when <paramref name="source"/> contains no elements.</exception>
    public static T Aggregate<T, TSource, TEnumerator>(
        this VeloSpanSequence<T, TSource, TEnumerator> source,
        Func<T, T, T> accumulator)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        ArgumentNullException.ThrowIfNull(accumulator);
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.Aggregate(ref enumerator, accumulator);
    }

    /// <summary>
    /// Applies an accumulator function over a span-backed sequence using a specified seed value and transforms the final accumulator value into a result value.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The ref-struct-compatible sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The ref-struct-compatible enumerator.</typeparam>
    /// <typeparam name="TAccumulate">The type of the accumulator value.</typeparam>
    /// <typeparam name="TResult">The type of the resulting value.</typeparam>
    /// <param name="source">A span-backed sequence to aggregate over.</param>
    /// <param name="seed">The initial accumulator value.</param>
    /// <param name="accumulator">An accumulator function to be invoked on each element.</param>
    /// <param name="resultSelector">A function to transform the final accumulator value into the result value.</param>
    /// <returns>The transformed final accumulator value.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="accumulator"/> or <paramref name="resultSelector"/> is <see langword="null"/>.</exception>
    public static TResult Aggregate<T, TSource, TEnumerator, TAccumulate, TResult>(
        this VeloSpanSequence<T, TSource, TEnumerator> source,
        TAccumulate seed,
        Func<TAccumulate, T, TAccumulate> accumulator,
        Func<TAccumulate, TResult> resultSelector)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        ArgumentNullException.ThrowIfNull(accumulator);
        ArgumentNullException.ThrowIfNull(resultSelector);
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.Aggregate(ref enumerator, seed, accumulator, resultSelector);
    }

    /// <summary>
    /// Creates a <see cref="HashSet{T}"/> from a span-backed sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The ref-struct-compatible sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The ref-struct-compatible enumerator.</typeparam>
    /// <param name="source">The span-backed sequence to create a <see cref="HashSet{T}"/> from.</param>
    /// <param name="comparer">An optional <see cref="IEqualityComparer{T}"/> to compare elements.</param>
    /// <returns>A <see cref="HashSet{T}"/> that contains distinct elements from the input sequence.</returns>
    public static HashSet<T> ToHashSet<T, TSource, TEnumerator>(
        this VeloSpanSequence<T, TSource, TEnumerator> source,
        IEqualityComparer<T>? comparer = null)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.ToHashSet(ref enumerator, comparer, source.Info.ExactCount);
    }

    /// <summary>
    /// Creates a <see cref="Dictionary{TKey, TValue}"/> from a span-backed sequence according to a specified key selector function.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TKey">The type of the key returned by <paramref name="keySelector"/>.</typeparam>
    /// <typeparam name="TSource">The ref-struct-compatible sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The ref-struct-compatible enumerator.</typeparam>
    /// <param name="source">The span-backed sequence to create a <see cref="Dictionary{TKey, TValue}"/> from.</param>
    /// <param name="keySelector">A function to extract a key from each element.</param>
    /// <param name="comparer">An optional <see cref="IEqualityComparer{T}"/> to compare keys.</param>
    /// <returns>A <see cref="Dictionary{TKey, TValue}"/> that contains keys and values.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="keySelector"/> is <see langword="null"/>.</exception>
    public static Dictionary<TKey, T> ToDictionary<T, TKey, TSource, TEnumerator>(
        this VeloSpanSequence<T, TSource, TEnumerator> source,
        Func<T, TKey> keySelector,
        IEqualityComparer<TKey>? comparer = null)
        where TKey : notnull
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        ArgumentNullException.ThrowIfNull(keySelector);
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.ToDictionary(ref enumerator, keySelector, comparer, source.Info.ExactCount);
    }

    /// <summary>
    /// Creates a <see cref="Dictionary{TKey, TValue}"/> from a span-backed sequence according to specified key and element selector functions.
    /// </summary>
    /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TKey">The type of the key returned by <paramref name="keySelector"/>.</typeparam>
    /// <typeparam name="TElement">The type of the value returned by <paramref name="elementSelector"/>.</typeparam>
    /// <typeparam name="TSource">The ref-struct-compatible sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The ref-struct-compatible enumerator.</typeparam>
    /// <param name="source">The span-backed sequence to create a <see cref="Dictionary{TKey, TValue}"/> from.</param>
    /// <param name="keySelector">A function to extract a key from each element.</param>
    /// <param name="elementSelector">A transform function to produce a result element value from each element.</param>
    /// <param name="comparer">An optional <see cref="IEqualityComparer{T}"/> to compare keys.</param>
    /// <returns>A <see cref="Dictionary{TKey, TValue}"/> that contains keys and projected values.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="keySelector"/> or <paramref name="elementSelector"/> is <see langword="null"/>.</exception>
    public static Dictionary<TKey, TElement> ToDictionary<T, TKey, TElement, TSource, TEnumerator>(
        this VeloSpanSequence<T, TSource, TEnumerator> source,
        Func<T, TKey> keySelector,
        Func<T, TElement> elementSelector,
        IEqualityComparer<TKey>? comparer = null)
        where TKey : notnull
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        ArgumentNullException.ThrowIfNull(keySelector);
        ArgumentNullException.ThrowIfNull(elementSelector);
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.ToDictionary(ref enumerator, keySelector, elementSelector, comparer, source.Info.ExactCount);
    }

    /// <summary>
    /// Determines whether a span-backed sequence and an <see cref="IEnumerable{T}"/> are equal by comparing their elements using an equality comparer.
    /// </summary>
    /// <typeparam name="T">The type of the elements of the input sequences.</typeparam>
    /// <typeparam name="TSource">The ref-struct-compatible sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The ref-struct-compatible enumerator.</typeparam>
    /// <param name="source">The span-backed sequence to compare.</param>
    /// <param name="second">The enumerable sequence to compare to the first sequence.</param>
    /// <param name="comparer">An optional <see cref="IEqualityComparer{T}"/> to use to compare elements.</param>
    /// <returns><see langword="true"/> if the two source sequences are of equal length and their corresponding elements compare equal; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="second"/> is <see langword="null"/>.</exception>
    public static bool SequenceEqual<T, TSource, TEnumerator>(
        this VeloSpanSequence<T, TSource, TEnumerator> source,
        IEnumerable<T> second,
        IEqualityComparer<T>? comparer = null)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        ArgumentNullException.ThrowIfNull(second);
        if (source.Info.ExactCount is int firstCount &&
            Enumerable.TryGetNonEnumeratedCount(second, out int secondCount) &&
            firstCount != secondCount)
        {
            return false;
        }

        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.SequenceEqual(ref enumerator, second, comparer);
    }

    /// <summary>
    /// Returns the minimum value in a span-backed sequence according to a specified key selector function.
    /// </summary>
    /// <typeparam name="TSource">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TKey">The type of key to compare elements by.</typeparam>
    /// <typeparam name="TSourceType">The ref-struct-compatible sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The ref-struct-compatible enumerator.</typeparam>
    /// <param name="source">A span-backed sequence of values to determine the minimum value of.</param>
    /// <param name="keySelector">A function to extract the key for each element.</param>
    /// <param name="comparer">An optional <see cref="IComparer{T}"/> to compare keys.</param>
    /// <returns>The value with the minimum key in the sequence, or <see langword="null"/> if the sequence is empty and <typeparamref name="TSource"/> is nullable.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="keySelector"/> is <see langword="null"/>.</exception>
    public static TSource? MinBy<TSource, TKey, TSourceType, TEnumerator>(
        this VeloSpanSequence<TSource, TSourceType, TEnumerator> source,
        Func<TSource, TKey> keySelector,
        IComparer<TKey>? comparer = null)
        where TSourceType : IVeloSource<TSource, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<TSource>, allows ref struct
    {
        ArgumentNullException.ThrowIfNull(keySelector);
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.MinBy(ref enumerator, keySelector, comparer, maximum: false);
    }

    /// <summary>
    /// Returns the maximum value in a span-backed sequence according to a specified key selector function.
    /// </summary>
    /// <typeparam name="TSource">The type of the elements of <paramref name="source"/>.</typeparam>
    /// <typeparam name="TKey">The type of key to compare elements by.</typeparam>
    /// <typeparam name="TSourceType">The ref-struct-compatible sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The ref-struct-compatible enumerator.</typeparam>
    /// <param name="source">A span-backed sequence of values to determine the maximum value of.</param>
    /// <param name="keySelector">A function to extract the key for each element.</param>
    /// <param name="comparer">An optional <see cref="IComparer{T}"/> to compare keys.</param>
    /// <returns>The value with the maximum key in the sequence, or <see langword="null"/> if the sequence is empty and <typeparamref name="TSource"/> is nullable.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="keySelector"/> is <see langword="null"/>.</exception>
    public static TSource? MaxBy<TSource, TKey, TSourceType, TEnumerator>(
        this VeloSpanSequence<TSource, TSourceType, TEnumerator> source,
        Func<TSource, TKey> keySelector,
        IComparer<TKey>? comparer = null)
        where TSourceType : IVeloSource<TSource, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<TSource>, allows ref struct
    {
        ArgumentNullException.ThrowIfNull(keySelector);
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.MinBy(ref enumerator, keySelector, comparer, maximum: true);
    }
}
