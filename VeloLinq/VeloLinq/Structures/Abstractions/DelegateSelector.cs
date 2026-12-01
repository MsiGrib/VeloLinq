using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Abstractions;

public readonly struct DelegateSelector<T, TResult> : ISelector<T, TResult>
{
    private readonly Func<T, TResult> _selector;

    public DelegateSelector(Func<T, TResult> selector)
    {
        ArgumentNullException.ThrowIfNull(selector);

        _selector = selector;
    }

    public TResult Invoke(T value)
        => _selector(value);
}
