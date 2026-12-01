using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Abstractions;

public readonly struct VeloSelector<T, TResult, TSelector>(TSelector selector) : ISelector<T, TResult>
    where TSelector : struct, ISelector<T, TResult>
{
    private readonly TSelector _selector = selector;

    public TResult Invoke(T value)
        => _selector.Invoke(value);
}

public static class VeloSelector
{
    public static VeloSelector<T, TResult, TSelector> Create<T, TResult, TSelector>(TSelector selector)
            where TSelector : struct, ISelector<T, TResult>
        => new(selector);
}
