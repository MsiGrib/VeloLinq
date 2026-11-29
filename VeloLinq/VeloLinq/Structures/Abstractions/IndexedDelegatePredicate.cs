using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Abstractions;

/// <summary>Adapts an indexed delegate to the value-type predicate contract.</summary>
public struct IndexedDelegatePredicate<T> : IPredicate<T>
{
    private readonly Func<T, int, bool> _predicate;
    private int _index;

    public IndexedDelegatePredicate(Func<T, int, bool> predicate)
    {
        ArgumentNullException.ThrowIfNull(predicate);
        _predicate = predicate;
        _index = 0;
    }

    public bool Invoke(T value)
    {
        int index = _index;
        _index = checked(_index + 1);
        return _predicate(value, index);
    }
}
