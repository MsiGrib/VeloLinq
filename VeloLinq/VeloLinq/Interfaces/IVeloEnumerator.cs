namespace VeloLinq.Interfaces;

public interface IVeloEnumerator<T> : IDisposable
{
    T Current { get; }
    bool MoveNext();
}
