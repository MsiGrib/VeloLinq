using VeloLinq.Interfaces;
using VeloLinq.Structures.Parallel.Abstractions;
using VeloLinq.Structures.Parallel.Operators;
using VeloLinq.Structures.Parallel.Sources;

namespace VeloLinq.Extensions;

public static partial class VeloParallelExtensions
{
    public static VeloParallelSequence<T, ParallelDistinctSource<T, TSource, TEnumerator>, ParallelArrayEnumerator<T>>
        Distinct<T, TSource, TEnumerator>(
            this VeloParallelSequence<T, TSource, TEnumerator> source)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new ParallelDistinctSource<T, TSource, TEnumerator>(source.Source, null, source.Options), source.Options);

    public static VeloParallelSequence<T, ParallelDistinctSource<T, TSource, TEnumerator>, ParallelArrayEnumerator<T>>
        Distinct<T, TSource, TEnumerator>(
            this VeloParallelSequence<T, TSource, TEnumerator> source,
            IEqualityComparer<T>? comparer)
            where TSource : struct, IVeloParallelSource<T, TEnumerator>
            where TEnumerator : struct, IVeloEnumerator<T>
        => new(new ParallelDistinctSource<T, TSource, TEnumerator>(source.Source, comparer, source.Options), source.Options);

    public static VeloParallelSequence<T,
        ParallelUnionSource<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>,
        ParallelArrayEnumerator<T>>
        Union<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>(
            this VeloParallelSequence<T, TFirstSource, TFirstEnumerator> first,
            VeloParallelSequence<T, TSecondSource, TSecondEnumerator> second)
            where TFirstSource : struct, IVeloParallelSource<T, TFirstEnumerator>
            where TFirstEnumerator : struct, IVeloEnumerator<T>
            where TSecondSource : struct, IVeloParallelSource<T, TSecondEnumerator>
            where TSecondEnumerator : struct, IVeloEnumerator<T>
        => new(new ParallelUnionSource<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>(
            first.Source, second.Source, null, first.Options), first.Options);

    public static VeloParallelSequence<T,
        ParallelUnionSource<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>,
        ParallelArrayEnumerator<T>>
        Union<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>(
            this VeloParallelSequence<T, TFirstSource, TFirstEnumerator> first,
            VeloParallelSequence<T, TSecondSource, TSecondEnumerator> second,
            IEqualityComparer<T>? comparer)
            where TFirstSource : struct, IVeloParallelSource<T, TFirstEnumerator>
            where TFirstEnumerator : struct, IVeloEnumerator<T>
            where TSecondSource : struct, IVeloParallelSource<T, TSecondEnumerator>
            where TSecondEnumerator : struct, IVeloEnumerator<T>
        => new(new ParallelUnionSource<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>(
            first.Source, second.Source, comparer, first.Options), first.Options);

    public static VeloParallelSequence<T,
        ParallelUnionSource<T, TFirstSource, TFirstEnumerator, ParallelEnumerableSource<T>, ParallelEnumerableEnumerator<T>>,
        ParallelArrayEnumerator<T>>
        Union<T, TFirstSource, TFirstEnumerator>(
            this VeloParallelSequence<T, TFirstSource, TFirstEnumerator> first,
            IEnumerable<T> second)
            where TFirstSource : struct, IVeloParallelSource<T, TFirstEnumerator>
            where TFirstEnumerator : struct, IVeloEnumerator<T>
    {
        ArgumentNullException.ThrowIfNull(second);
        return first.Union(second.AsVeloParallel());
    }

    public static VeloParallelSequence<T,
        ParallelUnionSource<T, TFirstSource, TFirstEnumerator, ParallelEnumerableSource<T>, ParallelEnumerableEnumerator<T>>,
        ParallelArrayEnumerator<T>>
        Union<T, TFirstSource, TFirstEnumerator>(
            this VeloParallelSequence<T, TFirstSource, TFirstEnumerator> first,
            IEnumerable<T> second,
            IEqualityComparer<T>? comparer)
            where TFirstSource : struct, IVeloParallelSource<T, TFirstEnumerator>
            where TFirstEnumerator : struct, IVeloEnumerator<T>
    {
        ArgumentNullException.ThrowIfNull(second);
        return first.Union(second.AsVeloParallel(), comparer);
    }

    public static VeloParallelSequence<T,
        ParallelIntersectSource<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>,
        ParallelArrayEnumerator<T>>
        Intersect<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>(
            this VeloParallelSequence<T, TFirstSource, TFirstEnumerator> first,
            VeloParallelSequence<T, TSecondSource, TSecondEnumerator> second)
            where TFirstSource : struct, IVeloParallelSource<T, TFirstEnumerator>
            where TFirstEnumerator : struct, IVeloEnumerator<T>
            where TSecondSource : struct, IVeloParallelSource<T, TSecondEnumerator>
            where TSecondEnumerator : struct, IVeloEnumerator<T>
        => new(new ParallelIntersectSource<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>(
            first.Source, second.Source, null, first.Options), first.Options);

    public static VeloParallelSequence<T,
        ParallelIntersectSource<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>,
        ParallelArrayEnumerator<T>>
        Intersect<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>(
            this VeloParallelSequence<T, TFirstSource, TFirstEnumerator> first,
            VeloParallelSequence<T, TSecondSource, TSecondEnumerator> second,
            IEqualityComparer<T>? comparer)
            where TFirstSource : struct, IVeloParallelSource<T, TFirstEnumerator>
            where TFirstEnumerator : struct, IVeloEnumerator<T>
            where TSecondSource : struct, IVeloParallelSource<T, TSecondEnumerator>
            where TSecondEnumerator : struct, IVeloEnumerator<T>
        => new(new ParallelIntersectSource<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>(
            first.Source, second.Source, comparer, first.Options), first.Options);

    public static VeloParallelSequence<T,
        ParallelIntersectSource<T, TFirstSource, TFirstEnumerator, ParallelEnumerableSource<T>, ParallelEnumerableEnumerator<T>>,
        ParallelArrayEnumerator<T>>
        Intersect<T, TFirstSource, TFirstEnumerator>(
            this VeloParallelSequence<T, TFirstSource, TFirstEnumerator> first,
            IEnumerable<T> second)
            where TFirstSource : struct, IVeloParallelSource<T, TFirstEnumerator>
            where TFirstEnumerator : struct, IVeloEnumerator<T>
    {
        ArgumentNullException.ThrowIfNull(second);
        return first.Intersect(second.AsVeloParallel());
    }

    public static VeloParallelSequence<T,
        ParallelIntersectSource<T, TFirstSource, TFirstEnumerator, ParallelEnumerableSource<T>, ParallelEnumerableEnumerator<T>>,
        ParallelArrayEnumerator<T>>
        Intersect<T, TFirstSource, TFirstEnumerator>(
            this VeloParallelSequence<T, TFirstSource, TFirstEnumerator> first,
            IEnumerable<T> second,
            IEqualityComparer<T>? comparer)
            where TFirstSource : struct, IVeloParallelSource<T, TFirstEnumerator>
            where TFirstEnumerator : struct, IVeloEnumerator<T>
    {
        ArgumentNullException.ThrowIfNull(second);
        return first.Intersect(second.AsVeloParallel(), comparer);
    }

    public static VeloParallelSequence<T,
        ParallelExceptSource<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>,
        ParallelArrayEnumerator<T>>
        Except<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>(
            this VeloParallelSequence<T, TFirstSource, TFirstEnumerator> first,
            VeloParallelSequence<T, TSecondSource, TSecondEnumerator> second)
            where TFirstSource : struct, IVeloParallelSource<T, TFirstEnumerator>
            where TFirstEnumerator : struct, IVeloEnumerator<T>
            where TSecondSource : struct, IVeloParallelSource<T, TSecondEnumerator>
            where TSecondEnumerator : struct, IVeloEnumerator<T>
        => new(new ParallelExceptSource<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>(
            first.Source, second.Source, null, first.Options), first.Options);

    public static VeloParallelSequence<T,
        ParallelExceptSource<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>,
        ParallelArrayEnumerator<T>>
        Except<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>(
            this VeloParallelSequence<T, TFirstSource, TFirstEnumerator> first,
            VeloParallelSequence<T, TSecondSource, TSecondEnumerator> second,
            IEqualityComparer<T>? comparer)
            where TFirstSource : struct, IVeloParallelSource<T, TFirstEnumerator>
            where TFirstEnumerator : struct, IVeloEnumerator<T>
            where TSecondSource : struct, IVeloParallelSource<T, TSecondEnumerator>
            where TSecondEnumerator : struct, IVeloEnumerator<T>
        => new(new ParallelExceptSource<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>(
            first.Source, second.Source, comparer, first.Options), first.Options);

    public static VeloParallelSequence<T,
        ParallelExceptSource<T, TFirstSource, TFirstEnumerator, ParallelEnumerableSource<T>, ParallelEnumerableEnumerator<T>>,
        ParallelArrayEnumerator<T>>
        Except<T, TFirstSource, TFirstEnumerator>(
            this VeloParallelSequence<T, TFirstSource, TFirstEnumerator> first,
            IEnumerable<T> second)
            where TFirstSource : struct, IVeloParallelSource<T, TFirstEnumerator>
            where TFirstEnumerator : struct, IVeloEnumerator<T>
    {
        ArgumentNullException.ThrowIfNull(second);
        return first.Except(second.AsVeloParallel());
    }

    public static VeloParallelSequence<T,
        ParallelExceptSource<T, TFirstSource, TFirstEnumerator, ParallelEnumerableSource<T>, ParallelEnumerableEnumerator<T>>,
        ParallelArrayEnumerator<T>>
        Except<T, TFirstSource, TFirstEnumerator>(
            this VeloParallelSequence<T, TFirstSource, TFirstEnumerator> first,
            IEnumerable<T> second,
            IEqualityComparer<T>? comparer)
            where TFirstSource : struct, IVeloParallelSource<T, TFirstEnumerator>
            where TFirstEnumerator : struct, IVeloEnumerator<T>
    {
        ArgumentNullException.ThrowIfNull(second);
        return first.Except(second.AsVeloParallel(), comparer);
    }
}
