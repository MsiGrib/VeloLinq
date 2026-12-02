using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Parallel.Abstractions;

namespace VeloLinq.Structures.Parallel.Operators;

/// <summary>
/// Represents a parallelizable source that concatenates two parallel sources.
/// </summary>
/// <typeparam name="T">The type of elements in the concatenated sequence.</typeparam>
/// <typeparam name="TFirstSource">The type of the first parallel source.</typeparam>
/// <typeparam name="TFirstEnumerator">The enumerator type of the first parallel source.</typeparam>
/// <typeparam name="TSecondSource">The type of the second parallel source.</typeparam>
/// <typeparam name="TSecondEnumerator">The enumerator type of the second parallel source.</typeparam>
public readonly struct ParallelConcatSource<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>
    : IVeloParallelSource<T, ParallelConcatEnumerator<T, TFirstEnumerator, TSecondEnumerator>>
    where TFirstSource : struct, IVeloParallelSource<T, TFirstEnumerator>
    where TFirstEnumerator : struct, IVeloEnumerator<T>
    where TSecondSource : struct, IVeloParallelSource<T, TSecondEnumerator>
    where TSecondEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TFirstSource _first;
    private readonly TSecondSource _second;
    private readonly ParallelQueryOptions _options;

    /// <inheritdoc />
    public SequenceInfo Info => _first.Info.AfterConcat(_second.Info);
    /// <inheritdoc />
    public bool CanSlice => _first.CanSlice && _second.CanSlice;
    /// <inheritdoc />
    public bool PreservesIndices => _first.PreservesIndices && _second.PreservesIndices;
    /// <inheritdoc />
    public int SliceCount => CanSlice ? checked(_first.SliceCount + _second.SliceCount) : 0;

    internal ParallelConcatSource(TFirstSource first, TSecondSource second, ParallelQueryOptions options)
    {
        _first = first;
        _second = second;
        _options = options;
    }

    /// <inheritdoc />
    public ParallelConcatEnumerator<T, TFirstEnumerator, TSecondEnumerator> GetEnumerator()
        => new(_first.GetEnumerator(), true, _second.GetEnumerator(), true);

    /// <inheritdoc />
    public ParallelConcatEnumerator<T, TFirstEnumerator, TSecondEnumerator> GetSliceEnumerator(int start, int count)
    {
        int firstCount = _first.SliceCount;
        if (start >= firstCount)
            return new(default, false, _second.GetSliceEnumerator(start - firstCount, count), true);

        if (start + count <= firstCount)
            return new(_first.GetSliceEnumerator(start, count), true, default, false);

        int takeFirst = firstCount - start;
        int takeSecond = count - takeFirst;
        return new(
            _first.GetSliceEnumerator(start, takeFirst), true,
            _second.GetSliceEnumerator(0, takeSecond), true);
    }

    /// <inheritdoc />
    public object? CreatePartitionSession(int workerCount, bool ordered)
    {
        T[] firstArr = ParallelSourceHelpers.ToArray<T, TFirstSource, TFirstEnumerator>(_first, _options, forceOrdered: ordered);
        T[] secondArr = ParallelSourceHelpers.ToArray<T, TSecondSource, TSecondEnumerator>(_second, _options, forceOrdered: ordered);
        T[] combined = firstArr.Length + secondArr.Length == 0 ? [] : new T[checked(firstArr.Length + secondArr.Length)];
        if (firstArr.Length > 0)
            Array.Copy(firstArr, 0, combined, 0, firstArr.Length);
        if (secondArr.Length > 0)
            Array.Copy(secondArr, 0, combined, firstArr.Length, secondArr.Length);

        return new MaterializedSliceSession<T>(combined, combined.Length, workerCount);
    }

    /// <inheritdoc />
    public ParallelConcatEnumerator<T, TFirstEnumerator, TSecondEnumerator> GetPartitionEnumerator(int workerId, object? session)
    {
        MaterializedSliceSession<T> slice = (MaterializedSliceSession<T>)session!;
        slice.GetSliceRange(workerId, out int start, out int count);
        return new(slice.Items, start, start + count);
    }

    /// <inheritdoc />
    public int Count()
    {
        if (Info.ExactCount is int exact)
            return exact;

        return checked(_first.Count() + _second.Count());
    }
}
