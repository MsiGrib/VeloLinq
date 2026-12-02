using VeloLinq.Structures.Parallel.Abstractions;
using VeloLinq.Structures.Parallel.Sources;

namespace VeloLinq.Extensions;

/// <summary>
/// Provides factory methods for creating parallel VeloLinq sequences.
/// </summary>
public static class VeloParallel
{
    /// <summary>
    /// Generates a parallel sequence of integral numbers within a specified range.
    /// </summary>
    /// <param name="start">The value of the first integer in the sequence.</param>
    /// <param name="count">The number of sequential integers to generate.</param>
    /// <returns>A parallel sequence that contains a range of sequential integral numbers.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="count"/> is less than 0, or <paramref name="start"/> + <paramref name="count"/> - 1 exceeds <see cref="int.MaxValue"/>.</exception>
    /// <example>
    /// <code>
    /// int sum = VeloParallel.Range(1, 1000).Sum();
    /// </code>
    /// </example>
    public static VeloParallelSequence<int, ParallelRangeSource, ParallelRangeEnumerator> Range(int start, int count)
        => new(new ParallelRangeSource(start, count), ParallelQueryOptions.Default);

    /// <summary>
    /// Generates a parallel sequence that contains one repeated value.
    /// </summary>
    /// <typeparam name="TResult">The type of the value to be repeated in the result sequence.</typeparam>
    /// <param name="element">The value to be repeated.</param>
    /// <param name="count">The number of times to repeat the value in the generated sequence.</param>
    /// <returns>A parallel sequence that contains a repeated value.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="count"/> is less than 0.</exception>
    public static VeloParallelSequence<TResult, ParallelRepeatSource<TResult>, ParallelRepeatEnumerator<TResult>> Repeat<TResult>(
        TResult element,
        int count)
        => new(new ParallelRepeatSource<TResult>(element, count), ParallelQueryOptions.Default);

    /// <summary>
    /// Returns an empty parallel sequence of the specified element type.
    /// </summary>
    /// <typeparam name="TResult">The type to assign to the elements of the returned sequence.</typeparam>
    /// <returns>An empty <see cref="VeloParallelSequence{T, TSource, TEnumerator}"/>.</returns>
    public static VeloParallelSequence<TResult, ParallelArraySource<TResult>, ParallelArrayEnumerator<TResult>> Empty<TResult>()
        => new(new ParallelArraySource<TResult>([]), ParallelQueryOptions.Default);
}
