using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Extensions;

public static partial class VeloExtensions
{
    /// <summary>
    /// Adapts a <see cref="VeloSequence{T, TSource, TEnumerator}"/> to an <see cref="IEnumerable{T}"/>.
    /// </summary>
    /// <typeparam name="T">The type of the elements in the sequence.</typeparam>
    /// <typeparam name="TSource">The value-type sequence source.</typeparam>
    /// <typeparam name="TEnumerator">The value-type enumerator.</typeparam>
    /// <param name="source">The sequence to expose as an <see cref="IEnumerable{T}"/>.</param>
    /// <returns>An <see cref="IEnumerable{T}"/> that yields the elements of <paramref name="source"/>.</returns>
    /// <example>
    /// <code>
    /// IEnumerable&lt;int&gt; items = new[] { 1, 2, 3 }.AsVelo().Where(x =&gt; x &gt; 1).AsEnumerable();
    /// </code>
    /// </example>
    public static IEnumerable<T> AsEnumerable<T, TSource, TEnumerator>(
            this VeloSequence<T, TSource, TEnumerator> source)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => Enumerate(source);

    private static IEnumerable<T> Enumerate<T, TSource, TEnumerator>(
        VeloSequence<T, TSource, TEnumerator> source)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        TEnumerator enumerator = source.GetEnumerator();

        try
        {
            while (enumerator.MoveNext())
                yield return enumerator.Current;
        }
        finally
        {
            enumerator.Dispose();
        }
    }
}
