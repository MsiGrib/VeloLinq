using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Abstractions;

public readonly struct DelegatePredicate<T> : IPredicate<T>
{
    private readonly Func<T, bool> _predicate;

    public DelegatePredicate(Func<T, bool> predicate)
    {
        ArgumentNullException.ThrowIfNull(predicate);

        _predicate = predicate;
    }

    public bool Invoke(T value)
        => _predicate(value);
}
