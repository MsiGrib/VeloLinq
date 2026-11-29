using VeloLinq.Interfaces;

namespace VeloLinq;

internal static partial class VeloTerminals
{
    internal static int Count<T, TEnumerator, TPredicate>(ref TEnumerator enumerator, TPredicate predicate)
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
        where TPredicate : IPredicate<T>
    {
        int count = 0;
        try
        {
            while (enumerator.MoveNext())
            {
                if (predicate.Invoke(enumerator.Current))
                    count = checked(count + 1);
            }
        }
        finally
        {
            enumerator.Dispose();
        }
        return count;
    }

    internal static long LongCount<T, TEnumerator>(ref TEnumerator enumerator)
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        long count = 0;
        try
        {
            while (enumerator.MoveNext())
                count = checked(count + 1);
        }
        finally
        {
            enumerator.Dispose();
        }
        return count;
    }

    internal static long LongCount<T, TEnumerator, TPredicate>(ref TEnumerator enumerator, TPredicate predicate)
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
        where TPredicate : IPredicate<T>
    {
        long count = 0;
        try
        {
            while (enumerator.MoveNext())
            {
                if (predicate.Invoke(enumerator.Current))
                    count = checked(count + 1);
            }
        }
        finally
        {
            enumerator.Dispose();
        }
        return count;
    }

    internal static T Single<T, TEnumerator>(ref TEnumerator enumerator)
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        bool found = false;
        T result = default!;
        try
        {
            while (enumerator.MoveNext())
            {
                if (found)
                    throw new InvalidOperationException("Sequence contains more than one element.");
                found = true;
                result = enumerator.Current;
            }
        }
        finally
        {
            enumerator.Dispose();
        }

        if (!found)
            throw new InvalidOperationException("Sequence contains no elements.");
        return result;
    }

    internal static T Single<T, TEnumerator, TPredicate>(ref TEnumerator enumerator, TPredicate predicate)
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
        where TPredicate : IPredicate<T>
    {
        bool found = false;
        T result = default!;
        try
        {
            while (enumerator.MoveNext())
            {
                T current = enumerator.Current;
                if (!predicate.Invoke(current))
                    continue;
                if (found)
                    throw new InvalidOperationException("Sequence contains more than one matching element.");
                found = true;
                result = current;
            }
        }
        finally
        {
            enumerator.Dispose();
        }

        if (!found)
            throw new InvalidOperationException("Sequence contains no matching element.");
        return result;
    }

    internal static T SingleOrDefault<T, TEnumerator>(ref TEnumerator enumerator, T defaultValue = default!)
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        bool found = false;
        T result = defaultValue;
        try
        {
            while (enumerator.MoveNext())
            {
                if (found)
                    throw new InvalidOperationException("Sequence contains more than one element.");
                found = true;
                result = enumerator.Current;
            }
        }
        finally
        {
            enumerator.Dispose();
        }
        return result;
    }

    internal static T SingleOrDefault<T, TEnumerator, TPredicate>(ref TEnumerator enumerator, TPredicate predicate, T defaultValue = default!)
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
        where TPredicate : IPredicate<T>
    {
        bool found = false;
        T result = defaultValue;
        try
        {
            while (enumerator.MoveNext())
            {
                T current = enumerator.Current;
                if (!predicate.Invoke(current))
                    continue;
                if (found)
                    throw new InvalidOperationException("Sequence contains more than one matching element.");
                found = true;
                result = current;
            }
        }
        finally
        {
            enumerator.Dispose();
        }
        return result;
    }

    internal static TAccumulate Aggregate<T, TEnumerator, TAccumulate>(
        ref TEnumerator enumerator,
        TAccumulate seed,
        Func<TAccumulate, T, TAccumulate> accumulator)
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        try
        {
            while (enumerator.MoveNext())
                seed = accumulator(seed, enumerator.Current);
            return seed;
        }
        finally
        {
            enumerator.Dispose();
        }
    }

    internal static TResult Aggregate<T, TEnumerator, TAccumulate, TResult>(
        ref TEnumerator enumerator,
        TAccumulate seed,
        Func<TAccumulate, T, TAccumulate> accumulator,
        Func<TAccumulate, TResult> resultSelector)
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        TAccumulate result = Aggregate<T, TEnumerator, TAccumulate>(ref enumerator, seed, accumulator);
        return resultSelector(result);
    }

    internal static T Aggregate<T, TEnumerator>(ref TEnumerator enumerator, Func<T, T, T> accumulator)
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        try
        {
            if (!enumerator.MoveNext())
                throw new InvalidOperationException("Sequence contains no elements.");

            T result = enumerator.Current;
            while (enumerator.MoveNext())
                result = accumulator(result, enumerator.Current);
            return result;
        }
        finally
        {
            enumerator.Dispose();
        }
    }

    internal static List<T> ToList<T, TEnumerator>(ref TEnumerator enumerator, int? capacity = null)
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        List<T> result = capacity is int count ? new List<T>(count) : new List<T>();
        try
        {
            while (enumerator.MoveNext())
                result.Add(enumerator.Current);
            return result;
        }
        finally
        {
            enumerator.Dispose();
        }
    }

    internal static HashSet<T> ToHashSet<T, TEnumerator>(
        ref TEnumerator enumerator,
        IEqualityComparer<T>? comparer = null,
        int? capacity = null)
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        HashSet<T> result = capacity is int knownCapacity
            ? new HashSet<T>(knownCapacity, comparer)
            : new HashSet<T>(comparer);
        try
        {
            while (enumerator.MoveNext())
                result.Add(enumerator.Current);
            return result;
        }
        finally
        {
            enumerator.Dispose();
        }
    }

    internal static Dictionary<TKey, T> ToDictionary<T, TKey, TEnumerator>(
        ref TEnumerator enumerator,
        Func<T, TKey> keySelector,
        IEqualityComparer<TKey>? comparer,
        int? capacity = null)
        where TKey : notnull
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        Dictionary<TKey, T> result = capacity is int knownCapacity
            ? new Dictionary<TKey, T>(knownCapacity, comparer)
            : new Dictionary<TKey, T>(comparer);
        try
        {
            while (enumerator.MoveNext())
            {
                T item = enumerator.Current;
                result.Add(keySelector(item), item);
            }
            return result;
        }
        finally
        {
            enumerator.Dispose();
        }
    }

    internal static Dictionary<TKey, TElement> ToDictionary<T, TKey, TElement, TEnumerator>(
        ref TEnumerator enumerator,
        Func<T, TKey> keySelector,
        Func<T, TElement> elementSelector,
        IEqualityComparer<TKey>? comparer,
        int? capacity = null)
        where TKey : notnull
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        Dictionary<TKey, TElement> result = capacity is int knownCapacity
            ? new Dictionary<TKey, TElement>(knownCapacity, comparer)
            : new Dictionary<TKey, TElement>(comparer);
        try
        {
            while (enumerator.MoveNext())
            {
                T item = enumerator.Current;
                result.Add(keySelector(item), elementSelector(item));
            }
            return result;
        }
        finally
        {
            enumerator.Dispose();
        }
    }

    internal static bool SequenceEqual<T, TEnumerator>(
        ref TEnumerator first,
        IEnumerable<T> second,
        IEqualityComparer<T>? comparer)
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        ArgumentNullException.ThrowIfNull(second);
        comparer ??= EqualityComparer<T>.Default;
        IEnumerator<T>? secondEnumerator = null;
        try
        {
            secondEnumerator = second.GetEnumerator();
            while (first.MoveNext())
            {
                if (!secondEnumerator.MoveNext() || !comparer.Equals(first.Current, secondEnumerator.Current))
                    return false;
            }
            return !secondEnumerator.MoveNext();
        }
        finally
        {
            first.Dispose();
            secondEnumerator?.Dispose();
        }
    }

    internal static bool SequenceEqual<T, TFirstEnumerator, TSecondEnumerator>(
        ref TFirstEnumerator first,
        ref TSecondEnumerator second,
        IEqualityComparer<T>? comparer)
        where TFirstEnumerator : IVeloEnumerator<T>, allows ref struct
        where TSecondEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        comparer ??= EqualityComparer<T>.Default;
        try
        {
            while (first.MoveNext())
            {
                if (!second.MoveNext() || !comparer.Equals(first.Current, second.Current))
                    return false;
            }
            return !second.MoveNext();
        }
        finally
        {
            first.Dispose();
            second.Dispose();
        }
    }

    internal static TSource? MinBy<TSource, TKey, TEnumerator>(
        ref TEnumerator enumerator,
        Func<TSource, TKey> keySelector,
        IComparer<TKey>? comparer,
        bool maximum)
        where TEnumerator : IVeloEnumerator<TSource>, allows ref struct
    {
        comparer ??= Comparer<TKey>.Default;
        try
        {
            if (!enumerator.MoveNext())
            {
                if (default(TSource) is null)
                    return default;
                throw new InvalidOperationException("Sequence contains no elements.");
            }

            TSource best = enumerator.Current;
            TKey bestKey = keySelector(best);

            // LINQ treats null keys as missing keys for reference and nullable key types.
            // If every key is null, it returns the first source element.
            if (default(TKey) is null)
            {
                if (bestKey is null)
                {
                    TSource firstValue = best;
                    do
                    {
                        if (!enumerator.MoveNext())
                            return firstValue;
                        best = enumerator.Current;
                        bestKey = keySelector(best);
                    }
                    while (bestKey is null);
                }

                while (enumerator.MoveNext())
                {
                    TSource current = enumerator.Current;
                    TKey currentKey = keySelector(current);
                    if (currentKey is null)
                        continue;

                    int comparison = comparer.Compare(currentKey, bestKey);
                    if (maximum ? comparison > 0 : comparison < 0)
                    {
                        best = current;
                        bestKey = currentKey;
                    }
                }
            }
            else
            {
                while (enumerator.MoveNext())
                {
                    TSource current = enumerator.Current;
                    TKey currentKey = keySelector(current);
                    int comparison = comparer.Compare(currentKey, bestKey);
                    if (maximum ? comparison > 0 : comparison < 0)
                    {
                        best = current;
                        bestKey = currentKey;
                    }
                }
            }

            return best;
        }
        finally
        {
            enumerator.Dispose();
        }
    }
}
