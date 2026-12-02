namespace VeloLinq.Structures.Parallel.Abstractions;

public readonly struct ParallelQueryOptions
{
    [Flags]
    private enum OptionFlags : byte
    {
        None = 0,
        Ordered = 1 << 0,
        HasDegreeOfParallelism = 1 << 1,
        HasExecutionMode = 1 << 2,
        HasMergeOptions = 1 << 3
    }

    private readonly OptionFlags _flags;

    public CancellationToken CancellationToken { get; }
    public int? DegreeOfParallelism { get; }
    public ParallelExecutionMode ExecutionMode { get; }
    public ParallelMergeOptions MergeOptions { get; }

    public bool IsOrdered => (_flags & OptionFlags.Ordered) != 0;
    internal bool HasDegreeOfParallelism => (_flags & OptionFlags.HasDegreeOfParallelism) != 0;
    internal bool HasExecutionMode => (_flags & OptionFlags.HasExecutionMode) != 0;
    internal bool HasMergeOptions => (_flags & OptionFlags.HasMergeOptions) != 0;

    internal int EffectiveDegreeOfParallelism => DegreeOfParallelism ?? Environment.ProcessorCount;

    public static ParallelQueryOptions Default => default;

    private ParallelQueryOptions(
        CancellationToken cancellationToken,
        int? degreeOfParallelism,
        ParallelExecutionMode executionMode,
        ParallelMergeOptions mergeOptions,
        OptionFlags flags)
    {
        CancellationToken = cancellationToken;
        DegreeOfParallelism = degreeOfParallelism;
        ExecutionMode = executionMode;
        MergeOptions = mergeOptions;
        _flags = flags;
    }

    internal ParallelQueryOptions WithOrdered(bool ordered)
    {
        OptionFlags nextFlags = ordered
            ? _flags | OptionFlags.Ordered
            : _flags & ~OptionFlags.Ordered;

        return new(CancellationToken, DegreeOfParallelism, ExecutionMode, MergeOptions, nextFlags);
    }

    internal ParallelQueryOptions WithCancellation(CancellationToken cancellationToken)
        => new(cancellationToken, DegreeOfParallelism, ExecutionMode, MergeOptions, _flags);

    internal ParallelQueryOptions WithDegreeOfParallelism(int degreeOfParallelism)
    {
        if (HasDegreeOfParallelism)
            throw new InvalidOperationException("The WithDegreeOfParallelism operator may be used at most once in a query.");

        if (degreeOfParallelism < 1 || degreeOfParallelism > 512)
            throw new ArgumentOutOfRangeException(nameof(degreeOfParallelism), degreeOfParallelism,
                "degreeOfParallelism must be between 1 and 512.");

        return new(CancellationToken, degreeOfParallelism, ExecutionMode, MergeOptions,
            _flags | OptionFlags.HasDegreeOfParallelism);
    }

    internal ParallelQueryOptions WithExecutionMode(ParallelExecutionMode executionMode)
    {
        if (HasExecutionMode)
            throw new InvalidOperationException("The WithExecutionMode operator may be used at most once in a query.");

        if (executionMode is not (ParallelExecutionMode.Default or ParallelExecutionMode.ForceParallelism))
            throw new ArgumentException("The executionMode argument contains an invalid value.", nameof(executionMode));

        return new(CancellationToken, DegreeOfParallelism, executionMode, MergeOptions,
            _flags | OptionFlags.HasExecutionMode);
    }

    internal ParallelQueryOptions WithMergeOptions(ParallelMergeOptions mergeOptions)
    {
        if (HasMergeOptions)
            throw new InvalidOperationException("The WithMergeOptions operator may be used at most once in a query.");

        if (mergeOptions is not (ParallelMergeOptions.Default or ParallelMergeOptions.NotBuffered
            or ParallelMergeOptions.AutoBuffered or ParallelMergeOptions.FullyBuffered))
        {
            throw new ArgumentException("The mergeOptions argument contains an invalid value.", nameof(mergeOptions));
        }

        return new(CancellationToken, DegreeOfParallelism, ExecutionMode, mergeOptions,
            _flags | OptionFlags.HasMergeOptions);
    }
}
