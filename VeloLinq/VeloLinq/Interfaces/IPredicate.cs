namespace VeloLinq.Interfaces;

public interface IPredicate<in T>
{
    bool Invoke(T value);
}
