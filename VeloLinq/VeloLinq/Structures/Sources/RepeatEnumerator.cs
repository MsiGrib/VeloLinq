using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Sources;

/// <summary>
/// Enumerates a single repeated element a specified number of times.
/// </summary>
/// <typeparam name="T">The type of the repeated element.</typeparam>
public struct RepeatEnumerator<T> : IVeloEnumerator<T>
{
    private readonly T _element;
    private readonly int _count;
    private int _index;

    /// <inheritdoc />
    public readonly T Current => _element;

    internal RepeatEnumerator(T element, int count)
    {
        _element = element;
        _count = count;
        _index = 0;
    }

    /// <inheritdoc />
    public bool MoveNext()
    {
        if (_index >= _count)
            return false;
        _index++;
        return true;
    }

    /// <inheritdoc />
    public readonly void Dispose() { }
}
