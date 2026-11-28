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
}