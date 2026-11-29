using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Sources;

/// <summary>Fallback adapter for enumerable sources without a dedicated VeloLinq source.</summary>
public readonly struct EnumerableSource<T> : IVeloSource<T, EnumerableEnumerator<T>>
{
    private readonly IEnumerable<T> _source;

    public SequenceInfo Info
    {
        get
        {
            if (System.Linq.Enumerable.TryGetNonEnumeratedCount(_source, out int count))
                return new SequenceInfo(count, count, false, count == 0, false);
            return new SequenceInfo(null, null, false, false, false);
        }
    }

    internal EnumerableSource(IEnumerable<T> source)
        => _source = source;

    public EnumerableEnumerator<T> GetEnumerator()
        => new(_source.GetEnumerator());

    public int Count()
    {
        if (System.Linq.Enumerable.TryGetNonEnumeratedCount(_source, out int count))
            return count;
        return System.Linq.Enumerable.Count(_source);
    }
}

public struct EnumerableEnumerator<T> : IVeloEnumerator<T>
{
    private IEnumerator<T>? _inner;

    public T Current => _inner!.Current;

    internal EnumerableEnumerator(IEnumerator<T> inner)
        => _inner = inner;

    public bool MoveNext()
        => _inner!.MoveNext();

    public void Dispose()
    {
        _inner?.Dispose();
        _inner = null;
    }
}
