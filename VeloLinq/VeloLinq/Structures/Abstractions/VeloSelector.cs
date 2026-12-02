using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Abstractions;

/// <summary>
/// Wraps a concrete value-type <see cref="ISelector{T, TResult}"/> functor for use with VeloLinq <c>Select</c> overloads.
/// </summary>
/// <typeparam name="T">The type of the input element.</typeparam>
/// <typeparam name="TResult">The type of the projected result.</typeparam>
/// <typeparam name="TSelector">The concrete value-type selector implementing <see cref="ISelector{T, TResult}"/>.</typeparam>
/// <param name="selector">The struct selector instance to wrap.</param>
public readonly struct VeloSelector<T, TResult, TSelector>(TSelector selector) : ISelector<T, TResult>
    where TSelector : struct, ISelector<T, TResult>
{
    private readonly TSelector _selector = selector;

    /// <inheritdoc />
    public TResult Invoke(T value)
        => _selector.Invoke(value);
}

/// <summary>
/// Provides factory methods for wrapping value-type <see cref="ISelector{T, TResult}"/> functors without boxing or delegate overhead.
/// </summary>
/// <example>
/// <code>
/// public readonly struct MultiplyByTwo : ISelector&lt;int, long&gt;
/// {
///     public long Invoke(int value) =&gt; (long)value * 2;
/// }
///
/// long total = numbers.AsVelo()
///     .Select(VeloSelector.Create&lt;int, long, MultiplyByTwo&gt;(new MultiplyByTwo()))
///     .Sum();
/// </code>
/// </example>
public static class VeloSelector
{
    /// <summary>
    /// Creates a <see cref="VeloSelector{T, TResult, TSelector}"/> wrapper around a struct selector.
    /// </summary>
    /// <typeparam name="T">The type of the input element.</typeparam>
    /// <typeparam name="TResult">The type of the projected result.</typeparam>
    /// <typeparam name="TSelector">The concrete struct type implementing <see cref="ISelector{T, TResult}"/>.</typeparam>
    /// <param name="selector">The selector instance to wrap.</param>
    /// <returns>A zero-allocation <see cref="VeloSelector{T, TResult, TSelector}"/> wrapper.</returns>
    public static VeloSelector<T, TResult, TSelector> Create<T, TResult, TSelector>(TSelector selector)
            where TSelector : struct, ISelector<T, TResult>
        => new(selector);
}
