namespace VeloLinq.Benchmark.Shared;

public static class BenchmarkProfiles
{
    public const string EnvironmentVariableName = "VELO_BENCH_PROFILE";

    private static readonly int[] s_shortSizes = [1_000, 100_000];
    private static readonly int[] s_fullStandardSizes = [100, 1_000, 10_000, 100_000];
    private static readonly int[] s_fullExtendedSizes = [10, 100, 1_000, 10_000, 100_000, 1_000_000];

    public static BenchmarkProfile Current
    {
        get
        {
            string? value = Environment.GetEnvironmentVariable(EnvironmentVariableName);
            return string.Equals(value, "short", StringComparison.OrdinalIgnoreCase)
                ? BenchmarkProfile.Short
                : BenchmarkProfile.Full;
        }
        set
            => Environment.SetEnvironmentVariable(
                EnvironmentVariableName,
                value == BenchmarkProfile.Short ? "short" : "full");
    }

    public static IEnumerable<int> StandardSizes()
        => Current == BenchmarkProfile.Short ? s_shortSizes : s_fullStandardSizes;

    public static IEnumerable<int> ExtendedSizes()
        => Current == BenchmarkProfile.Short ? s_shortSizes : s_fullExtendedSizes;
}
