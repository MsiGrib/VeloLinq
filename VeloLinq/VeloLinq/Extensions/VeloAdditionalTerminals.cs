using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Extensions;

public static partial class VeloExtensions
{
    public static int Count<T, TSource, TEnumerator, TPredicate>(
        this VeloSequence<T, TSource, TEnumerator> source,
        TPredicate predicate)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : IPredicate<T>
    {
        TEnumerator enumerator = source.GetEnumerator();
        return VeloTerminals.Count<T, TEnumerator, TPredicate>(ref enumerator, predicate);
    }

    public static int Count<T, TSource, TEnumerator>(
        this VeloSequence<T, TSource, TEnumerator> source,
        Func<T, bool> predicate)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Count(new DelegatePredicate<T>(predicate));

    public static long LongCount<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        if (source.Info.ExactCount is int exact)
            return exact;
        if (source.Info.IsKnownEmpty)
            return 0L;
        TEnumerator enumerator = source.GetEnumerator();
        return VeloTerminals.LongCount<T, TEnumerator>(ref enumerator);
    }

    public static long LongCount<T, TSource, TEnumerator, TPredicate>(
        this VeloSequence<T, TSource, TEnumerator> source,
        TPredicate predicate)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : IPredicate<T>
    {
        TEnumerator enumerator = source.GetEnumerator();
        return VeloTerminals.LongCount<T, TEnumerator, TPredicate>(ref enumerator, predicate);
    }

    public static long LongCount<T, TSource, TEnumerator>(
        this VeloSequence<T, TSource, TEnumerator> source,
        Func<T, bool> predicate)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.LongCount(new DelegatePredicate<T>(predicate));

    public static bool TryGetNonEnumeratedCount<T, TSource, TEnumerator>(
        this VeloSequence<T, TSource, TEnumerator> source,
        out int count)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        SequenceInfo info = source.Info;
        if (info.ExactCount is int exact)
        {
            count = exact;
            return true;
        }
        if (info.IsKnownEmpty)
        {
            count = 0;
            return true;
        }
        count = 0;
        return false;
    }

    public static T Single<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        TEnumerator enumerator = source.GetEnumerator();
        return VeloTerminals.Single<T, TEnumerator>(ref enumerator);
    }

    public static T Single<T, TSource, TEnumerator, TPredicate>(
        this VeloSequence<T, TSource, TEnumerator> source,
        TPredicate predicate)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : IPredicate<T>
    {
        TEnumerator enumerator = source.GetEnumerator();
        return VeloTerminals.Single<T, TEnumerator, TPredicate>(ref enumerator, predicate);
    }

    public static T Single<T, TSource, TEnumerator>(
        this VeloSequence<T, TSource, TEnumerator> source,
        Func<T, bool> predicate)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Single(new DelegatePredicate<T>(predicate));

    public static T SingleOrDefault<T, TSource, TEnumerator>(
        this VeloSequence<T, TSource, TEnumerator> source,
        T defaultValue = default!)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        TEnumerator enumerator = source.GetEnumerator();
        return VeloTerminals.SingleOrDefault<T, TEnumerator>(ref enumerator, defaultValue);
    }

    public static T SingleOrDefault<T, TSource, TEnumerator, TPredicate>(
        this VeloSequence<T, TSource, TEnumerator> source,
        TPredicate predicate,
        T defaultValue = default!)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : IPredicate<T>
    {
        TEnumerator enumerator = source.GetEnumerator();
        return VeloTerminals.SingleOrDefault<T, TEnumerator, TPredicate>(ref enumerator, predicate, defaultValue);
    }

    public static T SingleOrDefault<T, TSource, TEnumerator>(
        this VeloSequence<T, TSource, TEnumerator> source,
        Func<T, bool> predicate,
        T defaultValue = default!)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.SingleOrDefault(new DelegatePredicate<T>(predicate), defaultValue);

    public static T Aggregate<T, TSource, TEnumerator>(
        this VeloSequence<T, TSource, TEnumerator> source,
        Func<T, T, T> accumulator)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        ArgumentNullException.ThrowIfNull(accumulator);
        TEnumerator enumerator = source.GetEnumerator();
        return VeloTerminals.Aggregate<T, TEnumerator>(ref enumerator, accumulator);
    }

    public static TAccumulate Aggregate<T, TSource, TEnumerator, TAccumulate>(
        this VeloSequence<T, TSource, TEnumerator> source,
        TAccumulate seed,
        Func<TAccumulate, T, TAccumulate> accumulator)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        ArgumentNullException.ThrowIfNull(accumulator);
        TEnumerator enumerator = source.GetEnumerator();
        return VeloTerminals.Aggregate<T, TEnumerator, TAccumulate>(ref enumerator, seed, accumulator);
    }

    public static TResult Aggregate<T, TSource, TEnumerator, TAccumulate, TResult>(
        this VeloSequence<T, TSource, TEnumerator> source,
        TAccumulate seed,
        Func<TAccumulate, T, TAccumulate> accumulator,
        Func<TAccumulate, TResult> resultSelector)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        ArgumentNullException.ThrowIfNull(accumulator);
        ArgumentNullException.ThrowIfNull(resultSelector);
        TEnumerator enumerator = source.GetEnumerator();
        return VeloTerminals.Aggregate<T, TEnumerator, TAccumulate, TResult>(ref enumerator, seed, accumulator, resultSelector);
    }

    public static List<T> ToList<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        TEnumerator enumerator = source.GetEnumerator();
        return VeloTerminals.ToList<T, TEnumerator>(ref enumerator, source.Info.ExactCount);
    }

    public static HashSet<T> ToHashSet<T, TSource, TEnumerator>(
        this VeloSequence<T, TSource, TEnumerator> source,
        IEqualityComparer<T>? comparer = null)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        TEnumerator enumerator = source.GetEnumerator();
        return VeloTerminals.ToHashSet<T, TEnumerator>(ref enumerator, comparer, source.Info.ExactCount);
    }

    public static Dictionary<TKey, T> ToDictionary<T, TKey, TSource, TEnumerator>(
        this VeloSequence<T, TSource, TEnumerator> source,
        Func<T, TKey> keySelector,
        IEqualityComparer<TKey>? comparer = null)
        where TKey : notnull
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        ArgumentNullException.ThrowIfNull(keySelector);
        TEnumerator enumerator = source.GetEnumerator();
        return VeloTerminals.ToDictionary<T, TKey, TEnumerator>(ref enumerator, keySelector, comparer, source.Info.ExactCount);
    }

    public static Dictionary<TKey, TElement> ToDictionary<T, TKey, TElement, TSource, TEnumerator>(
        this VeloSequence<T, TSource, TEnumerator> source,
        Func<T, TKey> keySelector,
        Func<T, TElement> elementSelector,
        IEqualityComparer<TKey>? comparer = null)
        where TKey : notnull
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        ArgumentNullException.ThrowIfNull(keySelector);
        ArgumentNullException.ThrowIfNull(elementSelector);
        TEnumerator enumerator = source.GetEnumerator();
        return VeloTerminals.ToDictionary<T, TKey, TElement, TEnumerator>(ref enumerator, keySelector, elementSelector, comparer, source.Info.ExactCount);
    }

    public static bool SequenceEqual<T, TSource, TEnumerator>(
        this VeloSequence<T, TSource, TEnumerator> source,
        IEnumerable<T> second,
        IEqualityComparer<T>? comparer = null)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        ArgumentNullException.ThrowIfNull(second);
        if (source.Info.ExactCount is int firstCount && System.Linq.Enumerable.TryGetNonEnumeratedCount(second, out int secondCount)
            && firstCount != secondCount)
            return false;

        TEnumerator enumerator = source.GetEnumerator();
        return VeloTerminals.SequenceEqual<T, TEnumerator>(ref enumerator, second, comparer);
    }

    public static bool SequenceEqual<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>(
        this VeloSequence<T, TFirstSource, TFirstEnumerator> first,
        VeloSequence<T, TSecondSource, TSecondEnumerator> second,
        IEqualityComparer<T>? comparer = null)
        where TFirstSource : struct, IVeloSource<T, TFirstEnumerator>
        where TFirstEnumerator : struct, IVeloEnumerator<T>
        where TSecondSource : struct, IVeloSource<T, TSecondEnumerator>
        where TSecondEnumerator : struct, IVeloEnumerator<T>
    {
        if (first.Info.ExactCount is int firstCount && second.Info.ExactCount is int secondCount && firstCount != secondCount)
            return false;

        TFirstEnumerator firstEnumerator = first.GetEnumerator();
        TSecondEnumerator secondEnumerator;
        try
        {
            secondEnumerator = second.GetEnumerator();
        }
        catch
        {
            firstEnumerator.Dispose();
            throw;
        }

        return VeloTerminals.SequenceEqual<T, TFirstEnumerator, TSecondEnumerator>(ref firstEnumerator, ref secondEnumerator, comparer);
    }

    public static bool Contains<T, TSource, TEnumerator>(
        this VeloSequence<T, TSource, TEnumerator> source,
        T value,
        IEqualityComparer<T>? comparer)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        comparer ??= EqualityComparer<T>.Default;
        TEnumerator enumerator = source.GetEnumerator();
        try
        {
            while (enumerator.MoveNext())
            {
                if (comparer.Equals(enumerator.Current, value))
                    return true;
            }
            return false;
        }
        finally
        {
            enumerator.Dispose();
        }
    }

    public static TSource? MinBy<TSource, TKey, TSourceType, TEnumerator>(
        this VeloSequence<TSource, TSourceType, TEnumerator> source,
        Func<TSource, TKey> keySelector,
        IComparer<TKey>? comparer = null)
        where TSourceType : struct, IVeloSource<TSource, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<TSource>
    {
        ArgumentNullException.ThrowIfNull(keySelector);
        TEnumerator enumerator = source.GetEnumerator();
        return VeloTerminals.MinBy<TSource, TKey, TEnumerator>(ref enumerator, keySelector, comparer, maximum: false);
    }

    public static TSource? MaxBy<TSource, TKey, TSourceType, TEnumerator>(
        this VeloSequence<TSource, TSourceType, TEnumerator> source,
        Func<TSource, TKey> keySelector,
        IComparer<TKey>? comparer = null)
        where TSourceType : struct, IVeloSource<TSource, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<TSource>
    {
        ArgumentNullException.ThrowIfNull(keySelector);
        TEnumerator enumerator = source.GetEnumerator();
        return VeloTerminals.MinBy<TSource, TKey, TEnumerator>(ref enumerator, keySelector, comparer, maximum: true);
    }

    // ReadOnlySpan-backed sequences use the same terminal kernels without boxing their ref-struct enumerators.
    public static long LongCount<T, TSource, TEnumerator>(this VeloSpanSequence<T, TSource, TEnumerator> source)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        if (source.Info.ExactCount is int exact)
            return exact;
        if (source.Info.IsKnownEmpty)
            return 0L;
        TEnumerator enumerator = source.GetEnumerator();
        return VeloTerminals.LongCount<T, TEnumerator>(ref enumerator);
    }

    public static T Single<T, TSource, TEnumerator>(this VeloSpanSequence<T, TSource, TEnumerator> source)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        TEnumerator enumerator = source.GetEnumerator();
        return VeloTerminals.Single<T, TEnumerator>(ref enumerator);
    }

    public static T SingleOrDefault<T, TSource, TEnumerator>(
        this VeloSpanSequence<T, TSource, TEnumerator> source,
        T defaultValue = default!)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        TEnumerator enumerator = source.GetEnumerator();
        return VeloTerminals.SingleOrDefault<T, TEnumerator>(ref enumerator, defaultValue);
    }

    public static TAccumulate Aggregate<T, TSource, TEnumerator, TAccumulate>(
        this VeloSpanSequence<T, TSource, TEnumerator> source,
        TAccumulate seed,
        Func<TAccumulate, T, TAccumulate> accumulator)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        ArgumentNullException.ThrowIfNull(accumulator);
        TEnumerator enumerator = source.GetEnumerator();
        return VeloTerminals.Aggregate<T, TEnumerator, TAccumulate>(ref enumerator, seed, accumulator);
    }

    public static List<T> ToList<T, TSource, TEnumerator>(this VeloSpanSequence<T, TSource, TEnumerator> source)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        TEnumerator enumerator = source.GetEnumerator();
        return VeloTerminals.ToList<T, TEnumerator>(ref enumerator, source.Info.ExactCount);
    }
    public static int Count<T, TSource, TEnumerator, TPredicate>(
        this VeloSpanSequence<T, TSource, TEnumerator> source,
        TPredicate predicate)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
        where TPredicate : IPredicate<T>
    {
        TEnumerator enumerator = source.GetEnumerator();
        return VeloTerminals.Count<T, TEnumerator, TPredicate>(ref enumerator, predicate);
    }

    public static int Count<T, TSource, TEnumerator>(
        this VeloSpanSequence<T, TSource, TEnumerator> source,
        Func<T, bool> predicate)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
        => source.Count(new DelegatePredicate<T>(predicate));

    public static long LongCount<T, TSource, TEnumerator, TPredicate>(
        this VeloSpanSequence<T, TSource, TEnumerator> source,
        TPredicate predicate)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
        where TPredicate : IPredicate<T>
    {
        TEnumerator enumerator = source.GetEnumerator();
        return VeloTerminals.LongCount<T, TEnumerator, TPredicate>(ref enumerator, predicate);
    }

    public static long LongCount<T, TSource, TEnumerator>(
        this VeloSpanSequence<T, TSource, TEnumerator> source,
        Func<T, bool> predicate)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
        => source.LongCount(new DelegatePredicate<T>(predicate));

    public static bool TryGetNonEnumeratedCount<T, TSource, TEnumerator>(
        this VeloSpanSequence<T, TSource, TEnumerator> source,
        out int count)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        SequenceInfo info = source.Info;
        if (info.ExactCount is int exact)
        {
            count = exact;
            return true;
        }
        if (info.IsKnownEmpty)
        {
            count = 0;
            return true;
        }
        count = 0;
        return false;
    }

    public static T Single<T, TSource, TEnumerator, TPredicate>(
        this VeloSpanSequence<T, TSource, TEnumerator> source,
        TPredicate predicate)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
        where TPredicate : IPredicate<T>
    {
        TEnumerator enumerator = source.GetEnumerator();
        return VeloTerminals.Single<T, TEnumerator, TPredicate>(ref enumerator, predicate);
    }

    public static T Single<T, TSource, TEnumerator>(
        this VeloSpanSequence<T, TSource, TEnumerator> source,
        Func<T, bool> predicate)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
        => source.Single(new DelegatePredicate<T>(predicate));

    public static T SingleOrDefault<T, TSource, TEnumerator, TPredicate>(
        this VeloSpanSequence<T, TSource, TEnumerator> source,
        TPredicate predicate,
        T defaultValue = default!)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
        where TPredicate : IPredicate<T>
    {
        TEnumerator enumerator = source.GetEnumerator();
        return VeloTerminals.SingleOrDefault<T, TEnumerator, TPredicate>(ref enumerator, predicate, defaultValue);
    }

    public static T SingleOrDefault<T, TSource, TEnumerator>(
        this VeloSpanSequence<T, TSource, TEnumerator> source,
        Func<T, bool> predicate,
        T defaultValue = default!)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
        => source.SingleOrDefault(new DelegatePredicate<T>(predicate), defaultValue);

    public static T Aggregate<T, TSource, TEnumerator>(
        this VeloSpanSequence<T, TSource, TEnumerator> source,
        Func<T, T, T> accumulator)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        ArgumentNullException.ThrowIfNull(accumulator);
        TEnumerator enumerator = source.GetEnumerator();
        return VeloTerminals.Aggregate<T, TEnumerator>(ref enumerator, accumulator);
    }

    public static TResult Aggregate<T, TSource, TEnumerator, TAccumulate, TResult>(
        this VeloSpanSequence<T, TSource, TEnumerator> source,
        TAccumulate seed,
        Func<TAccumulate, T, TAccumulate> accumulator,
        Func<TAccumulate, TResult> resultSelector)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        ArgumentNullException.ThrowIfNull(accumulator);
        ArgumentNullException.ThrowIfNull(resultSelector);
        TEnumerator enumerator = source.GetEnumerator();
        return VeloTerminals.Aggregate<T, TEnumerator, TAccumulate, TResult>(ref enumerator, seed, accumulator, resultSelector);
    }

    public static HashSet<T> ToHashSet<T, TSource, TEnumerator>(
        this VeloSpanSequence<T, TSource, TEnumerator> source,
        IEqualityComparer<T>? comparer = null)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        TEnumerator enumerator = source.GetEnumerator();
        return VeloTerminals.ToHashSet<T, TEnumerator>(ref enumerator, comparer, source.Info.ExactCount);
    }

    public static Dictionary<TKey, T> ToDictionary<T, TKey, TSource, TEnumerator>(
        this VeloSpanSequence<T, TSource, TEnumerator> source,
        Func<T, TKey> keySelector,
        IEqualityComparer<TKey>? comparer = null)
        where TKey : notnull
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        ArgumentNullException.ThrowIfNull(keySelector);
        TEnumerator enumerator = source.GetEnumerator();
        return VeloTerminals.ToDictionary<T, TKey, TEnumerator>(ref enumerator, keySelector, comparer, source.Info.ExactCount);
    }

    public static Dictionary<TKey, TElement> ToDictionary<T, TKey, TElement, TSource, TEnumerator>(
        this VeloSpanSequence<T, TSource, TEnumerator> source,
        Func<T, TKey> keySelector,
        Func<T, TElement> elementSelector,
        IEqualityComparer<TKey>? comparer = null)
        where TKey : notnull
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        ArgumentNullException.ThrowIfNull(keySelector);
        ArgumentNullException.ThrowIfNull(elementSelector);
        TEnumerator enumerator = source.GetEnumerator();
        return VeloTerminals.ToDictionary<T, TKey, TElement, TEnumerator>(ref enumerator, keySelector, elementSelector, comparer, source.Info.ExactCount);
    }

    public static bool SequenceEqual<T, TSource, TEnumerator>(
        this VeloSpanSequence<T, TSource, TEnumerator> source,
        IEnumerable<T> second,
        IEqualityComparer<T>? comparer = null)
        where TSource : IVeloSource<T, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<T>, allows ref struct
    {
        ArgumentNullException.ThrowIfNull(second);
        if (source.Info.ExactCount is int firstCount && System.Linq.Enumerable.TryGetNonEnumeratedCount(second, out int secondCount) && firstCount != secondCount)
            return false;
        TEnumerator enumerator = source.GetEnumerator();
        return VeloTerminals.SequenceEqual<T, TEnumerator>(ref enumerator, second, comparer);
    }

    public static TSource? MinBy<TSource, TKey, TSourceType, TEnumerator>(
        this VeloSpanSequence<TSource, TSourceType, TEnumerator> source,
        Func<TSource, TKey> keySelector,
        IComparer<TKey>? comparer = null)
        where TSourceType : IVeloSource<TSource, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<TSource>, allows ref struct
    {
        ArgumentNullException.ThrowIfNull(keySelector);
        TEnumerator enumerator = source.GetEnumerator();
        return VeloTerminals.MinBy<TSource, TKey, TEnumerator>(ref enumerator, keySelector, comparer, maximum: false);
    }

    public static TSource? MaxBy<TSource, TKey, TSourceType, TEnumerator>(
        this VeloSpanSequence<TSource, TSourceType, TEnumerator> source,
        Func<TSource, TKey> keySelector,
        IComparer<TKey>? comparer = null)
        where TSourceType : IVeloSource<TSource, TEnumerator>, allows ref struct
        where TEnumerator : IVeloEnumerator<TSource>, allows ref struct
    {
        ArgumentNullException.ThrowIfNull(keySelector);
        TEnumerator enumerator = source.GetEnumerator();
        return VeloTerminals.MinBy<TSource, TKey, TEnumerator>(ref enumerator, keySelector, comparer, maximum: true);
    }

}
