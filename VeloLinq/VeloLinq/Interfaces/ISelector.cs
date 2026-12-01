namespace VeloLinq.Interfaces;

public interface ISelector<in T, out TResult>
{
    TResult Invoke(T value);
}
