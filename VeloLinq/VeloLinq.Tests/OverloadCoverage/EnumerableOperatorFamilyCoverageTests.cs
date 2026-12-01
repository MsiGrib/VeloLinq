using System.Reflection;
using VeloLinq.Extensions;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Tests.OverloadCoverage;

/// <summary>
/// Guards operator-family coverage against the target framework's Enumerable API.
/// This is deliberately a name-level guard; exact overload-call coverage is maintained
/// by focused tests and still needs a generated signature-to-test manifest.
/// </summary>
public sealed class EnumerableOperatorFamilyCoverageTests
{
    [Fact]
    public void EveryNet11EnumerableOperatorFamilyIsRepresented()
    {
        HashSet<string> systemOperatorNames = typeof(Enumerable)
            .GetMethods(BindingFlags.Public | BindingFlags.Static)
            .Select(static method => method.Name)
            .ToHashSet(StringComparer.Ordinal);

        HashSet<string> veloOperatorNames = typeof(VeloExtensions)
            .GetMethods(BindingFlags.Public | BindingFlags.Static)
            .Select(static method => method.Name)
            .ToHashSet(StringComparer.Ordinal);

        foreach (var method in typeof(VeloSequence<,,>).GetMethods(
                     BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
        {
            veloOperatorNames.Add(method.Name);
        }

        string[] missing = systemOperatorNames
            .Except(veloOperatorNames, StringComparer.Ordinal)
            .OrderBy(static name => name, StringComparer.Ordinal)
            .ToArray();

        Assert.True(missing.Length == 0,
            $"VeloLinq is missing LINQ operator families from System.Linq.Enumerable: {string.Join(", ", missing)}");
    }
}
