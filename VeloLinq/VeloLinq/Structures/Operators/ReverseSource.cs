using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

public readonly struct ReverseSource<T, TSource, TEnumerator> : IVeloSource<T, ReverseEnumerator<T, TSource, TEnumerator>>
    where TSource : struct, IVeloSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;

    public SequenceInfo Info => _source.Info.AfterReverse();

    internal ReverseSource(TSource source) => _source = source;

    public ReverseEnumerator<T, TSource, TEnumerator> GetEnumerator() => new(_source);

    public int Count() => _source.Count();
}

public struct ReverseEnumerator<T, TSource, TEnumerator> : IVeloEnumerator<T>
    where TSource : struct, IVeloSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;
    private T[]? _items;
    private int _index;

    public T Current => _items![_index];

    internal ReverseEnumerator(TSource source)
    {
        _source = source;
        _items = null;
        _index = -1;
    }

    public bool MoveNext()
    {
        if (_items is null)
        {
            TEnumerator enumerator = _source.GetEnumerator();
            _items = VeloTerminals.ToArray<T, TEnumerator>(ref enumerator, _source.Info);
            _index = _items.Length;
        }

        if (_index <= 0)
        {
            _index = -1;
            return false;
        }

        _index--;
        return true;
    }

    public void Dispose() { }
}
