using VeloLinq.Structures.Parallel.Abstractions;
using VeloLinq.Structures.Parallel.Sources;

namespace VeloLinq.Extensions;

public static class VeloParallel
{
    public static VeloParallelSequence<int, ParallelRangeSource, ParallelRangeEnumerator> Range(int start, int count)
        => new(new ParallelRangeSource(start, count), ParallelQueryOptions.Default);

    public static VeloParallelSequence<TResult, ParallelRepeatSource<TResult>, ParallelRepeatEnumerator<TResult>> Repeat<TResult>(
        TResult element,
        int count)
        => new(new ParallelRepeatSource<TResult>(element, count), ParallelQueryOptions.Default);

    public static VeloParallelSequence<TResult, ParallelArraySource<TResult>, ParallelArrayEnumerator<TResult>> Empty<TResult>()
        => new(new ParallelArraySource<TResult>([]), ParallelQueryOptions.Default);
}
