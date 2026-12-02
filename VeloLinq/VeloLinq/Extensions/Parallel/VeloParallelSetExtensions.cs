using VeloLinq.Interfaces;
using VeloLinq.Structures.Parallel.Abstractions;
using VeloLinq.Structures.Parallel.Operators;
using VeloLinq.Structures.Parallel.Sources;

namespace VeloLinq.Extensions;

public static partial class VeloParallelExtensions
{
    /// <summary>
    /// Returns distinct elements from a parallel sequence by using the default equality comparer to compare values.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence to remove duplicate elements from.</param>
    /// <returns>A <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> containing distinct elements from <paramref name="source"/>.</returns>
    /// <example>
    /// <code>
    /// int[] unique = numbers.AsVeloParallel().Distinct().ToArray();
    /// </code>
    /// </example>
    public static VeloParallelSequence<T, ParallelDistinctSource<T, TSource, TEnumerator>, ParallelArrayEnumerator<T>>
        Distinct<T, TSource, TEnumerator>(
            this VeloParallelSequence<T, TSource, TEnumerator> source)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new ParallelDistinctSource<T, TSource, TEnumerator>(source.Source, null, source.Options), source.Options);

    /// <summary>
    /// Returns distinct elements from a parallel sequence by using a specified <see cref="IEqualityComparer{T}"/> to compare values.
    /// </summary>
    /// <typeparam name="T">The type of the elements in <paramref name="source"/>.</typeparam>
    /// <typeparam name="TSource">The type of the parallel source.</typeparam>
    /// <typeparam name="TEnumerator">The type of the source enumerator.</typeparam>
    /// <param name="source">The parallel sequence to remove duplicate elements from.</param>
    /// <param name="comparer">An <see cref="IEqualityComparer{T}"/> to compare values, or <see langword="null"/> to use the default comparer.</param>
    /// <returns>A <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> containing distinct elements from <paramref name="source"/>.</returns>
    public static VeloParallelSequence<T, ParallelDistinctSource<T, TSource, TEnumerator>, ParallelArrayEnumerator<T>>
        Distinct<T, TSource, TEnumerator>(
            this VeloParallelSequence<T, TSource, TEnumerator> source,
            IEqualityComparer<T>? comparer)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new ParallelDistinctSource<T, TSource, TEnumerator>(source.Source, comparer, source.Options), source.Options);

    /// <summary>
    /// Produces the set union of two parallel sequences by using the default equality comparer.
    /// </summary>
    /// <typeparam name="T">The type of the elements in the sequences.</typeparam>
    /// <typeparam name="TFirstSource">The type of the first parallel source.</typeparam>
    /// <typeparam name="TFirstEnumerator">The type of the first source enumerator.</typeparam>
    /// <typeparam name="TSecondSource">The type of the second parallel source.</typeparam>
    /// <typeparam name="TSecondEnumerator">The type of the second source enumerator.</typeparam>
    /// <param name="first">A parallel sequence whose distinct elements form the first set for the union.</param>
    /// <param name="second">A parallel sequence whose distinct elements form the second set for the union.</param>
    /// <returns>A <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> containing the elements from both input sequences, excluding duplicates.</returns>
    public static VeloParallelSequence<T,
        ParallelUnionSource<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>,
        ParallelArrayEnumerator<T>>
        Union<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>(
            this VeloParallelSequence<T, TFirstSource, TFirstEnumerator> first,
            VeloParallelSequence<T, TSecondSource, TSecondEnumerator> second)
            where TFirstSource : struct, IVeloParallelSource<T, TFirstEnumerator>
            where TFirstEnumerator : struct, IVeloEnumerator<T>
            where TSecondSource : struct, IVeloParallelSource<T, TSecondEnumerator>
            where TSecondEnumerator : struct, IVeloEnumerator<T>
        => new(new ParallelUnionSource<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>(
            first.Source, second.Source, null, first.Options), first.Options);

    /// <summary>
    /// Produces the set union of two parallel sequences by using a specified <see cref="IEqualityComparer{T}"/>.
    /// </summary>
    /// <typeparam name="T">The type of the elements in the sequences.</typeparam>
    /// <typeparam name="TFirstSource">The type of the first parallel source.</typeparam>
    /// <typeparam name="TFirstEnumerator">The type of the first source enumerator.</typeparam>
    /// <typeparam name="TSecondSource">The type of the second parallel source.</typeparam>
    /// <typeparam name="TSecondEnumerator">The type of the second source enumerator.</typeparam>
    /// <param name="first">A parallel sequence whose distinct elements form the first set for the union.</param>
    /// <param name="second">A parallel sequence whose distinct elements form the second set for the union.</param>
    /// <param name="comparer">An <see cref="IEqualityComparer{T}"/> to compare values, or <see langword="null"/> to use the default comparer.</param>
    /// <returns>A <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> containing the elements from both input sequences, excluding duplicates.</returns>
    public static VeloParallelSequence<T,
        ParallelUnionSource<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>,
        ParallelArrayEnumerator<T>>
        Union<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>(
            this VeloParallelSequence<T, TFirstSource, TFirstEnumerator> first,
            VeloParallelSequence<T, TSecondSource, TSecondEnumerator> second,
            IEqualityComparer<T>? comparer)
            where TFirstSource : struct, IVeloParallelSource<T, TFirstEnumerator>
            where TFirstEnumerator : struct, IVeloEnumerator<T>
            where TSecondSource : struct, IVeloParallelSource<T, TSecondEnumerator>
            where TSecondEnumerator : struct, IVeloEnumerator<T>
        => new(new ParallelUnionSource<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>(
            first.Source, second.Source, comparer, first.Options), first.Options);

    /// <summary>
    /// Produces the set union of a parallel sequence and an <see cref="IEnumerable{T}"/> by using the default equality comparer.
    /// </summary>
    /// <typeparam name="T">The type of the elements in the sequences.</typeparam>
    /// <typeparam name="TFirstSource">The type of the first parallel source.</typeparam>
    /// <typeparam name="TFirstEnumerator">The type of the first source enumerator.</typeparam>
    /// <param name="first">A parallel sequence whose distinct elements form the first set for the union.</param>
    /// <param name="second">An <see cref="IEnumerable{T}"/> whose distinct elements form the second set for the union.</param>
    /// <returns>A <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> containing the elements from both input sequences, excluding duplicates.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="second"/> is <see langword="null"/>.</exception>
    public static VeloParallelSequence<T,
        ParallelUnionSource<T, TFirstSource, TFirstEnumerator, ParallelEnumerableSource<T>, ParallelEnumerableEnumerator<T>>,
        ParallelArrayEnumerator<T>>
        Union<T, TFirstSource, TFirstEnumerator>(
            this VeloParallelSequence<T, TFirstSource, TFirstEnumerator> first,
            IEnumerable<T> second)
            where TFirstSource : struct, IVeloParallelSource<T, TFirstEnumerator>
            where TFirstEnumerator : struct, IVeloEnumerator<T>
    {
        ArgumentNullException.ThrowIfNull(second);
        return first.Union(second.AsVeloParallel());
    }

    /// <summary>
    /// Produces the set union of a parallel sequence and an <see cref="IEnumerable{T}"/> by using a specified <see cref="IEqualityComparer{T}"/>.
    /// </summary>
    /// <typeparam name="T">The type of the elements in the sequences.</typeparam>
    /// <typeparam name="TFirstSource">The type of the first parallel source.</typeparam>
    /// <typeparam name="TFirstEnumerator">The type of the first source enumerator.</typeparam>
    /// <param name="first">A parallel sequence whose distinct elements form the first set for the union.</param>
    /// <param name="second">An <see cref="IEnumerable{T}"/> whose distinct elements form the second set for the union.</param>
    /// <param name="comparer">An <see cref="IEqualityComparer{T}"/> to compare values, or <see langword="null"/> to use the default comparer.</param>
    /// <returns>A <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> containing the elements from both input sequences, excluding duplicates.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="second"/> is <see langword="null"/>.</exception>
    public static VeloParallelSequence<T,
        ParallelUnionSource<T, TFirstSource, TFirstEnumerator, ParallelEnumerableSource<T>, ParallelEnumerableEnumerator<T>>,
        ParallelArrayEnumerator<T>>
        Union<T, TFirstSource, TFirstEnumerator>(
            this VeloParallelSequence<T, TFirstSource, TFirstEnumerator> first,
            IEnumerable<T> second,
            IEqualityComparer<T>? comparer)
            where TFirstSource : struct, IVeloParallelSource<T, TFirstEnumerator>
            where TFirstEnumerator : struct, IVeloEnumerator<T>
    {
        ArgumentNullException.ThrowIfNull(second);
        return first.Union(second.AsVeloParallel(), comparer);
    }

    /// <summary>
    /// Produces the set intersection of two parallel sequences by using the default equality comparer.
    /// </summary>
    /// <typeparam name="T">The type of the elements in the sequences.</typeparam>
    /// <typeparam name="TFirstSource">The type of the first parallel source.</typeparam>
    /// <typeparam name="TFirstEnumerator">The type of the first source enumerator.</typeparam>
    /// <typeparam name="TSecondSource">The type of the second parallel source.</typeparam>
    /// <typeparam name="TSecondEnumerator">The type of the second source enumerator.</typeparam>
    /// <param name="first">A parallel sequence whose distinct elements that also appear in <paramref name="second"/> will be returned.</param>
    /// <param name="second">A parallel sequence whose distinct elements that also appear in <paramref name="first"/> will be returned.</param>
    /// <returns>A <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> containing the elements that form the set intersection of the two sequences.</returns>
    public static VeloParallelSequence<T,
        ParallelIntersectSource<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>,
        ParallelArrayEnumerator<T>>
        Intersect<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>(
            this VeloParallelSequence<T, TFirstSource, TFirstEnumerator> first,
            VeloParallelSequence<T, TSecondSource, TSecondEnumerator> second)
            where TFirstSource : struct, IVeloParallelSource<T, TFirstEnumerator>
            where TFirstEnumerator : struct, IVeloEnumerator<T>
            where TSecondSource : struct, IVeloParallelSource<T, TSecondEnumerator>
            where TSecondEnumerator : struct, IVeloEnumerator<T>
        => new(new ParallelIntersectSource<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>(
            first.Source, second.Source, null, first.Options), first.Options);

    /// <summary>
    /// Produces the set intersection of two parallel sequences by using a specified <see cref="IEqualityComparer{T}"/>.
    /// </summary>
    /// <typeparam name="T">The type of the elements in the sequences.</typeparam>
    /// <typeparam name="TFirstSource">The type of the first parallel source.</typeparam>
    /// <typeparam name="TFirstEnumerator">The type of the first source enumerator.</typeparam>
    /// <typeparam name="TSecondSource">The type of the second parallel source.</typeparam>
    /// <typeparam name="TSecondEnumerator">The type of the second source enumerator.</typeparam>
    /// <param name="first">A parallel sequence whose distinct elements that also appear in <paramref name="second"/> will be returned.</param>
    /// <param name="second">A parallel sequence whose distinct elements that also appear in <paramref name="first"/> will be returned.</param>
    /// <param name="comparer">An <see cref="IEqualityComparer{T}"/> to compare values, or <see langword="null"/> to use the default comparer.</param>
    /// <returns>A <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> containing the elements that form the set intersection of the two sequences.</returns>
    public static VeloParallelSequence<T,
        ParallelIntersectSource<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>,
        ParallelArrayEnumerator<T>>
        Intersect<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>(
            this VeloParallelSequence<T, TFirstSource, TFirstEnumerator> first,
            VeloParallelSequence<T, TSecondSource, TSecondEnumerator> second,
            IEqualityComparer<T>? comparer)
            where TFirstSource : struct, IVeloParallelSource<T, TFirstEnumerator>
            where TFirstEnumerator : struct, IVeloEnumerator<T>
            where TSecondSource : struct, IVeloParallelSource<T, TSecondEnumerator>
            where TSecondEnumerator : struct, IVeloEnumerator<T>
        => new(new ParallelIntersectSource<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>(
            first.Source, second.Source, comparer, first.Options), first.Options);

    /// <summary>
    /// Produces the set intersection of a parallel sequence and an <see cref="IEnumerable{T}"/> by using the default equality comparer.
    /// </summary>
    /// <typeparam name="T">The type of the elements in the sequences.</typeparam>
    /// <typeparam name="TFirstSource">The type of the first parallel source.</typeparam>
    /// <typeparam name="TFirstEnumerator">The type of the first source enumerator.</typeparam>
    /// <param name="first">A parallel sequence whose distinct elements that also appear in <paramref name="second"/> will be returned.</param>
    /// <param name="second">An <see cref="IEnumerable{T}"/> whose distinct elements that also appear in <paramref name="first"/> will be returned.</param>
    /// <returns>A <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> containing the elements that form the set intersection of the two sequences.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="second"/> is <see langword="null"/>.</exception>
    public static VeloParallelSequence<T,
        ParallelIntersectSource<T, TFirstSource, TFirstEnumerator, ParallelEnumerableSource<T>, ParallelEnumerableEnumerator<T>>,
        ParallelArrayEnumerator<T>>
        Intersect<T, TFirstSource, TFirstEnumerator>(
            this VeloParallelSequence<T, TFirstSource, TFirstEnumerator> first,
            IEnumerable<T> second)
            where TFirstSource : struct, IVeloParallelSource<T, TFirstEnumerator>
            where TFirstEnumerator : struct, IVeloEnumerator<T>
    {
        ArgumentNullException.ThrowIfNull(second);
        return first.Intersect(second.AsVeloParallel());
    }

    /// <summary>
    /// Produces the set intersection of a parallel sequence and an <see cref="IEnumerable{T}"/> by using a specified <see cref="IEqualityComparer{T}"/>.
    /// </summary>
    /// <typeparam name="T">The type of the elements in the sequences.</typeparam>
    /// <typeparam name="TFirstSource">The type of the first parallel source.</typeparam>
    /// <typeparam name="TFirstEnumerator">The type of the first source enumerator.</typeparam>
    /// <param name="first">A parallel sequence whose distinct elements that also appear in <paramref name="second"/> will be returned.</param>
    /// <param name="second">An <see cref="IEnumerable{T}"/> whose distinct elements that also appear in <paramref name="first"/> will be returned.</param>
    /// <param name="comparer">An <see cref="IEqualityComparer{T}"/> to compare values, or <see langword="null"/> to use the default comparer.</param>
    /// <returns>A <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> containing the elements that form the set intersection of the two sequences.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="second"/> is <see langword="null"/>.</exception>
    public static VeloParallelSequence<T,
        ParallelIntersectSource<T, TFirstSource, TFirstEnumerator, ParallelEnumerableSource<T>, ParallelEnumerableEnumerator<T>>,
        ParallelArrayEnumerator<T>>
        Intersect<T, TFirstSource, TFirstEnumerator>(
            this VeloParallelSequence<T, TFirstSource, TFirstEnumerator> first,
            IEnumerable<T> second,
            IEqualityComparer<T>? comparer)
            where TFirstSource : struct, IVeloParallelSource<T, TFirstEnumerator>
            where TFirstEnumerator : struct, IVeloEnumerator<T>
    {
        ArgumentNullException.ThrowIfNull(second);
        return first.Intersect(second.AsVeloParallel(), comparer);
    }

    /// <summary>
    /// Produces the set difference of two parallel sequences by using the default equality comparer.
    /// </summary>
    /// <typeparam name="T">The type of the elements in the sequences.</typeparam>
    /// <typeparam name="TFirstSource">The type of the first parallel source.</typeparam>
    /// <typeparam name="TFirstEnumerator">The type of the first source enumerator.</typeparam>
    /// <typeparam name="TSecondSource">The type of the second parallel source.</typeparam>
    /// <typeparam name="TSecondEnumerator">The type of the second source enumerator.</typeparam>
    /// <param name="first">A parallel sequence whose elements that are not also in <paramref name="second"/> will be returned.</param>
    /// <param name="second">A parallel sequence whose elements that also occur in <paramref name="first"/> will cause those elements to be removed from the returned sequence.</param>
    /// <returns>A <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> containing the set difference of the elements of the two sequences.</returns>
    public static VeloParallelSequence<T,
        ParallelExceptSource<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>,
        ParallelArrayEnumerator<T>>
        Except<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>(
            this VeloParallelSequence<T, TFirstSource, TFirstEnumerator> first,
            VeloParallelSequence<T, TSecondSource, TSecondEnumerator> second)
            where TFirstSource : struct, IVeloParallelSource<T, TFirstEnumerator>
            where TFirstEnumerator : struct, IVeloEnumerator<T>
            where TSecondSource : struct, IVeloParallelSource<T, TSecondEnumerator>
            where TSecondEnumerator : struct, IVeloEnumerator<T>
        => new(new ParallelExceptSource<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>(
            first.Source, second.Source, null, first.Options), first.Options);

    /// <summary>
    /// Produces the set difference of two parallel sequences by using a specified <see cref="IEqualityComparer{T}"/>.
    /// </summary>
    /// <typeparam name="T">The type of the elements in the sequences.</typeparam>
    /// <typeparam name="TFirstSource">The type of the first parallel source.</typeparam>
    /// <typeparam name="TFirstEnumerator">The type of the first source enumerator.</typeparam>
    /// <typeparam name="TSecondSource">The type of the second parallel source.</typeparam>
    /// <typeparam name="TSecondEnumerator">The type of the second source enumerator.</typeparam>
    /// <param name="first">A parallel sequence whose elements that are not also in <paramref name="second"/> will be returned.</param>
    /// <param name="second">A parallel sequence whose elements that also occur in <paramref name="first"/> will cause those elements to be removed from the returned sequence.</param>
    /// <param name="comparer">An <see cref="IEqualityComparer{T}"/> to compare values, or <see langword="null"/> to use the default comparer.</param>
    /// <returns>A <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> containing the set difference of the elements of the two sequences.</returns>
    public static VeloParallelSequence<T,
        ParallelExceptSource<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>,
        ParallelArrayEnumerator<T>>
        Except<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>(
            this VeloParallelSequence<T, TFirstSource, TFirstEnumerator> first,
            VeloParallelSequence<T, TSecondSource, TSecondEnumerator> second,
            IEqualityComparer<T>? comparer)
            where TFirstSource : struct, IVeloParallelSource<T, TFirstEnumerator>
            where TFirstEnumerator : struct, IVeloEnumerator<T>
            where TSecondSource : struct, IVeloParallelSource<T, TSecondEnumerator>
            where TSecondEnumerator : struct, IVeloEnumerator<T>
        => new(new ParallelExceptSource<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>(
            first.Source, second.Source, comparer, first.Options), first.Options);

    /// <summary>
    /// Produces the set difference of a parallel sequence and an <see cref="IEnumerable{T}"/> by using the default equality comparer.
    /// </summary>
    /// <typeparam name="T">The type of the elements in the sequences.</typeparam>
    /// <typeparam name="TFirstSource">The type of the first parallel source.</typeparam>
    /// <typeparam name="TFirstEnumerator">The type of the first source enumerator.</typeparam>
    /// <param name="first">A parallel sequence whose elements that are not also in <paramref name="second"/> will be returned.</param>
    /// <param name="second">An <see cref="IEnumerable{T}"/> whose elements that also occur in <paramref name="first"/> will cause those elements to be removed from the returned sequence.</param>
    /// <returns>A <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> containing the set difference of the elements of the two sequences.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="second"/> is <see langword="null"/>.</exception>
    public static VeloParallelSequence<T,
        ParallelExceptSource<T, TFirstSource, TFirstEnumerator, ParallelEnumerableSource<T>, ParallelEnumerableEnumerator<T>>,
        ParallelArrayEnumerator<T>>
        Except<T, TFirstSource, TFirstEnumerator>(
            this VeloParallelSequence<T, TFirstSource, TFirstEnumerator> first,
            IEnumerable<T> second)
            where TFirstSource : struct, IVeloParallelSource<T, TFirstEnumerator>
            where TFirstEnumerator : struct, IVeloEnumerator<T>
    {
        ArgumentNullException.ThrowIfNull(second);
        return first.Except(second.AsVeloParallel());
    }

    /// <summary>
    /// Produces the set difference of a parallel sequence and an <see cref="IEnumerable{T}"/> by using a specified <see cref="IEqualityComparer{T}"/>.
    /// </summary>
    /// <typeparam name="T">The type of the elements in the sequences.</typeparam>
    /// <typeparam name="TFirstSource">The type of the first parallel source.</typeparam>
    /// <typeparam name="TFirstEnumerator">The type of the first source enumerator.</typeparam>
    /// <param name="first">A parallel sequence whose elements that are not also in <paramref name="second"/> will be returned.</param>
    /// <param name="second">An <see cref="IEnumerable{T}"/> whose elements that also occur in <paramref name="first"/> will cause those elements to be removed from the returned sequence.</param>
    /// <param name="comparer">An <see cref="IEqualityComparer{T}"/> to compare values, or <see langword="null"/> to use the default comparer.</param>
    /// <returns>A <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/> containing the set difference of the elements of the two sequences.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="second"/> is <see langword="null"/>.</exception>
    public static VeloParallelSequence<T,
        ParallelExceptSource<T, TFirstSource, TFirstEnumerator, ParallelEnumerableSource<T>, ParallelEnumerableEnumerator<T>>,
        ParallelArrayEnumerator<T>>
        Except<T, TFirstSource, TFirstEnumerator>(
            this VeloParallelSequence<T, TFirstSource, TFirstEnumerator> first,
            IEnumerable<T> second,
            IEqualityComparer<T>? comparer)
            where TFirstSource : struct, IVeloParallelSource<T, TFirstEnumerator>
            where TFirstEnumerator : struct, IVeloEnumerator<T>
    {
        ArgumentNullException.ThrowIfNull(second);
        return first.Except(second.AsVeloParallel(), comparer);
    }
}
