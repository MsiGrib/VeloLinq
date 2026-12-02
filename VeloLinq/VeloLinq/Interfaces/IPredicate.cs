namespace VeloLinq.Interfaces;

/// <summary>
/// Defines a value-type-friendly predicate functor that evaluates a condition on an element of type <typeparamref name="T"/>.
/// Implement this interface on a <see langword="readonly struct"/> for zero-allocation, JIT-inlineable filtering.
/// </summary>
/// <typeparam name="T">The type of the element to test.</typeparam>
/// <example>
/// <code>
/// public readonly struct IsEven : IPredicate&lt;int&gt;
/// {
///     public bool Invoke(int value) =&gt; (value &amp; 1) == 0;
/// }
///
/// int[] evens = numbers.AsVelo().Where(new IsEven()).ToArray();
/// </code>
/// </example>
public interface IPredicate<in T>
{
    /// <summary>
    /// Evaluates the predicate condition for the specified element.
    /// </summary>
    /// <param name="value">The element to test.</param>
    /// <returns><see langword="true"/> if <paramref name="value"/> satisfies the condition; otherwise, <see langword="false"/>.</returns>
    bool Invoke(T value);
}
