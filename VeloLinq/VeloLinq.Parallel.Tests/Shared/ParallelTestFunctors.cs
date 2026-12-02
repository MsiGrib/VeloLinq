using VeloLinq.Interfaces;

namespace VeloLinq.Parallel.Tests.Shared;

public readonly struct IsEvenPredicate : IPredicate<int>
{
    public bool Invoke(int value) => (value & 1) == 0;
}

public readonly struct IsPositivePredicate : IPredicate<int>
{
    public bool Invoke(int value) => value > 0;
}

public readonly struct GreaterThanTenPredicate : IPredicate<int>
{
    public bool Invoke(int value) => value > 10;
}

public readonly struct MultiplyByTwoSelector : ISelector<int, int>
{
    public int Invoke(int value) => value * 2;
}

public readonly struct ToLongSelector : ISelector<int, long>
{
    public long Invoke(int value) => value;
}

public sealed class ReferenceMultiplyByThreeSelector : ISelector<int, int>
{
    public int Invoke(int value) => value * 3;
}
