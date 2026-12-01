using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Interfaces;

public interface IVeloSource<T, TEnumerator>
    where TEnumerator : IVeloEnumerator<T>, allows ref struct
{
    SequenceInfo Info { get; }
    TEnumerator GetEnumerator();
    int Count();
}
