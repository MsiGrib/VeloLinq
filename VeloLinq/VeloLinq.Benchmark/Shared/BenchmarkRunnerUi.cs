using System.Reflection;
using System.Runtime.InteropServices;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;
using VeloLinq.Benchmark.Benchmarks.Pipelines;

namespace VeloLinq.Benchmark.Shared;

internal static class BenchmarkRunnerUi
{
    internal static int Run(string[] args)
    {
        if (HasFlag(args, "--help", "-h", "-?"))
        {
            PrintUsage();
            return 0;
        }

        BenchmarkProfile? explicitProfile = TryParseProfileFlag(args, out string[] cleanedArgs);
        bool hasFilterArg = HasOption(cleanedArgs, "--filter", "-f");
        bool hasJobArg = HasOption(cleanedArgs, "--job", "-j");

        if (explicitProfile is null || !hasFilterArg)
        {
            PrintBanner();
        }

        BenchmarkProfile profile = explicitProfile ?? PromptProfile();
        BenchmarkProfiles.Current = profile;

        List<string> finalArgs = [.. cleanedArgs];

        if (!hasFilterArg)
        {
            Type[] benchmarks = DiscoverBenchmarks();
            string[] filters = PromptBenchmarkFilters(benchmarks);
            finalArgs.Add("--filter");
            finalArgs.AddRange(filters);
        }

        if (profile == BenchmarkProfile.Short && !hasJobArg)
        {
            finalArgs.Add("--job");
            finalArgs.Add("Short");
        }

        PrintRunSummary(profile, finalArgs);

        BenchmarkSwitcher.FromAssembly(typeof(ArrayPipelineBenchmarks).Assembly).Run([.. finalArgs]);
        return 0;
    }

    private static Type[] DiscoverBenchmarks()
    {
        return typeof(ArrayPipelineBenchmarks).Assembly
            .GetTypes()
            .Where(static type => type.IsPublic && !type.IsAbstract
                && type.GetMethods(BindingFlags.Public | BindingFlags.Instance)
                    .Any(static m => m.GetCustomAttribute<BenchmarkAttribute>() is not null))
            .OrderBy(static type => GetCategoryOrder(type.Namespace))
            .ThenBy(static type => type.Name, StringComparer.Ordinal)
            .ToArray();
    }

    private static int GetCategoryOrder(string? ns)
    {
        if (ns is null)
            return 5;
        if (ns.EndsWith(".Aggregations", StringComparison.Ordinal))
            return 0;
        if (ns.EndsWith(".Materialization", StringComparison.Ordinal))
            return 1;
        if (ns.EndsWith(".Pipelines", StringComparison.Ordinal))
            return 2;
        if (ns.EndsWith(".Parallel", StringComparison.Ordinal))
            return 3;
        if (ns.EndsWith(".Xml", StringComparison.Ordinal))
            return 4;
        return 5;
    }

    private static string GetCategoryLabel(string? ns)
    {
        if (ns is null)
            return "Other";
        if (ns.EndsWith(".Aggregations", StringComparison.Ordinal))
            return "Aggregations";
        if (ns.EndsWith(".Materialization", StringComparison.Ordinal))
            return "Materialization";
        if (ns.EndsWith(".Pipelines", StringComparison.Ordinal))
            return "Pipelines";
        if (ns.EndsWith(".Parallel", StringComparison.Ordinal))
            return "Parallel";
        if (ns.EndsWith(".Xml", StringComparison.Ordinal))
            return "Xml";
        return "Other";
    }

    private static void PrintBanner()
    {
        Console.WriteLine();
        WriteColored("  ======================================================================", ConsoleColor.DarkCyan);
        WriteColored("    VeloLinq Benchmark Runner  |  LINQ to Objects vs System.Linq", ConsoleColor.Cyan);
        WriteColored("  ======================================================================", ConsoleColor.DarkCyan);
        WriteColored($"    Runtime : {RuntimeInformation.FrameworkDescription} ({RuntimeInformation.OSArchitecture})", ConsoleColor.Gray);
        WriteColored($"    CPU     : {Environment.ProcessorCount} logical cores | OS: {RuntimeInformation.OSDescription}", ConsoleColor.Gray);
        Console.WriteLine();
    }

    private static BenchmarkProfile PromptProfile()
    {
        if (Console.IsInputRedirected)
            return BenchmarkProfile.Short;

        WriteColored("  Select benchmark profile:", ConsoleColor.White);
        WriteOption("  [1] Short ", "(fast: N = 1,000 / 100,000 | ShortRun: 1 launch, 3 warmup, 3 iter)", ConsoleColor.Green);
        WriteOption("  [2] Full  ", "(complete: N = 10..1,000,000 / 100..100,000 | DefaultJob)", ConsoleColor.Yellow);
        Console.WriteLine();
        Console.Write("  Profile [1/2, default=1]: ");

        string? input = Console.ReadLine()?.Trim();
        return input is "2" or "full" or "Full" or "FULL"
            ? BenchmarkProfile.Full
            : BenchmarkProfile.Short;
    }

    private static string[] PromptBenchmarkFilters(Type[] benchmarks)
    {
        if (Console.IsInputRedirected)
            return ["*"];

        Console.WriteLine();
        WriteColored("  Available benchmarks (#0 - #" + (benchmarks.Length - 1) + "):", ConsoleColor.White);

        string? currentCategory = null;
        for (int i = 0; i < benchmarks.Length; i++)
        {
            string category = GetCategoryLabel(benchmarks[i].Namespace);
            if (!string.Equals(category, currentCategory, StringComparison.Ordinal))
            {
                currentCategory = category;
                Console.WriteLine();
                WriteColored($"  [{category}]", ConsoleColor.Cyan);
            }

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write($"    #{i,-2} ");
            Console.ResetColor();
            Console.WriteLine(benchmarks[i].Name);
        }

        Console.WriteLine();
        WriteColored("  Enter selection:", ConsoleColor.White);
        WriteColored("    * or Enter = all | agg / mat / pipe / par = category | 0 5 32 or 0-15 = indices | *Sum* = wildcard", ConsoleColor.DarkGray);
        Console.Write("  Selection [default=*]: ");

        string? input = Console.ReadLine()?.Trim();
        if (string.IsNullOrEmpty(input) || input == "*" || input.Equals("all", StringComparison.OrdinalIgnoreCase))
            return ["*"];

        List<string> filters = [];
        string[] tokens = input.Split([' ', ',', ';'], StringSplitOptions.RemoveEmptyEntries);

        foreach (string token in tokens)
        {
            if (token.Equals("agg", StringComparison.OrdinalIgnoreCase))
            {
                filters.Add("*.Aggregations.*");
                continue;
            }

            if (token.Equals("mat", StringComparison.OrdinalIgnoreCase))
            {
                filters.Add("*.Materialization.*");
                continue;
            }

            if (token.Equals("pipe", StringComparison.OrdinalIgnoreCase))
            {
                filters.Add("*.Pipelines.*");
                continue;
            }

            if (token.Equals("par", StringComparison.OrdinalIgnoreCase))
            {
                filters.Add("*.Parallel.*");
                continue;
            }

            if (token.Equals("xml", StringComparison.OrdinalIgnoreCase))
            {
                filters.Add("*.Xml.*");
                continue;
            }

            if (TryParseRange(token, benchmarks.Length, out int start, out int end))
            {
                for (int i = start; i <= end; i++)
                    filters.Add($"*{benchmarks[i].Name}*");
                continue;
            }

            if (int.TryParse(token, out int index) && index >= 0 && index < benchmarks.Length)
            {
                filters.Add($"*{benchmarks[index].Name}*");
                continue;
            }

            filters.Add(token.Contains('*') ? token : $"*{token}*");
        }

        return filters.Count > 0 ? [.. filters] : ["*"];
    }

    private static bool TryParseRange(string token, int count, out int start, out int end)
    {
        start = 0;
        end = 0;

        string[]? parts = token.Contains("..", StringComparison.Ordinal)
            ? token.Split("..", 2, StringSplitOptions.TrimEntries)
            : token.Contains('-')
                ? token.Split('-', 2, StringSplitOptions.TrimEntries)
                : null;

        if (parts is null || parts.Length != 2)
            return false;

        if (!int.TryParse(parts[0], out start) || !int.TryParse(parts[1], out end))
            return false;

        if (start < 0 || end >= count || start > end)
            return false;

        return true;
    }

    private static void PrintRunSummary(BenchmarkProfile profile, List<string> args)
    {
        Console.WriteLine();
        string profileLabel = profile == BenchmarkProfile.Short
            ? "Short (N=1,000 / 100,000, ShortRun)"
            : "Full (N=10..1,000,000, DefaultJob)";

        WriteColored($"  Running profile : {profileLabel}", profile == BenchmarkProfile.Short ? ConsoleColor.Green : ConsoleColor.Yellow);
        WriteColored($"  Arguments       : {string.Join(' ', args)}", ConsoleColor.DarkGray);
        Console.WriteLine();
    }

    private static BenchmarkProfile? TryParseProfileFlag(string[] args, out string[] remaining)
    {
        BenchmarkProfile? profile = null;
        List<string> output = [];

        for (int i = 0; i < args.Length; i++)
        {
            string arg = args[i];
            if (arg.Equals("--short", StringComparison.OrdinalIgnoreCase)
                || arg.Equals("-s", StringComparison.OrdinalIgnoreCase))
            {
                profile = BenchmarkProfile.Short;
                continue;
            }

            if (arg.Equals("--full", StringComparison.OrdinalIgnoreCase))
            {
                profile = BenchmarkProfile.Full;
                continue;
            }

            if (arg.Equals("--profile", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
            {
                string next = args[++i];
                profile = next.Equals("short", StringComparison.OrdinalIgnoreCase)
                    ? BenchmarkProfile.Short
                    : BenchmarkProfile.Full;
                continue;
            }

            output.Add(arg);
        }

        remaining = [.. output];
        return profile;
    }

    private static bool HasOption(string[] args, string longName, string shortName)
        => args.Any(a => a.Equals(longName, StringComparison.OrdinalIgnoreCase)
            || a.Equals(shortName, StringComparison.OrdinalIgnoreCase));

    private static bool HasFlag(string[] args, params string[] names)
        => args.Any(a => names.Any(n => a.Equals(n, StringComparison.OrdinalIgnoreCase)));

    private static void WriteColored(string text, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(text);
        Console.ResetColor();
    }

    private static void WriteOption(string title, string description, ConsoleColor titleColor)
    {
        Console.ForegroundColor = titleColor;
        Console.Write(title);
        Console.ForegroundColor = ConsoleColor.Gray;
        Console.WriteLine(description);
        Console.ResetColor();
    }

    private static void PrintUsage()
    {
        PrintBanner();
        Console.WriteLine("  Usage:");
        Console.WriteLine("    dotnet run -c Release -- [--short | --full] [--filter <pattern>] [BenchmarkDotNet options]");
        Console.WriteLine();
        Console.WriteLine("  Examples:");
        Console.WriteLine("    dotnet run -c Release                          # Interactive mode");
        Console.WriteLine("    dotnet run -c Release -- --short --filter *    # Fast run across all 34 suites");
        Console.WriteLine("    dotnet run -c Release -- --full --filter *     # Full precision run across all 34 suites");
        Console.WriteLine("    dotnet run -c Release -- --short --filter *WhereCount*");
        Console.WriteLine();
    }
}
