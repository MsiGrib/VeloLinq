using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;
using VeloLinq.Structures.Operators;

namespace VeloLinq.Extensions;

public static partial class VeloExtensions
{
    public static VeloSequence<T, OrderedSource<T, TSource, TEnumerator, OrderByComparer<T, TKey>>,
        OrderedEnumerator<T, TSource, TEnumerator, OrderByComparer<T, TKey>>>
        OrderBy<T, TKey, TSource, TEnumerator>(
            this VeloSequence<T, TSource, TEnumerator> source,
            Func<T, TKey> keySelector,
            IComparer<TKey>? comparer = null)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        var keyComparer = new OrderByComparer<T, TKey>(keySelector, comparer, descending: false);
        var orderedSource = new OrderedSource<T, TSource, TEnumerator, OrderByComparer<T, TKey>>(source.Source, keyComparer);

        return new VeloSequence<
            T,
            OrderedSource<T, TSource, TEnumerator, OrderByComparer<T, TKey>>,
            OrderedEnumerator<T, TSource, TEnumerator, OrderByComparer<T, TKey>>>
        (
            orderedSource
        );
    }

    public static VeloSequence<T, OrderedSource<T, TSource, TEnumerator, OrderByComparer<T, TKey>>,
        OrderedEnumerator<T, TSource, TEnumerator, OrderByComparer<T, TKey>>>
        OrderByDescending<T, TKey, TSource, TEnumerator>(
            this VeloSequence<T, TSource, TEnumerator> source,
            Func<T, TKey> keySelector,
            IComparer<TKey>? comparer = null)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
    {
        var keyComparer = new OrderByComparer<T, TKey>(keySelector, comparer, descending: true);
        var orderedSource = new OrderedSource<T, TSource, TEnumerator, OrderByComparer<T, TKey>>(source.Source, keyComparer);

        return new VeloSequence<
            T,
            OrderedSource<T, TSource, TEnumerator, OrderByComparer<T, TKey>>,
            OrderedEnumerator<T, TSource, TEnumerator, OrderByComparer<T, TKey>>>
        (
            orderedSource
        );
    }

    public static VeloSequence<T,
        OrderedSource<T, TSource, TEnumerator, ThenByComparer<T, TKey, TPreviousComparer>>,
        OrderedEnumerator<T, TSource, TEnumerator, ThenByComparer<T, TKey, TPreviousComparer>>>
        ThenBy<T, TKey, TSource, TEnumerator, TPreviousComparer>(
            this VeloSequence<T,
                OrderedSource<T, TSource, TEnumerator, TPreviousComparer>,
                OrderedEnumerator<T, TSource, TEnumerator, TPreviousComparer>> source,
            Func<T, TKey> keySelector,
            IComparer<TKey>? comparer = null)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPreviousComparer : struct, IOrderedComparer<T>
    {
        var keyComparer = new ThenByComparer<T, TKey, TPreviousComparer>(source.Source.Comparer, keySelector, comparer, descending: false);
        var orderedSource = new OrderedSource<T, TSource, TEnumerator, ThenByComparer<T, TKey, TPreviousComparer>>(source.Source.InnerSource, keyComparer);

        return new VeloSequence<
            T,
            OrderedSource<T, TSource, TEnumerator, ThenByComparer<T, TKey, TPreviousComparer>>,
            OrderedEnumerator<T, TSource, TEnumerator, ThenByComparer<T, TKey, TPreviousComparer>>>
        (
            orderedSource
        );
    }

    public static VeloSequence<T,
        OrderedSource<T, TSource, TEnumerator, ThenByComparer<T, TKey, TPreviousComparer>>,
        OrderedEnumerator<T, TSource, TEnumerator, ThenByComparer<T, TKey, TPreviousComparer>>>
        ThenByDescending<T, TKey, TSource, TEnumerator, TPreviousComparer>(
            this VeloSequence<T,
                OrderedSource<T, TSource, TEnumerator, TPreviousComparer>,
                OrderedEnumerator<T, TSource, TEnumerator, TPreviousComparer>> source,
            Func<T, TKey> keySelector,
            IComparer<TKey>? comparer = null)
        where TSource : struct, IVeloSource<T, TEnumerator>
        where TEnumerator : struct, IVeloEnumerator<T>
        where TPreviousComparer : struct, IOrderedComparer<T>
    {
        var keyComparer = new ThenByComparer<T, TKey, TPreviousComparer>(source.Source.Comparer, keySelector, comparer, descending: true);
        var orderedSource = new OrderedSource<T, TSource, TEnumerator, ThenByComparer<T, TKey, TPreviousComparer>>(source.Source.InnerSource, keyComparer);

        return new VeloSequence<
            T,
            OrderedSource<T, TSource, TEnumerator, ThenByComparer<T, TKey, TPreviousComparer>>,
            OrderedEnumerator<T, TSource, TEnumerator, ThenByComparer<T, TKey, TPreviousComparer>>>
        (
            orderedSource
        );
    }

    public static VeloSequence<T, OrderedSource<T, TSource, TEnumerator, OrderByComparer<T, T>>,
        OrderedEnumerator<T, TSource, TEnumerator, OrderByComparer<T, T>>>
        Order<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, IComparer<T>? comparer = null)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.OrderBy(static item => item, comparer);

    public static VeloSequence<T, OrderedSource<T, TSource, TEnumerator, OrderByComparer<T, T>>,
        OrderedEnumerator<T, TSource, TEnumerator, OrderByComparer<T, T>>>
        OrderDescending<T, TSource, TEnumerator>(this VeloSequence<T, TSource, TEnumerator> source, IComparer<T>? comparer = null)
            where TSource : struct, IVeloSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => source.OrderByDescending(static item => item, comparer);
}
