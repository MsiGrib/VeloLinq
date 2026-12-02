using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Sources;

/// <summary>
/// Enumerates a contiguous range of consecutive integers.
/// </summary>
public struct RangeEnumerator : IVeloEnumerator<int>
{
    private readonly int _start;
    private readonly int _count;
    private int _index;

    /// <inheritdoc />
    public readonly int Current => _start + _index;

    internal RangeEnumerator(int start, int count)
    {
        _start = start;
        _count = count;
        _index = -1;
    }

    /// <inheritdoc />
    public bool MoveNext()
    {
        int next = _index + 1;
        if (next >= _count)
        {
            _index = _count;
            return false;
        }
        _index = next;
        return true;
    }

    /// <inheritdoc />
    public readonly void Dispose() { }
}
