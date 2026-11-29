using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

public readonly struct ShuffleSource<T, TSource, TEnumerator>
    : IVeloSource<T, ShuffleEnumerator<T, TEnumerator>>
    where TSource : struct, IVeloSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;

    public SequenceInfo Info
    {
        get
        {
            SequenceInfo info = _source.Info;
            return new SequenceInfo(info.ExactCount, info.UpperBound ?? info.ExactCount,
                false, info.IsKnownEmpty || info.ExactCount == 0, false);
        }
    }

    internal ShuffleSource(TSource source) => _source = source;

    public ShuffleEnumerator<T, TEnumerator> GetEnumerator()
        => new(_source.GetEnumerator());

    public int Count() => _source.Count();
}

public struct ShuffleEnumerator<T, TEnumerator> : IVeloEnumerator<T>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private TEnumerator _source;
    private List<T>? _items;
    private int _index;
    private bool _initialized;
    private bool _sourceDisposed;

    public T Current { get; private set; }

    internal ShuffleEnumerator(TEnumerator source)
    {
        _source = source;
        _items = null;
        _index = 0;
        _initialized = false;
        _sourceDisposed = false;
        Current = default!;
    }

    public bool MoveNext()
    {
        EnsureInitialized();
        if (_index >= _items!.Count)
            return false;
        Current = _items[_index++];
        return true;
    }

    private void EnsureInitialized()
    {
        if (_initialized)
            return;

        _initialized = true;
        List<T> items = new();
        try
        {
            while (_source.MoveNext())
                items.Add(_source.Current);
        }
        finally
        {
            DisposeSource();
        }

        // Fisher-Yates: O(n) time and O(n) storage, with no sorting or key allocations.
        for (int i = items.Count - 1; i > 0; i--)
        {
            int j = Random.Shared.Next(i + 1);
            (items[i], items[j]) = (items[j], items[i]);
        }
        _items = items;
    }

    private void DisposeSource()
    {
        if (_sourceDisposed)
            return;
        _sourceDisposed = true;
        _source.Dispose();
    }

    public void Dispose()
    {
        DisposeSource();
        _items = null;
    }
}
