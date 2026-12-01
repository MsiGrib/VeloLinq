using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

public interface IOrderedComparer<T>
{
    IComparer<IndexedValue<T>> CreateKeyComparer(IndexedValue<T>[] items);
}
