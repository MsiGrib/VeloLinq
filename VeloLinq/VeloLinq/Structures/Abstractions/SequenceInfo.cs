namespace VeloLinq.Structures.Abstractions;

/// <summary>
/// Describes structural metadata about a sequence (exact count, upper bound, random access, emptiness, and ascending sort order)
/// propagated through VeloLinq pipelines to enable zero-allocation fast paths.
/// </summary>
public readonly struct SequenceInfo
{
    /// <summary>
    /// Gets the exact element count if known without enumerating; otherwise, <see langword="null"/>.
    /// </summary>
    public int? ExactCount { get; }

    /// <summary>
    /// Gets an upper bound on the number of elements if known; otherwise, <see langword="null"/>.
    /// </summary>
    public int? UpperBound { get; }

    /// <summary>
    /// Gets a value indicating whether the underlying source supports O(1) index-based random access.
    /// </summary>
    public bool HasRandomAccess { get; }

    /// <summary>
    /// Gets a value indicating whether the sequence is statically known to be empty.
    /// </summary>
    public bool IsKnownEmpty { get; }

    /// <summary>
    /// Gets a value indicating whether elements are known to be sorted in ascending order.
    /// </summary>
    public bool IsSortedAscending { get; }

    private bool IsEmpty => IsKnownEmpty || ExactCount == 0;

    internal SequenceInfo(
        int? exactCount,
        int? upperBound,
        bool hasRandomAccess,
        bool isKnownEmpty,
        bool isSortedAscending)
    {
        ExactCount = exactCount;
        UpperBound = upperBound;
        HasRandomAccess = hasRandomAccess;
        IsKnownEmpty = isKnownEmpty;
        IsSortedAscending = isSortedAscending;
    }

    internal SequenceInfo AfterWhere()
    {
        int? bound = UpperBound ?? ExactCount;

        return new(
            null,
            bound,
            false,
            IsEmpty,
            IsSortedAscending
        );
    }

    internal SequenceInfo AfterSelect()
        => new(
            ExactCount,
            UpperBound ?? ExactCount,
            false,
            IsEmpty,
            false);

    internal SequenceInfo WithSortedAscending()
        => new(
            ExactCount,
            UpperBound,
            HasRandomAccess,
            IsEmpty,
            true);

    internal SequenceInfo AfterSkip(int count)
    {
        int? exact = ExactCount is int exactCount ? Math.Max(0, exactCount - count) : null;
        int? bound = UpperBound is int upperBound ? Math.Max(0, upperBound - count) : exact;

        return new(
            exact,
            bound,
            false,
            IsEmpty || exact == 0 || bound == 0,
            IsSortedAscending
        );
    }

    internal SequenceInfo AfterTake(int count)
    {
        int? exact = ExactCount is int exactCount ? Math.Min(exactCount, count) : null;
        int? bound = UpperBound is int upperBound ? Math.Min(upperBound, count) : exact;

        return new(
            exact,
            bound,
            false,
            IsEmpty || count == 0 || exact == 0 || bound == 0,
            IsSortedAscending
        );
    }

    internal SequenceInfo AfterAppend()
    {
        int? exact = ExactCount is int count && count < int.MaxValue ? count + 1 : null;
        int? baseBound = UpperBound ?? ExactCount;
        int? bound = baseBound is int upperBound && upperBound < int.MaxValue ? upperBound + 1 : exact;

        return new(exact, bound, false, false, false);
    }

    internal SequenceInfo AfterConcat(SequenceInfo other)
    {
        int? exact = ExactCount is int leftExact && other.ExactCount is int rightExact
            && (long)leftExact + rightExact <= int.MaxValue
            ? leftExact + rightExact
            : null;
        int? leftBound = UpperBound ?? ExactCount;
        int? rightBound = other.UpperBound ?? other.ExactCount;
        int? bound = leftBound is int left && rightBound is int right
            && (long)left + right <= int.MaxValue
            ? left + right
            : exact;
        bool empty = IsEmpty && other.IsEmpty;

        return new(exact, bound, false, empty, false);
    }

    internal SequenceInfo AfterDistinct()
    {
        bool empty = IsEmpty;

        return new(empty ? 0 : null, UpperBound ?? ExactCount, false, empty, IsSortedAscending);
    }

    internal SequenceInfo AfterReverse()
    {
        bool empty = IsEmpty;

        return new(ExactCount, UpperBound ?? ExactCount, false, empty, false);
    }

    internal SequenceInfo AfterDefaultIfEmpty()
    {
        int? exact = ExactCount is int count ? Math.Max(1, count) : IsEmpty ? 1 : null;
        int? bound = UpperBound ?? ExactCount;

        if (bound is int value)
            bound = Math.Max(1, value);
        else if (IsEmpty)
            bound = 1;

        return new(exact, bound, false, false, false);
    }

    internal SequenceInfo AfterWhile()
    {
        bool empty = IsEmpty;

        return new(empty ? 0 : null, UpperBound ?? ExactCount, false, empty, IsSortedAscending);
    }

    internal SequenceInfo AfterZip(SequenceInfo other)
    {
        int? exact = ExactCount is int leftExact && other.ExactCount is int rightExact
            ? Math.Min(leftExact, rightExact)
            : null;
        int? leftBound = UpperBound ?? ExactCount;
        int? rightBound = other.UpperBound ?? other.ExactCount;
        int? bound = leftBound is int left && rightBound is int right
            ? Math.Min(left, right)
            : exact;
        bool empty = IsEmpty || other.IsEmpty || exact == 0;

        return new(exact, bound, false, empty, false);
    }

    internal SequenceInfo AfterChunk(int size)
    {
        static int CeilingDivide(int value, int divisor)
            => value / divisor + (value % divisor == 0 ? 0 : 1);

        int? exact = ExactCount is int count ? CeilingDivide(count, size) : null;
        int? bound = UpperBound is int upperBound
            ? CeilingDivide(upperBound, size)
            : exact;

        return new(exact, bound, false, IsEmpty || exact == 0, false);
    }
}
