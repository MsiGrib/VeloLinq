using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Abstractions;

/// <summary>Adapts an indexed delegate to the value-type selector contract.</summary>
public struct IndexedDelegateSelector<T, TResult> : ISelector<T, TResult>
{
    private readonly Func<T, int, TResult> _selector;
    private int _index;

    public IndexedDelegateSelector(Func<T, int, TResult> selector)
    {
        ArgumentNullException.ThrowIfNull(selector);
        _selector = selector;
        _index = 0;
    }

    public TResult Invoke(T value)
    {
        int index = _index;
        _index = checked(_index + 1);
        return _selector(value, index);
    }
}
