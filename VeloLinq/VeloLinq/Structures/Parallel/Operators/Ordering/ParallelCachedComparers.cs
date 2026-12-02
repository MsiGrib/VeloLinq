using System.Buffers;
using System.Runtime.CompilerServices;
using VeloLinq.Structures.Parallel.Abstractions;

namespace VeloLinq.Structures.Parallel.Operators;

internal sealed class ParallelCachedOrderByComparer<TKey>(
    TKey[] keys,
    IComparer<TKey> comparer,
    bool descending) : IParallelIndexComparer
{
    private TKey[]? _keys = keys;
    private readonly IComparer<TKey> _comparer = comparer;
    private readonly bool _descending = descending;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int Compare(int leftIndex, int rightIndex)
    {
        TKey[] keys = _keys!;
        int result = _comparer.Compare(keys[leftIndex], keys[rightIndex]);
        return _descending ? -result : result;
    }

    public void Dispose()
    {
        TKey[]? keys = _keys;
        if (keys is not null)
        {
            _keys = null;
            ArrayPool<TKey>.Shared.Return(keys, clearArray: RuntimeHelpers.IsReferenceOrContainsReferences<TKey>());
        }
    }
}

internal sealed class ParallelCachedThenByComparer<TKey>(
    IParallelIndexComparer previous,
    TKey[] keys,
    IComparer<TKey> comparer,
    bool descending) : IParallelIndexComparer
{
    private readonly IParallelIndexComparer _previous = previous;
    private TKey[]? _keys = keys;
    private readonly IComparer<TKey> _comparer = comparer;
    private readonly bool _descending = descending;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int Compare(int leftIndex, int rightIndex)
    {
        int prev = _previous.Compare(leftIndex, rightIndex);
        if (prev != 0)
            return prev;

        TKey[] keys = _keys!;
        int result = _comparer.Compare(keys[leftIndex], keys[rightIndex]);
        return _descending ? -result : result;
    }

    public void Dispose()
    {
        TKey[]? keys = _keys;
        if (keys is not null)
        {
            _keys = null;
            ArrayPool<TKey>.Shared.Return(keys, clearArray: RuntimeHelpers.IsReferenceOrContainsReferences<TKey>());
        }

        _previous.Dispose();
    }
}
