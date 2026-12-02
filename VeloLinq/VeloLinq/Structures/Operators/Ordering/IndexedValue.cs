using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

/// <summary>
/// Pairs an element with its original zero-based index for stable sorting.
/// </summary>
/// <typeparam name="T">The type of the element.</typeparam>
public struct IndexedValue<T>
{
    internal T Value;
    internal int Index;
    internal IndexedValue(T value, int index) { Value = value; Index = index; }
}
