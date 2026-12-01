using VeloLinq.Interfaces;

namespace VeloLinq.Benchmark.Shared;

public readonly struct IsDivisibleByThree : IPredicate<int>
{
    public bool Invoke(int value)
        => value % 3 == 0;
}

public readonly struct MultiplyByTwo : ISelector<int, long>
{
    public long Invoke(int value)
        => (long)value * 2;
}

public readonly struct ToLong : ISelector<int, long>
{
    public long Invoke(int value)
        => value;
}
