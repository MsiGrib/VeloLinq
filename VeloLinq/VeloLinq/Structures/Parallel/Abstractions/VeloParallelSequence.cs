using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Parallel.Abstractions;

public readonly partial struct VeloParallelSequence<T, TSource, TEnumerator>
    where TSource : struct, IVeloParallelSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;
    private readonly ParallelQueryOptions _options;

    internal TSource Source => _source;

    public ParallelQueryOptions Options => _options;

    public Structures.Abstractions.SequenceInfo Info => _source.Info;

    internal VeloParallelSequence(TSource source, ParallelQueryOptions options)
    {
        _source = source;
        _options = options;
    }

    public TEnumerator GetEnumerator()
    {
        _options.CancellationToken.ThrowIfCancellationRequested();
        return _source.GetEnumerator();
    }
}
