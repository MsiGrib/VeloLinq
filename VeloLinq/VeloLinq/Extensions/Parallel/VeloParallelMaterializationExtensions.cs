using VeloLinq.Interfaces;
using VeloLinq.Structures.Parallel.Abstractions;

namespace VeloLinq.Extensions;

public static partial class VeloParallelExtensions
{
    public static T[] ToArray<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => VeloParallelTerminals.ToArray<T, TSource, TEnumerator>(source.Source, source.Options);

    public static List<T> ToList<T, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => VeloParallelTerminals.ToList<T, TSource, TEnumerator>(source.Source, source.Options);

    public static Dictionary<TKey, T> ToDictionary<T, TKey, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, TKey> keySelector)
        where TKey : notnull
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.ToDictionary(keySelector, static item => item, null);

    public static Dictionary<TKey, T> ToDictionary<T, TKey, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, TKey> keySelector,
        IEqualityComparer<TKey>? comparer)
        where TKey : notnull
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.ToDictionary(keySelector, static item => item, comparer);

    public static Dictionary<TKey, TElement> ToDictionary<T, TKey, TElement, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, TKey> keySelector,
        Func<T, TElement> elementSelector)
        where TKey : notnull
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.ToDictionary(keySelector, elementSelector, null);

    public static Dictionary<TKey, TElement> ToDictionary<T, TKey, TElement, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, TKey> keySelector,
        Func<T, TElement> elementSelector,
        IEqualityComparer<TKey>? comparer)
        where TKey : notnull
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => VeloParallelTerminals.ToDictionary<T, TKey, TElement, TSource, TEnumerator>(
            source.Source, source.Options, keySelector, elementSelector, comparer);

    public static ILookup<TKey, T> ToLookup<T, TKey, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, TKey> keySelector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.ToLookup(keySelector, static item => item, null);

    public static ILookup<TKey, T> ToLookup<T, TKey, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, TKey> keySelector,
        IEqualityComparer<TKey>? comparer)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.ToLookup(keySelector, static item => item, comparer);

    public static ILookup<TKey, TElement> ToLookup<T, TKey, TElement, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, TKey> keySelector,
        Func<T, TElement> elementSelector)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => source.ToLookup(keySelector, elementSelector, null);

    public static ILookup<TKey, TElement> ToLookup<T, TKey, TElement, TSource, TEnumerator>(
        this VeloParallelSequence<T, TSource, TEnumerator> source,
        Func<T, TKey> keySelector,
        Func<T, TElement> elementSelector,
        IEqualityComparer<TKey>? comparer)
        where TSource : struct, IVeloParallelSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        => VeloParallelTerminals.ToLookup<T, TKey, TElement, TSource, TEnumerator>(
            source.Source, source.Options, keySelector, elementSelector, comparer);
}
