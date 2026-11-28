using VeloLinq.Interfaces;

namespace VeloLinq.Tests.Shared;

public readonly struct IsEven : IPredicate<int>
{
    public bool Invoke(int value)
        => value % 2 == 0;
}

public readonly struct MultiplyByTwo : ISelector<int, int>
{
    public int Invoke(int value)
        => value * 2;
}

public readonly struct ToStringSelector : ISelector<int, string>
{
    public string Invoke(int value)
        => value.ToString();
}

public sealed class InvocationCounter
{
    public int Count { get; set; }
}

public readonly struct CountingSelector : ISelector<int, int>
{
    private readonly InvocationCounter _counter;

    public CountingSelector(InvocationCounter counter)
        => _counter = counter;

    public int Invoke(int value)
    {
        _counter.Count++;
        return value;
    }
}

public readonly struct CountingPredicate : IPredicate<int>
{
    private readonly InvocationCounter _counter;

    public CountingPredicate(InvocationCounter counter)
        => _counter = counter;

    public bool Invoke(int value)
    {
        _counter.Count++;
        return value > 0;
    }
}

public readonly struct ToLongSelector : ISelector<int, long>
{
    public long Invoke(int value)
        => value;
}
