namespace VeloLinq.Structures.Abstractions;

public readonly struct SequenceInfo
{
    public int? ExactCount { get; }
    public int? UpperBound { get; }
    public bool HasRandomAccess { get; }
    public bool IsKnownEmpty { get; }
    public bool IsSortedAscending { get; }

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
            IsKnownEmpty,
            IsSortedAscending
        );
    }

    internal SequenceInfo AfterSelect()
        => new(
            ExactCount,
            UpperBound ?? ExactCount,
            false,
            IsKnownEmpty,
            false);

    internal SequenceInfo WithSortedAscending()
        => new(
            ExactCount,
            UpperBound,
            HasRandomAccess,
            IsKnownEmpty,
            true);

    internal SequenceInfo AfterSkip(int count)
    {
        int? exact = ExactCount is int exactCount ? Math.Max(0, exactCount - count) : null;
        int? bound = UpperBound is int upperBound ? Math.Max(0, upperBound - count) : exact;

        return new(
            exact,
            bound,
            false,
            IsKnownEmpty || exact == 0 || bound == 0,
            IsSortedAscending);
    }

    internal SequenceInfo AfterTake(int count)
    {
        int? exact = ExactCount is int exactCount ? Math.Min(exactCount, count) : null;
        int? bound = UpperBound is int upperBound ? Math.Min(upperBound, count) : exact;

        return new(
            exact,
            bound,
            false,
            IsKnownEmpty || count == 0 || exact == 0 || bound == 0,
            IsSortedAscending);
    }

}
