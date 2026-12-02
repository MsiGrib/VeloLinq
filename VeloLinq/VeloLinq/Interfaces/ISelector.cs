namespace VeloLinq.Interfaces;

/// <summary>
/// Defines a value-type-friendly projection functor that transforms an element of type <typeparamref name="T"/> into <typeparamref name="TResult"/>.
/// Implement this interface on a <see langword="readonly struct"/> for zero-allocation, JIT-inlineable projections.
/// </summary>
/// <typeparam name="T">The type of the input element.</typeparam>
/// <typeparam name="TResult">The type of the projected result.</typeparam>
/// <example>
/// <code>
/// public readonly struct DoubleValue : ISelector&lt;int, long&gt;
/// {
///     public long Invoke(int value) =&gt; (long)value * 2;
/// }
///
/// long sum = numbers.AsVelo()
///     .Select(VeloSelector.Create&lt;int, long, DoubleValue&gt;(new DoubleValue()))
///     .Sum();
/// </code>
/// </example>
public interface ISelector<in T, out TResult>
{
    /// <summary>
    /// Transforms the specified input element into a result value.
    /// </summary>
    /// <param name="value">The input element to transform.</param>
    /// <returns>The projected value of type <typeparamref name="TResult"/>.</returns>
    TResult Invoke(T value);
}
