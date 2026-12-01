using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Abstractions;

public readonly struct ZipDelegateSelector<TFirst, TSecond, TResult>
    : ISelector<(TFirst First, TSecond Second), TResult>
{
    private readonly Func<TFirst, TSecond, TResult> _selector;

    public ZipDelegateSelector(Func<TFirst, TSecond, TResult> selector)
    {
        ArgumentNullException.ThrowIfNull(selector);
        _selector = selector;
    }

    public TResult Invoke((TFirst First, TSecond Second) pair)
        => _selector(pair.First, pair.Second);
}
