using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Parallel.Abstractions;
using VeloLinq.Structures.Parallel.Sources;

namespace VeloLinq.Extensions;

public static partial class VeloParallelExtensions
{
    /// <summary>
    /// Invokes a specified action for each element in a parallel sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence whose elements to process.</param>
    /// <param name="action">The delegate to invoke on each element.</param>
    /// <example>
    /// <code>
    /// items.AsVeloParallel().ForAll(x =&gt; Process(x));
    /// </code>
    /// </example>
    public static void ForAll<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Action<T> action)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => VeloParallelTerminals.ForAll<T, TSource, TEnumerator>(source.Source, source.Options, action);

    /// <summary>
    /// Returns the number of elements in a parallel sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence that contains elements to be counted.</param>
    /// <returns>The number of elements in <paramref name="source"/>.</returns>
    public static int Count<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => VeloParallelTerminals.Count<T, TSource, TEnumerator>(source.Source, source.Options);

    /// <summary>
    /// Returns the number of elements in a parallel sequence that satisfy a value-type predicate.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <typeparam name="TPredicate">The value type implementing <see cref="IPredicate{T}"/>.</typeparam>
    /// <param name="source">The parallel sequence that contains elements to be tested and counted.</param>
    /// <param name="predicate">The predicate struct to test each element for a condition.</param>
    /// <returns>The number of elements in <paramref name="source"/> that satisfy <paramref name="predicate"/>.</returns>
    public static int Count<T, TSource, TEnumerator, TPredicate>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        TPredicate predicate)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : struct, IPredicate<T>
        => VeloParallelTerminals.Count<T, TSource, TEnumerator, TPredicate>(source.Source, source.Options, predicate);

    /// <summary>
    /// Returns a number that represents how many elements in a parallel sequence satisfy a condition.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence that contains elements to be tested and counted.</param>
    /// <param name="predicate">A function to test each element for a condition.</param>
    /// <returns>The number of elements in <paramref name="source"/> that satisfy <paramref name="predicate"/>.</returns>
    public static int Count<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, bool> predicate)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Count(new DelegatePredicate<T>(predicate));

    /// <summary>
    /// Returns an <see cref="long"/> that represents the total number of elements in a parallel sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence that contains elements to be counted.</param>
    /// <returns>The number of elements in <paramref name="source"/>.</returns>
    public static long LongCount<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => VeloParallelTerminals.LongCount<T, TSource, TEnumerator>(source.Source, source.Options);

    /// <summary>
    /// Returns an <see cref="long"/> that represents how many elements in a parallel sequence satisfy a value-type predicate.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <typeparam name="TPredicate">The value type implementing <see cref="IPredicate{T}"/>.</typeparam>
    /// <param name="source">The parallel sequence that contains elements to be tested and counted.</param>
    /// <param name="predicate">The predicate struct to test each element for a condition.</param>
    /// <returns>The number of elements in <paramref name="source"/> that satisfy <paramref name="predicate"/>.</returns>
    public static long LongCount<T, TSource, TEnumerator, TPredicate>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        TPredicate predicate)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : struct, IPredicate<T>
        => VeloParallelTerminals.LongCount<T, TSource, TEnumerator, TPredicate>(source.Source, source.Options, predicate);

    /// <summary>
    /// Returns an <see cref="long"/> that represents how many elements in a parallel sequence satisfy a condition.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence that contains elements to be tested and counted.</param>
    /// <param name="predicate">A function to test each element for a condition.</param>
    /// <returns>The number of elements in <paramref name="source"/> that satisfy <paramref name="predicate"/>.</returns>
    public static long LongCount<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, bool> predicate)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.LongCount(new DelegatePredicate<T>(predicate));

    /// <summary>
    /// Determines whether a parallel sequence contains any elements.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence to check for emptiness.</param>
    /// <returns><see langword="true"/> if <paramref name="source"/> contains any elements; otherwise, <see langword="false"/>.</returns>
    public static bool Any<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => VeloParallelTerminals.Any<T, TSource, TEnumerator>(source.Source, source.Options);

    /// <summary>
    /// Determines whether any element of a parallel sequence satisfies a value-type predicate.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <typeparam name="TPredicate">The value type implementing <see cref="IPredicate{T}"/>.</typeparam>
    /// <param name="source">The parallel sequence whose elements to apply the predicate to.</param>
    /// <param name="predicate">The predicate struct to test each element for a condition.</param>
    /// <returns><see langword="true"/> if any elements in <paramref name="source"/> pass the test in <paramref name="predicate"/>; otherwise, <see langword="false"/>.</returns>
    public static bool Any<T, TSource, TEnumerator, TPredicate>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        TPredicate predicate)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : struct, IPredicate<T>
        => VeloParallelTerminals.Any<T, TSource, TEnumerator, TPredicate>(source.Source, source.Options, predicate);

    /// <summary>
    /// Determines whether any element of a parallel sequence satisfies a condition.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence whose elements to apply the predicate to.</param>
    /// <param name="predicate">A function to test each element for a condition.</param>
    /// <returns><see langword="true"/> if any elements in <paramref name="source"/> pass the test in <paramref name="predicate"/>; otherwise, <see langword="false"/>.</returns>
    public static bool Any<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, bool> predicate)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Any(new DelegatePredicate<T>(predicate));

    /// <summary>
    /// Determines whether all elements of a parallel sequence satisfy a value-type predicate.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <typeparam name="TPredicate">The value type implementing <see cref="IPredicate{T}"/>.</typeparam>
    /// <param name="source">The parallel sequence whose elements to apply the predicate to.</param>
    /// <param name="predicate">The predicate struct to test each element for a condition.</param>
    /// <returns><see langword="true"/> if every element of <paramref name="source"/> passes the test in <paramref name="predicate"/>, or if the sequence is empty; otherwise, <see langword="false"/>.</returns>
    public static bool All<T, TSource, TEnumerator, TPredicate>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        TPredicate predicate)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : struct, IPredicate<T>
        => VeloParallelTerminals.All<T, TSource, TEnumerator, TPredicate>(source.Source, source.Options, predicate);

    /// <summary>
    /// Determines whether all elements of a parallel sequence satisfy a condition.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence whose elements to apply the predicate to.</param>
    /// <param name="predicate">A function to test each element for a condition.</param>
    /// <returns><see langword="true"/> if every element of <paramref name="source"/> passes the test in <paramref name="predicate"/>, or if the sequence is empty; otherwise, <see langword="false"/>.</returns>
    public static bool All<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, bool> predicate)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.All(new DelegatePredicate<T>(predicate));

    /// <summary>
    /// Determines whether a parallel sequence contains a specified element by using the default equality comparer.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence in which to locate a value.</param>
    /// <param name="value">The value to locate in <paramref name="source"/>.</param>
    /// <returns><see langword="true"/> if <paramref name="source"/> contains an element that has the specified value; otherwise, <see langword="false"/>.</returns>
    public static bool Contains<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        T value)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => VeloParallelTerminals.Contains<T, TSource, TEnumerator>(source.Source, source.Options, value, null);

    /// <summary>
    /// Determines whether a parallel sequence contains a specified element by using a specified <see cref="IEqualityComparer{T}"/>.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence in which to locate a value.</param>
    /// <param name="value">The value to locate in <paramref name="source"/>.</param>
    /// <param name="comparer">An <see cref="IEqualityComparer{T}"/> to compare values, or <see langword="null"/> to use the default comparer.</param>
    /// <returns><see langword="true"/> if <paramref name="source"/> contains an element that has the specified value; otherwise, <see langword="false"/>.</returns>
    public static bool Contains<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        T value,
        IEqualityComparer<T>? comparer)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => VeloParallelTerminals.Contains<T, TSource, TEnumerator>(source.Source, source.Options, value, comparer);

    /// <summary>
    /// Returns the first element of a parallel sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence to return the first element of.</param>
    /// <returns>The first element in <paramref name="source"/>.</returns>
    public static T First<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => VeloParallelTerminals.First<T, TSource, TEnumerator>(source.Source, source.Options);

    /// <summary>
    /// Returns the first element in a parallel sequence that satisfies a value-type predicate.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <typeparam name="TPredicate">The value type implementing <see cref="IPredicate{T}"/>.</typeparam>
    /// <param name="source">The parallel sequence to return an element from.</param>
    /// <param name="predicate">The predicate struct to test each element for a condition.</param>
    /// <returns>The first element in <paramref name="source"/> that passes the test in <paramref name="predicate"/>.</returns>
    public static T First<T, TSource, TEnumerator, TPredicate>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        TPredicate predicate)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : struct, IPredicate<T>
        => VeloParallelTerminals.First<T, TSource, TEnumerator, TPredicate>(source.Source, source.Options, predicate);

    /// <summary>
    /// Returns the first element in a parallel sequence that satisfies a specified condition.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence to return an element from.</param>
    /// <param name="predicate">A function to test each element for a condition.</param>
    /// <returns>The first element in <paramref name="source"/> that passes the test in <paramref name="predicate"/>.</returns>
    public static T First<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, bool> predicate)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.First(new DelegatePredicate<T>(predicate));

    /// <summary>
    /// Returns the first element of a parallel sequence, or a default value if the sequence contains no elements.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence to return the first element of.</param>
    /// <returns><see langword="default"/>(<typeparamref name="T"/>) if <paramref name="source"/> is empty; otherwise, the first element in <paramref name="source"/>.</returns>
    public static T? FirstOrDefault<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => VeloParallelTerminals.FirstOrDefault<T, TSource, TEnumerator>(source.Source, source.Options);

    /// <summary>
    /// Returns the first element of a parallel sequence that satisfies a value-type predicate, or a default value if no such element is found.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <typeparam name="TPredicate">The value type implementing <see cref="IPredicate{T}"/>.</typeparam>
    /// <param name="source">The parallel sequence to return an element from.</param>
    /// <param name="predicate">The predicate struct to test each element for a condition.</param>
    /// <returns><see langword="default"/>(<typeparamref name="T"/>) if <paramref name="source"/> is empty or if no element passes the test; otherwise, the first element that passes <paramref name="predicate"/>.</returns>
    public static T? FirstOrDefault<T, TSource, TEnumerator, TPredicate>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        TPredicate predicate)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : struct, IPredicate<T>
        => VeloParallelTerminals.FirstOrDefault<T, TSource, TEnumerator, TPredicate>(source.Source, source.Options, predicate);

    /// <summary>
    /// Returns the first element of a parallel sequence that satisfies a condition, or a default value if no such element is found.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence to return an element from.</param>
    /// <param name="predicate">A function to test each element for a condition.</param>
    /// <returns><see langword="default"/>(<typeparamref name="T"/>) if <paramref name="source"/> is empty or if no element passes the test; otherwise, the first element that passes <paramref name="predicate"/>.</returns>
    public static T? FirstOrDefault<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, bool> predicate)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.FirstOrDefault(new DelegatePredicate<T>(predicate));

    /// <summary>
    /// Returns the last element of a parallel sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence to return the last element of.</param>
    /// <returns>The value at the last position in <paramref name="source"/>.</returns>
    public static T Last<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => VeloParallelTerminals.Last<T, TSource, TEnumerator>(source.Source, source.Options);

    /// <summary>
    /// Returns the last element of a parallel sequence that satisfies a value-type predicate.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <typeparam name="TPredicate">The value type implementing <see cref="IPredicate{T}"/>.</typeparam>
    /// <param name="source">The parallel sequence to return an element from.</param>
    /// <param name="predicate">The predicate struct to test each element for a condition.</param>
    /// <returns>The last element in <paramref name="source"/> that passes the test in <paramref name="predicate"/>.</returns>
    public static T Last<T, TSource, TEnumerator, TPredicate>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        TPredicate predicate)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : struct, IPredicate<T>
        => VeloParallelTerminals.Last<T, TSource, TEnumerator, TPredicate>(source.Source, source.Options, predicate);

    /// <summary>
    /// Returns the last element of a parallel sequence that satisfies a specified condition.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence to return an element from.</param>
    /// <param name="predicate">A function to test each element for a condition.</param>
    /// <returns>The last element in <paramref name="source"/> that passes the test in <paramref name="predicate"/>.</returns>
    public static T Last<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, bool> predicate)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Last(new DelegatePredicate<T>(predicate));

    /// <summary>
    /// Returns the last element of a parallel sequence, or a default value if the sequence contains no elements.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence to return the last element of.</param>
    /// <returns><see langword="default"/>(<typeparamref name="T"/>) if <paramref name="source"/> is empty; otherwise, the last element in <paramref name="source"/>.</returns>
    public static T? LastOrDefault<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => VeloParallelTerminals.LastOrDefault<T, TSource, TEnumerator>(source.Source, source.Options);

    /// <summary>
    /// Returns the last element of a parallel sequence that satisfies a value-type predicate, or a default value if no such element is found.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <typeparam name="TPredicate">The value type implementing <see cref="IPredicate{T}"/>.</typeparam>
    /// <param name="source">The parallel sequence to return an element from.</param>
    /// <param name="predicate">The predicate struct to test each element for a condition.</param>
    /// <returns><see langword="default"/>(<typeparamref name="T"/>) if <paramref name="source"/> is empty or if no element passes the test; otherwise, the last element that passes <paramref name="predicate"/>.</returns>
    public static T? LastOrDefault<T, TSource, TEnumerator, TPredicate>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        TPredicate predicate)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : struct, IPredicate<T>
        => VeloParallelTerminals.LastOrDefault<T, TSource, TEnumerator, TPredicate>(source.Source, source.Options, predicate);

    /// <summary>
    /// Returns the last element of a parallel sequence that satisfies a condition, or a default value if no such element is found.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence to return an element from.</param>
    /// <param name="predicate">A function to test each element for a condition.</param>
    /// <returns><see langword="default"/>(<typeparamref name="T"/>) if <paramref name="source"/> is empty or if no element passes the test; otherwise, the last element that passes <paramref name="predicate"/>.</returns>
    public static T? LastOrDefault<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, bool> predicate)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.LastOrDefault(new DelegatePredicate<T>(predicate));

    /// <summary>
    /// Returns the only element of a parallel sequence, and throws an exception if there is not exactly one element in the sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence to return the single element of.</param>
    /// <returns>The single element of <paramref name="source"/>.</returns>
    public static T Single<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => VeloParallelTerminals.Single<T, TSource, TEnumerator>(source.Source, source.Options);

    /// <summary>
    /// Returns the only element of a parallel sequence that satisfies a value-type predicate, and throws an exception if more than one such element exists.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <typeparam name="TPredicate">The value type implementing <see cref="IPredicate{T}"/>.</typeparam>
    /// <param name="source">The parallel sequence to return a single element from.</param>
    /// <param name="predicate">The predicate struct to test each element for a condition.</param>
    /// <returns>The single element of <paramref name="source"/> that satisfies <paramref name="predicate"/>.</returns>
    public static T Single<T, TSource, TEnumerator, TPredicate>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        TPredicate predicate)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : struct, IPredicate<T>
        => VeloParallelTerminals.Single<T, TSource, TEnumerator, TPredicate>(source.Source, source.Options, predicate);

    /// <summary>
    /// Returns the only element of a parallel sequence that satisfies a specified condition, and throws an exception if more than one such element exists.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence to return a single element from.</param>
    /// <param name="predicate">A function to test each element for a condition.</param>
    /// <returns>The single element of <paramref name="source"/> that satisfies <paramref name="predicate"/>.</returns>
    public static T Single<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, bool> predicate)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Single(new DelegatePredicate<T>(predicate));

    /// <summary>
    /// Returns the only element of a parallel sequence, or a default value if the sequence is empty; throws an exception if there is more than one element in the sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence to return the single element of.</param>
    /// <returns>The single element of <paramref name="source"/>, or <see langword="default"/>(<typeparamref name="T"/>) if <paramref name="source"/> contains no elements.</returns>
    public static T? SingleOrDefault<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => VeloParallelTerminals.SingleOrDefault<T, TSource, TEnumerator>(source.Source, source.Options);

    /// <summary>
    /// Returns the only element of a parallel sequence that satisfies a value-type predicate, or a default value if no such element exists; throws an exception if more than one element satisfies the predicate.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <typeparam name="TPredicate">The value type implementing <see cref="IPredicate{T}"/>.</typeparam>
    /// <param name="source">The parallel sequence to return a single element from.</param>
    /// <param name="predicate">The predicate struct to test each element for a condition.</param>
    /// <returns>The single element of <paramref name="source"/> that satisfies <paramref name="predicate"/>, or <see langword="default"/>(<typeparamref name="T"/>) if no such element is found.</returns>
    public static T? SingleOrDefault<T, TSource, TEnumerator, TPredicate>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        TPredicate predicate)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : struct, IPredicate<T>
        => VeloParallelTerminals.SingleOrDefault<T, TSource, TEnumerator, TPredicate>(source.Source, source.Options, predicate);

    /// <summary>
    /// Returns the only element of a parallel sequence that satisfies a specified condition, or a default value if no such element exists; throws an exception if more than one element satisfies the condition.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence to return a single element from.</param>
    /// <param name="predicate">A function to test each element for a condition.</param>
    /// <returns>The single element of <paramref name="source"/> that satisfies <paramref name="predicate"/>, or <see langword="default"/>(<typeparamref name="T"/>) if no such element is found.</returns>
    public static T? SingleOrDefault<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, bool> predicate)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.SingleOrDefault(new DelegatePredicate<T>(predicate));

    /// <summary>
    /// Returns the element at a specified index in a parallel sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence to return an element from.</param>
    /// <param name="index">The zero-based index of the element to retrieve.</param>
    /// <returns>The element at the specified position in <paramref name="source"/>.</returns>
    public static T ElementAt<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        int index)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => VeloParallelTerminals.ElementAt<T, TSource, TEnumerator>(source.Source, source.Options, index);

    /// <summary>
    /// Returns the element at a specified index in a parallel sequence or a default value if the index is out of range.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence to return an element from.</param>
    /// <param name="index">The zero-based index of the element to retrieve.</param>
    /// <returns><see langword="default"/>(<typeparamref name="T"/>) if <paramref name="index"/> is outside the bounds of <paramref name="source"/>; otherwise, the element at the specified position.</returns>
    public static T? ElementAtOrDefault<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        int index)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => VeloParallelTerminals.ElementAtOrDefault<T, TSource, TEnumerator>(source.Source, source.Options, index);

    /// <summary>
    /// Determines whether two parallel sequences are equal by comparing the elements using the default equality comparer for their type.
    /// </summary>
    /// <typeparam name="T">The type of the elements of the input sequences.</typeparam>
    /// <typeparam name="TFirstSource">The type of the first parallel source.</typeparam>
    /// <typeparam name="TFirstEnumerator">The type of the first source enumerator.</typeparam>
    /// <typeparam name="TSecondSource">The type of the second parallel source.</typeparam>
    /// <typeparam name="TSecondEnumerator">The type of the second source enumerator.</typeparam>
    /// <param name="first">A parallel sequence to compare to <paramref name="second"/>.</param>
    /// <param name="second">A parallel sequence to compare to the first sequence.</param>
    /// <returns><see langword="true"/> if the two source sequences are of equal length and their corresponding elements are equal; otherwise, <see langword="false"/>.</returns>
    public static bool SequenceEqual<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>(
        this VeloParallelSequence<T, TFirstSource, TFirstEnumerator> first,
        VeloParallelSequence<T, TSecondSource, TSecondEnumerator> second)
        where TFirstSource : struct, IVeloParallelSource<T, TFirstEnumerator>
        where TFirstEnumerator : struct, IVeloEnumerator<T>
        where TSecondSource : struct, IVeloParallelSource<T, TSecondEnumerator>
        where TSecondEnumerator : struct, IVeloEnumerator<T>
        => VeloParallelTerminals.SequenceEqual<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>(
            first.Source, first.Options, second.Source, second.Options, null);

    /// <summary>
    /// Determines whether two parallel sequences are equal by comparing their elements using a specified <see cref="IEqualityComparer{T}"/>.
    /// </summary>
    /// <typeparam name="T">The type of the elements of the input sequences.</typeparam>
    /// <typeparam name="TFirstSource">The type of the first parallel source.</typeparam>
    /// <typeparam name="TFirstEnumerator">The type of the first source enumerator.</typeparam>
    /// <typeparam name="TSecondSource">The type of the second parallel source.</typeparam>
    /// <typeparam name="TSecondEnumerator">The type of the second source enumerator.</typeparam>
    /// <param name="first">A parallel sequence to compare to <paramref name="second"/>.</param>
    /// <param name="second">A parallel sequence to compare to the first sequence.</param>
    /// <param name="comparer">An <see cref="IEqualityComparer{T}"/> to use to compare elements, or <see langword="null"/> to use the default comparer.</param>
    /// <returns><see langword="true"/> if the two source sequences are of equal length and their corresponding elements compare equal; otherwise, <see langword="false"/>.</returns>
    public static bool SequenceEqual<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>(
        this VeloParallelSequence<T, TFirstSource, TFirstEnumerator> first,
        VeloParallelSequence<T, TSecondSource, TSecondEnumerator> second,
        IEqualityComparer<T>? comparer)
        where TFirstSource : struct, IVeloParallelSource<T, TFirstEnumerator>
        where TFirstEnumerator : struct, IVeloEnumerator<T>
        where TSecondSource : struct, IVeloParallelSource<T, TSecondEnumerator>
        where TSecondEnumerator : struct, IVeloEnumerator<T>
        => VeloParallelTerminals.SequenceEqual<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>(
            first.Source, first.Options, second.Source, second.Options, comparer);

    /// <summary>
    /// Determines whether a parallel sequence and an <see cref="IEnumerable{T}"/> are equal by comparing the elements using the default equality comparer.
    /// </summary>
    /// <typeparam name="T">The type of the elements of the input sequences.</typeparam>
    /// <typeparam name="TFirstSource">The type of the first parallel source.</typeparam>
    /// <typeparam name="TFirstEnumerator">The type of the first source enumerator.</typeparam>
    /// <param name="first">A parallel sequence to compare to <paramref name="second"/>.</param>
    /// <param name="second">An <see cref="IEnumerable{T}"/> to compare to the first sequence.</param>
    /// <returns><see langword="true"/> if the two source sequences are of equal length and their corresponding elements are equal; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="second"/> is <see langword="null"/>.</exception>
    public static bool SequenceEqual<T, TFirstSource, TFirstEnumerator>(
        this VeloParallelSequence<T, TFirstSource, TFirstEnumerator> first,
        IEnumerable<T> second)
        where TFirstSource : struct, IVeloParallelSource<T, TFirstEnumerator>
        where TFirstEnumerator : struct, IVeloEnumerator<T>
    {
        ArgumentNullException.ThrowIfNull(second);
        return first.SequenceEqual(second.AsVeloParallel(), null);
    }

    /// <summary>
    /// Determines whether a parallel sequence and an <see cref="IEnumerable{T}"/> are equal by comparing their elements using a specified <see cref="IEqualityComparer{T}"/>.
    /// </summary>
    /// <typeparam name="T">The type of the elements of the input sequences.</typeparam>
    /// <typeparam name="TFirstSource">The type of the first parallel source.</typeparam>
    /// <typeparam name="TFirstEnumerator">The type of the first source enumerator.</typeparam>
    /// <param name="first">A parallel sequence to compare to <paramref name="second"/>.</param>
    /// <param name="second">An <see cref="IEnumerable{T}"/> to compare to the first sequence.</param>
    /// <param name="comparer">An <see cref="IEqualityComparer{T}"/> to use to compare elements, or <see langword="null"/> to use the default comparer.</param>
    /// <returns><see langword="true"/> if the two source sequences are of equal length and their corresponding elements compare equal; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="second"/> is <see langword="null"/>.</exception>
    public static bool SequenceEqual<T, TFirstSource, TFirstEnumerator>(
        this VeloParallelSequence<T, TFirstSource, TFirstEnumerator> first,
        IEnumerable<T> second,
        IEqualityComparer<T>? comparer)
        where TFirstSource : struct, IVeloParallelSource<T, TFirstEnumerator>
        where TFirstEnumerator : struct, IVeloEnumerator<T>
    {
        ArgumentNullException.ThrowIfNull(second);
        return first.SequenceEqual(second.AsVeloParallel(), comparer);
    }

    /// <summary>
    /// Applies an accumulator function over a parallel sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence to aggregate over.</param>
    /// <param name="func">An accumulator function to be invoked on each element.</param>
    /// <returns>The final accumulator value.</returns>
    /// <example>
    /// <code>
    /// int product = numbers.AsVeloParallel().Aggregate((acc, x) =&gt; acc * x);
    /// </code>
    /// </example>
    public static T Aggregate<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, T, T> func)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => VeloParallelTerminals.Aggregate<T, TSource, TEnumerator>(source.Source, source.Options, func);

    /// <summary>
    /// Applies an accumulator function over a parallel sequence, using a specified seed value as the initial accumulator value.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TAccumulate">The type of the accumulator value.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence to aggregate over.</param>
    /// <param name="seed">The initial accumulator value.</param>
    /// <param name="func">An accumulator function to be invoked on each element.</param>
    /// <returns>The final accumulator value.</returns>
    public static TAccumulate Aggregate<T, TAccumulate, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        TAccumulate seed,
        Func<TAccumulate, T, TAccumulate> func)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => VeloParallelTerminals.Aggregate<T, TAccumulate, TSource, TEnumerator>(source.Source, source.Options, seed, func);

    /// <summary>
    /// Applies an accumulator function over a parallel sequence, using a specified seed value, and transforms the final accumulator value using a result selector.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TAccumulate">The type of the accumulator value.</typeparam>
    /// <typeparam name="TResult">The type of the resulting value.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence to aggregate over.</param>
    /// <param name="seed">The initial accumulator value.</param>
    /// <param name="func">An accumulator function to be invoked on each element.</param>
    /// <param name="resultSelector">A function to transform the final accumulator value into the result value.</param>
    /// <returns>The transformed final accumulator value.</returns>
    public static TResult Aggregate<T, TAccumulate, TResult, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        TAccumulate seed,
        Func<TAccumulate, T, TAccumulate> func,
        Func<TAccumulate, TResult> resultSelector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => VeloParallelTerminals.Aggregate<T, TAccumulate, TResult, TSource, TEnumerator>(
            source.Source, source.Options, seed, func, resultSelector);

    /// <summary>
    /// Applies a thread-local accumulator function and a combine function over a parallel sequence, using a specified seed value, and transforms the final accumulator value.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TAccumulate">The type of the accumulator value.</typeparam>
    /// <typeparam name="TResult">The type of the resulting value.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence to aggregate over.</param>
    /// <param name="seed">The initial accumulator value for each partition.</param>
    /// <param name="updateAccumulatorFunc">An accumulator function to update a partition's accumulator value with an element.</param>
    /// <param name="combineAccumulatorsFunc">A function to combine two partition accumulator values.</param>
    /// <param name="resultSelector">A function to transform the final combined accumulator value into the result value.</param>
    /// <returns>The transformed final accumulator value.</returns>
    public static TResult Aggregate<T, TAccumulate, TResult, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        TAccumulate seed,
        Func<TAccumulate, T, TAccumulate> updateAccumulatorFunc,
        Func<TAccumulate, TAccumulate, TAccumulate> combineAccumulatorsFunc,
        Func<TAccumulate, TResult> resultSelector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => VeloParallelTerminals.Aggregate<T, TAccumulate, TResult, TSource, TEnumerator>(
            source.Source, source.Options, seed, updateAccumulatorFunc, combineAccumulatorsFunc, resultSelector);

    /// <summary>
    /// Applies a thread-local accumulator function and a combine function over a parallel sequence, using a seed factory for each partition, and transforms the final accumulator value.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TAccumulate">The type of the accumulator value.</typeparam>
    /// <typeparam name="TResult">The type of the resulting value.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence to aggregate over.</param>
    /// <param name="seedFactory">A function that produces the initial accumulator value for each partition.</param>
    /// <param name="updateAccumulatorFunc">An accumulator function to update a partition's accumulator value with an element.</param>
    /// <param name="combineAccumulatorsFunc">A function to combine two partition accumulator values.</param>
    /// <param name="resultSelector">A function to transform the final combined accumulator value into the result value.</param>
    /// <returns>The transformed final accumulator value.</returns>
    public static TResult Aggregate<T, TAccumulate, TResult, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<TAccumulate> seedFactory,
        Func<TAccumulate, T, TAccumulate> updateAccumulatorFunc,
        Func<TAccumulate, TAccumulate, TAccumulate> combineAccumulatorsFunc,
        Func<TAccumulate, TResult> resultSelector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => VeloParallelTerminals.Aggregate<T, TAccumulate, TResult, TSource, TEnumerator>(
            source.Source, source.Options, seedFactory, updateAccumulatorFunc, combineAccumulatorsFunc, resultSelector);
}
