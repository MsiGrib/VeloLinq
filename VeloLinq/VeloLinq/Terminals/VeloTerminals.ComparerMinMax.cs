using VeloLinq.Interfaces;

namespace VeloLinq;

internal static partial class VeloTerminals
{
    internal static T? MinWithComparer<T, TEnumerator>(
        ref TEnumerator enumerator,
        IComparer<T>? comparer,
        bool maximum)
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        comparer ??= Comparer<T>.Default;
        bool hasValue = false;
        T? result = default;
        try
        {
            while (enumerator.MoveNext())
            {
                T current = enumerator.Current;

                // Enumerable.Min/Max ignore null values for reference and nullable types.
                if (current is null)
                    continue;

                if (!hasValue)
                {
                    result = current;
                    hasValue = true;
                    continue;
                }

                int comparison = comparer.Compare(current, result!);
                if (maximum ? comparison > 0 : comparison < 0)
                    result = current;
            }

            if (!hasValue && default(T) is not null)
                throw new InvalidOperationException("Sequence contains no elements.");

            return result;
        }
        finally
        {
            enumerator.Dispose();
        }
    }
}
