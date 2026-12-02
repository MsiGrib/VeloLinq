using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Extensions;

public static partial class VeloExtensions
{
    /// <summary>
    /// Returns the minimum element in a sequence according to the specified comparer.
    /// </summary>
    /// <typeparam name="T">The type of the elements in the sequence.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">The sequence to determine the minimum element of.</param>
    /// <param name="comparer">The <see cref="IComparer{T}"/> to compare elements, or <see langword="null"/> to use the default comparer.</param>
    /// <returns>The minimum element in the sequence, or <see langword="null"/> if the sequence is empty and <typeparamref name="T"/> is nullable.</returns>
    /// <exception cref="InvalidOperationException">Thrown when <paramref name="source"/> contains no elements and <typeparamref name="T"/> is a non-nullable value type.</exception>
    /// <example>
    /// <code>
    /// string? shortest = new[] { "pear", "fig", "apple" }.AsVelo().Min(Comparer&lt;string&gt;.Default);
    /// </code>
    /// </example>
    public static T? Min<T, TSource, TEnumerator>(
        this VeloSequence<T, TSource, TEnumerator> source,
        IComparer<T>? comparer)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.MinWithComparer(ref enumerator, comparer, maximum: false);
    }

    /// <summary>
    /// Returns the maximum element in a sequence according to the specified comparer.
    /// </summary>
    /// <typeparam name="T">The type of the elements in the sequence.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">The sequence to determine the maximum element of.</param>
    /// <param name="comparer">The <see cref="IComparer{T}"/> to compare elements, or <see langword="null"/> to use the default comparer.</param>
    /// <returns>The maximum element in the sequence, or <see langword="null"/> if the sequence is empty and <typeparamref name="T"/> is nullable.</returns>
    /// <exception cref="InvalidOperationException">Thrown when <paramref name="source"/> contains no elements and <typeparamref name="T"/> is a non-nullable value type.</exception>
    /// <example>
    /// <code>
    /// string? longest = new[] { "pear", "fig", "apple" }.AsVelo().Max(Comparer&lt;string&gt;.Default);
    /// </code>
    /// </example>
    public static T? Max<T, TSource, TEnumerator>(
        this VeloSequence<T, TSource, TEnumerator> source,
        IComparer<T>? comparer)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        TEnumerator enumerator = source.GetEnumerator();

        return VeloTerminals.MinWithComparer(ref enumerator, comparer, maximum: true);
    }
}
