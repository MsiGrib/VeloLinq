using System.Xml.Linq;
using VeloLinq.Extensions;

namespace VeloLinq.Tests.Integrity;

/// <summary>
/// Verifies data integrity across LINQ to Objects, LINQ to XML (System.Xml.Linq),
/// and PLINQ (System.Linq.ParallelEnumerable) interop boundaries.
/// </summary>
public sealed class CrossLinqInteropTests
{
    private const string SampleCatalogXml = """
        <catalog>
          <department id="eng" name="Engineering">
            <employee id="1" active="true" salary="95000">Ada</employee>
            <employee id="2" active="true" salary="105000">Grace</employee>
            <employee id="3" active="false" salary="80000">Bob</employee>
          </department>
          <department id="res" name="Research">
            <employee id="4" active="true" salary="98000">Linus</employee>
            <employee id="5" active="true" salary="110000">Margaret</employee>
          </department>
          <department id="empty" name="Legal" />
        </catalog>
        """;

    [Fact]
    public void LinqToXml_ElementsAndDescendants_ViaAsVelo_MatchLinqAndDoNotMutateDom()
    {
        var doc = XDocument.Parse(SampleCatalogXml);
        string originalXml = doc.ToString(SaveOptions.DisableFormatting);

        (int Id, string Name, string Department, decimal Salary)[] expected = doc.Descendants("employee")
            .Where(static e => (bool?)e.Attribute("active") == true)
            .Select(static e => (
                Id: (int)e.Attribute("id")!,
                Name: e.Value,
                Department: (string)e.Parent!.Attribute("name")!,
                Salary: (decimal)e.Attribute("salary")!))
            .OrderBy(static x => x.Department)
            .ThenByDescending(static x => x.Salary)
            .ToArray();

        (int Id, string Name, string Department, decimal Salary)[] actual = doc.Descendants("employee")
            .AsVelo()
            .Where(static e => (bool?)e.Attribute("active") == true)
            .Select(static e => (
                Id: (int)e.Attribute("id")!,
                Name: e.Value,
                Department: (string)e.Parent!.Attribute("name")!,
                Salary: (decimal)e.Attribute("salary")!))
            .OrderBy(static x => x.Department)
            .ThenByDescending(static x => x.Salary)
            .ToArray();

        Assert.Equal(expected, actual);

        (string Dept, int Count)[] expectedCounts = doc.Root!
            .Elements("department")
            .Select(static d => (Dept: (string)d.Attribute("name")!, Count: d.Elements("employee").Count()))
            .ToArray();

        (string Dept, int Count)[] actualCounts = doc.Root!
            .Elements("department")
            .AsVelo()
            .Select(static d => (Dept: (string)d.Attribute("name")!, Count: d.Elements("employee").AsVelo().Count()))
            .ToArray();

        Assert.Equal(expectedCounts, actualCounts);

        KeyValuePair<string, decimal>[] expectedDeptTotals = doc.Descendants("employee")
            .AggregateBy(
                static e => (string)e.Parent!.Attribute("name")!,
                0m,
                static (sum, e) => sum + (decimal)e.Attribute("salary")!)
            .ToArray();

        KeyValuePair<string, decimal>[] actualDeptTotals = doc.Descendants("employee")
            .AsVelo()
            .AggregateBy(
                static e => (string)e.Parent!.Attribute("name")!,
                0m,
                static (sum, e) => sum + (decimal)e.Attribute("salary")!)
            .ToArray();

        Assert.Equal(expectedDeptTotals, actualDeptTotals);
        Assert.Equal(originalXml, doc.ToString(SaveOptions.DisableFormatting));
    }

    [Fact]
    public void LinqToXml_LeftJoinDepartmentsAndEmployees_MatchesSystemLinq()
    {
        var doc = XDocument.Parse(SampleCatalogXml);
        XElement[] departments = doc.Root!.Elements("department").ToArray();
        XElement[] employees = doc.Descendants("employee").ToArray();

        (string Dept, string? Employee)[] expected = departments
            .LeftJoin(
                employees,
                static d => (string)d.Attribute("id")!,
                static e => (string)e.Parent!.Attribute("id")!,
                static (d, e) => (Dept: (string)d.Attribute("name")!, Employee: e?.Value))
            .ToArray();

        (string Dept, string? Employee)[] actual = departments
            .AsVelo()
            .LeftJoin(
                employees.AsVelo(),
                static d => (string)d.Attribute("id")!,
                static e => (string)e.Parent!.Attribute("id")!,
                static (d, e) => (Dept: (string)d.Attribute("name")!, Employee: e?.Value))
            .ToArray();

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Plinq_RoundTripWithVeloLinq_PreservesAllDataAndOrder()
    {
        int[] source = Enumerable.Range(1, 2_000).ToArray();

        // 1. VeloLinq -> PLINQ (ordered) -> materialization
        int[] expectedOrdered = source
            .Where(static x => x % 3 != 0)
            .Select(static x => x * 2)
            .AsParallel()
            .AsOrdered()
            .Where(static x => x % 5 != 0)
            .Select(static x => x + 1)
            .ToArray();

        int[] actualOrdered = source
            .AsVelo()
            .Where(static x => x % 3 != 0)
            .Select(static x => x * 2)
            .AsEnumerable()
            .AsParallel()
            .AsOrdered()
            .Where(static x => x % 5 != 0)
            .Select(static x => x + 1)
            .ToArray();

        Assert.Equal(expectedOrdered, actualOrdered);

        // 2. PLINQ -> VeloLinq
        int[] fromPlinq = source
            .AsParallel()
            .Where(static x => x % 2 == 0)
            .Select(static x => x * 3)
            .AsEnumerable()
            .AsVelo()
            .Order()
            .ToArray();

        int[] expectedSequential = source
            .Where(static x => x % 2 == 0)
            .Select(static x => x * 3)
            .ToArray();

        Assert.Equal(expectedSequential, fromPlinq);
        Assert.Equal(expectedSequential.LongCount(), fromPlinq.AsVelo().LongCount());
        Assert.Equal(expectedSequential.Sum(static x => (long)x), fromPlinq.AsVelo().Sum(static x => (long)x));
    }

    [Fact]
    public void LinqToObjects_XmlAndPlinqCombinedPipeline_PreservesExactIntegrity()
    {
        var doc = XDocument.Parse(SampleCatalogXml);

        decimal expectedTotal = doc.Descendants("employee")
            .AsParallel()
            .Where(static e => (bool?)e.Attribute("active") == true)
            .Select(static e => (decimal)e.Attribute("salary")!)
            .Sum();

        decimal actualTotal = doc.Descendants("employee")
            .AsVelo()
            .Where(static e => (bool?)e.Attribute("active") == true)
            .AsEnumerable()
            .AsParallel()
            .Select(static e => (decimal)e.Attribute("salary")!)
            .AsEnumerable()
            .AsVelo()
            .Sum();

        Assert.Equal(expectedTotal, actualTotal);
    }
}
