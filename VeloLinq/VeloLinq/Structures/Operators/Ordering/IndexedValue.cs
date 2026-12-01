using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

public struct IndexedValue<T>
{
    internal T Value;
    internal int Index;
    internal IndexedValue(T value, int index) { Value = value; Index = index; }
}
