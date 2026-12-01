using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Sources;

public struct RepeatEnumerator<T> : IVeloEnumerator<T>
{
    private readonly T _element;
    private readonly int _count;
    private int _index;

    public readonly T Current => _element;

    internal RepeatEnumerator(T element, int count)
    {
        _element = element;
        _count = count;
        _index = 0;
    }

    public bool MoveNext()
    {
        if (_index >= _count)
            return false;
        _index++;
        return true;
    }

    public readonly void Dispose() { }
}
