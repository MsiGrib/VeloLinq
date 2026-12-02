using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Parallel.Abstractions;
using VeloLinq.Structures.Parallel.Sources;

namespace VeloLinq.Extensions;

public static partial class VeloParallelExtensions
{
    public static void ForAll<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Action<T> action)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => VeloParallelTerminals.ForAll<T, TSource, TEnumerator>(source.Source, source.Options, action);

    public static int Count<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => VeloParallelTerminals.Count<T, TSource, TEnumerator>(source.Source, source.Options);

    public static int Count<T, TSource, TEnumerator, TPredicate>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        TPredicate predicate)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : struct, IPredicate<T>
        => VeloParallelTerminals.Count<T, TSource, TEnumerator, TPredicate>(source.Source, source.Options, predicate);

    public static int Count<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, bool> predicate)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Count(new DelegatePredicate<T>(predicate));

    public static long LongCount<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => VeloParallelTerminals.LongCount<T, TSource, TEnumerator>(source.Source, source.Options);

    public static long LongCount<T, TSource, TEnumerator, TPredicate>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        TPredicate predicate)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : struct, IPredicate<T>
        => VeloParallelTerminals.LongCount<T, TSource, TEnumerator, TPredicate>(source.Source, source.Options, predicate);

    public static long LongCount<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, bool> predicate)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.LongCount(new DelegatePredicate<T>(predicate));

    public static bool Any<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => VeloParallelTerminals.Any<T, TSource, TEnumerator>(source.Source, source.Options);

    public static bool Any<T, TSource, TEnumerator, TPredicate>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        TPredicate predicate)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : struct, IPredicate<T>
        => VeloParallelTerminals.Any<T, TSource, TEnumerator, TPredicate>(source.Source, source.Options, predicate);

    public static bool Any<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, bool> predicate)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Any(new DelegatePredicate<T>(predicate));

    public static bool All<T, TSource, TEnumerator, TPredicate>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        TPredicate predicate)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : struct, IPredicate<T>
        => VeloParallelTerminals.All<T, TSource, TEnumerator, TPredicate>(source.Source, source.Options, predicate);

    public static bool All<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, bool> predicate)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.All(new DelegatePredicate<T>(predicate));

    public static bool Contains<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        T value)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => VeloParallelTerminals.Contains<T, TSource, TEnumerator>(source.Source, source.Options, value, null);

    public static bool Contains<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        T value,
        IEqualityComparer<T>? comparer)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => VeloParallelTerminals.Contains<T, TSource, TEnumerator>(source.Source, source.Options, value, comparer);

    public static T First<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => VeloParallelTerminals.First<T, TSource, TEnumerator>(source.Source, source.Options);

    public static T First<T, TSource, TEnumerator, TPredicate>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        TPredicate predicate)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : struct, IPredicate<T>
        => VeloParallelTerminals.First<T, TSource, TEnumerator, TPredicate>(source.Source, source.Options, predicate);

    public static T First<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, bool> predicate)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.First(new DelegatePredicate<T>(predicate));

    public static T? FirstOrDefault<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => VeloParallelTerminals.FirstOrDefault<T, TSource, TEnumerator>(source.Source, source.Options);

    public static T? FirstOrDefault<T, TSource, TEnumerator, TPredicate>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        TPredicate predicate)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : struct, IPredicate<T>
        => VeloParallelTerminals.FirstOrDefault<T, TSource, TEnumerator, TPredicate>(source.Source, source.Options, predicate);

    public static T? FirstOrDefault<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, bool> predicate)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.FirstOrDefault(new DelegatePredicate<T>(predicate));

    public static T Last<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => VeloParallelTerminals.Last<T, TSource, TEnumerator>(source.Source, source.Options);

    public static T Last<T, TSource, TEnumerator, TPredicate>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        TPredicate predicate)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : struct, IPredicate<T>
        => VeloParallelTerminals.Last<T, TSource, TEnumerator, TPredicate>(source.Source, source.Options, predicate);

    public static T Last<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, bool> predicate)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Last(new DelegatePredicate<T>(predicate));

    public static T? LastOrDefault<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => VeloParallelTerminals.LastOrDefault<T, TSource, TEnumerator>(source.Source, source.Options);

    public static T? LastOrDefault<T, TSource, TEnumerator, TPredicate>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        TPredicate predicate)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : struct, IPredicate<T>
        => VeloParallelTerminals.LastOrDefault<T, TSource, TEnumerator, TPredicate>(source.Source, source.Options, predicate);

    public static T? LastOrDefault<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, bool> predicate)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.LastOrDefault(new DelegatePredicate<T>(predicate));

    public static T Single<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => VeloParallelTerminals.Single<T, TSource, TEnumerator>(source.Source, source.Options);

    public static T Single<T, TSource, TEnumerator, TPredicate>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        TPredicate predicate)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : struct, IPredicate<T>
        => VeloParallelTerminals.Single<T, TSource, TEnumerator, TPredicate>(source.Source, source.Options, predicate);

    public static T Single<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, bool> predicate)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.Single(new DelegatePredicate<T>(predicate));

    public static T? SingleOrDefault<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => VeloParallelTerminals.SingleOrDefault<T, TSource, TEnumerator>(source.Source, source.Options);

    public static T? SingleOrDefault<T, TSource, TEnumerator, TPredicate>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        TPredicate predicate)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPredicate : struct, IPredicate<T>
        => VeloParallelTerminals.SingleOrDefault<T, TSource, TEnumerator, TPredicate>(source.Source, source.Options, predicate);

    public static T? SingleOrDefault<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, bool> predicate)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.SingleOrDefault(new DelegatePredicate<T>(predicate));

    public static T ElementAt<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        int index)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => VeloParallelTerminals.ElementAt<T, TSource, TEnumerator>(source.Source, source.Options, index);

    public static T? ElementAtOrDefault<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        int index)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => VeloParallelTerminals.ElementAtOrDefault<T, TSource, TEnumerator>(source.Source, source.Options, index);

    public static bool SequenceEqual<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>(
        this VeloParallelSequence<T, TFirstSource, TFirstEnumerator> first,
        VeloParallelSequence<T, TSecondSource, TSecondEnumerator> second)
        where TFirstSource : struct, IVeloParallelSource<T, TFirstEnumerator>
        where TFirstEnumerator : struct, IVeloEnumerator<T>
        where TSecondSource : struct, IVeloParallelSource<T, TSecondEnumerator>
        where TSecondEnumerator : struct, IVeloEnumerator<T>
        => VeloParallelTerminals.SequenceEqual<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>(
            first.Source, first.Options, second.Source, second.Options, null);

    public static bool SequenceEqual<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>(
        this VeloParallelSequence<T, TFirstSource, TFirstEnumerator> first,
        VeloParallelSequence<T, TSecondSource, TSecondEnumerator> second,
        IEqualityComparer<T>? comparer)
        where TFirstSource : struct, IVeloParallelSource<T, TFirstEnumerator>
        where TFirstEnumerator : struct, IVeloEnumerator<T>
        where TSecondSource : struct, IVeloParallelSource<T, TSecondEnumerator>
        where TSecondEnumerator : struct, IVeloEnumerator<T>
        => VeloParallelTerminals.SequenceEqual<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>(
            first.Source, first.Options, second.Source, second.Options, comparer);

    public static bool SequenceEqual<T, TFirstSource, TFirstEnumerator>(
        this VeloParallelSequence<T, TFirstSource, TFirstEnumerator> first,
        IEnumerable<T> second)
        where TFirstSource : struct, IVeloParallelSource<T, TFirstEnumerator>
        where TFirstEnumerator : struct, IVeloEnumerator<T>
    {
        ArgumentNullException.ThrowIfNull(second);
        return first.SequenceEqual(second.AsVeloParallel(), null);
    }

    public static bool SequenceEqual<T, TFirstSource, TFirstEnumerator>(
        this VeloParallelSequence<T, TFirstSource, TFirstEnumerator> first,
        IEnumerable<T> second,
        IEqualityComparer<T>? comparer)
        where TFirstSource : struct, IVeloParallelSource<T, TFirstEnumerator>
        where TFirstEnumerator : struct, IVeloEnumerator<T>
    {
        ArgumentNullException.ThrowIfNull(second);
        return first.SequenceEqual(second.AsVeloParallel(), comparer);
    }

    public static T Aggregate<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, T, T> func)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => VeloParallelTerminals.Aggregate<T, TSource, TEnumerator>(source.Source, source.Options, func);

    public static TAccumulate Aggregate<T, TAccumulate, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        TAccumulate seed,
        Func<TAccumulate, T, TAccumulate> func)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => VeloParallelTerminals.Aggregate<T, TAccumulate, TSource, TEnumerator>(source.Source, source.Options, seed, func);

    public static TResult Aggregate<T, TAccumulate, TResult, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        TAccumulate seed,
        Func<TAccumulate, T, TAccumulate> func,
        Func<TAccumulate, TResult> resultSelector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => VeloParallelTerminals.Aggregate<T, TAccumulate, TResult, TSource, TEnumerator>(
            source.Source, source.Options, seed, func, resultSelector);

    public static TResult Aggregate<T, TAccumulate, TResult, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        TAccumulate seed,
        Func<TAccumulate, T, TAccumulate> updateAccumulatorFunc,
        Func<TAccumulate, TAccumulate, TAccumulate> combineAccumulatorsFunc,
        Func<TAccumulate, TResult> resultSelector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => VeloParallelTerminals.Aggregate<T, TAccumulate, TResult, TSource, TEnumerator>(
            source.Source, source.Options, seed, updateAccumulatorFunc, combineAccumulatorsFunc, resultSelector);

    public static TResult Aggregate<T, TAccumulate, TResult, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<TAccumulate> seedFactory,
        Func<TAccumulate, T, TAccumulate> updateAccumulatorFunc,
        Func<TAccumulate, TAccumulate, TAccumulate> combineAccumulatorsFunc,
        Func<TAccumulate, TResult> resultSelector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => VeloParallelTerminals.Aggregate<T, TAccumulate, TResult, TSource, TEnumerator>(
            source.Source, source.Options, seedFactory, updateAccumulatorFunc, combineAccumulatorsFunc, resultSelector);
}
