# VeloLinq

VeloLinq is a LINQ-style library for **.NET 11**, focused on working with in-memory collections.

The goal is to make LINQ pipelines leaner by using typed sequence sources and struct-based enumerators, while keeping query code familiar to anyone who already uses `System.Linq`.

## Current features

- Sources for arrays, `List<T>`, `IEnumerable<T>` and `ReadOnlySpan<T>`.
- Core query operators such as `Where`, `Select`, `SelectMany`, `Skip`, `Take`, `Append`, `Prepend` and `Concat`.
- Set, ordering, grouping and join operations, including left, right and full joins.
- Aggregation and terminal operations, plus materialization to arrays, lists, dictionaries and lookups.
- Additional operators such as `Chunk`, `Zip`, `Shuffle`, `CountBy` and `AggregateBy`.
- A dedicated span-based sequence path for supported operations.
- Separate test and BenchmarkDotNet projects.

The API is still being developed. Full overload parity and behavioral compatibility with `System.Linq` remain ongoing work.

## Examples

The examples below use the following small models:

```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using VeloLinq.Extensions;

public sealed record Employee(
    int Id,
    string Name,
    string Department,
    decimal Salary);

public sealed record Customer(int Id, string Name);
public sealed record Order(int Id, int CustomerId, decimal Total);
public sealed record Sale(string Department, decimal Amount);
```

### 1. Start with an array

Call `AsVelo()` to create a Velo sequence, then build a query in the usual LINQ style.

```csharp
int[] numbers = [1, 2, 3, 4, 5, 6];

int[] evenNumbers = numbers
    .AsVelo()
    .Where(number => number % 2 == 0)
    .Select(number => number * 10)
    .ToArray();

// [20, 40, 60]
```

### 2. Use lists, `IEnumerable<T>` and generated sequences

`AsVelo()` can also wrap a `List<T>` or any `IEnumerable<T>`. VeloLinq also provides sequence factories such as `Range` and `Repeat`.

```csharp
var names = new List<string> { "Ada", "Grace", "Linus", "Margaret" };

string[] selectedNames = names
    .AsVelo()
    .Skip(1)
    .Take(2)
    .ToArray();

int[] generated = VeloExtensions.Range(1, 10)
    .Where(number => number % 2 == 0)
    .ToArray();

string[] retries = VeloExtensions.Repeat("retry", 3).ToArray();
```

### 3. Work with indexes and flatten nested collections

`Index()` attaches a zero-based index to each item. `SelectMany()` flattens nested sequences.

```csharp
string[] labels = { "alpha", "beta", "gamma", "delta" };

var indexedLabels = labels
    .AsVelo()
    .Index()
    .Where(item => item.Index % 2 == 0)
    .Select(item => $"{item.Index}: {item.Item}")
    .ToArray();

string[][] teams =
{
    new[] { "Alice", "Bob" },
    new[] { "Charlie", "Dana" }
};

string[] allMembers = teams
    .AsVelo()
    .SelectMany(team => team)
    .ToArray();
```

### 4. Sort and group data

Use `OrderBy()` and `ThenByDescending()` for multi-key ordering. `GroupBy()` can be followed by a projection to calculate values for each group.

```csharp
Employee[] employees =
{
    new(1, "Ada", "Engineering", 95000m),
    new(2, "Grace", "Engineering", 105000m),
    new(3, "Linus", "Research", 98000m),
    new(4, "Margaret", "Research", 110000m)
};

Employee[] orderedEmployees = employees
    .AsVelo()
    .OrderBy(employee => employee.Department)
    .ThenByDescending(employee => employee.Salary)
    .ToArray();

var departmentSummary = employees
    .AsVelo()
    .GroupBy(
        employee => employee.Department,
        employee => employee.Salary,
        (department, salaries) => new
        {
            Department = department,
            AverageSalary = salaries.Average()
        })
    .OrderBy(summary => summary.Department)
    .ToArray();
```

### 5. Combine sequences with set operators

Use `Distinct()`, `Union()`, `Intersect()` and `Except()` to work with unique values across collections.

```csharp
int[] first = { 1, 2, 2, 3, 4 };
int[] second = { 3, 4, 4, 5, 6 };

int[] uniqueFromFirst = first.AsVelo().Distinct().ToArray();
int[] combined = first.AsVelo().Union(second).ToArray();
int[] shared = first.AsVelo().Intersect(second).ToArray();
int[] onlyInFirst = first.AsVelo().Except(second).ToArray();
```

### 6. Join related data

`Join()` combines matching elements. `LeftJoin()` and `FullJoin()` are available when unmatched elements also need to be retained.

```csharp
Customer[] customers =
{
    new(1, "Ada"),
    new(2, "Grace"),
    new(3, "Linus")
};

Order[] orders =
{
    new(101, 1, 250m),
    new(102, 1, 125m),
    new(103, 2, 400m)
};

var orderRows = customers
    .AsVelo()
    .Join(
        orders,
        customer => customer.Id,
        order => order.CustomerId,
        (customer, order) => new
        {
            Customer = customer.Name,
            order.Id,
            order.Total
        })
    .ToArray();

var customersWithOptionalOrders = customers
    .AsVelo()
    .LeftJoin(
        orders,
        customer => customer.Id,
        order => order.CustomerId)
    .Select(match => new
    {
        Customer = match.Outer.Name,
        OrderId = match.Inner?.Id
    })
    .ToArray();
```

### 7. Zip sequences and process data in chunks

`Zip()` pairs elements by position. `Chunk()` splits a sequence into arrays of the requested size.

```csharp
string[] products = { "Keyboard", "Mouse", "Monitor" };
decimal[] prices = { 79.99m, 24.50m, 219.00m };

var productPrices = products
    .AsVelo()
    .Zip(prices, (product, price) => new { Product = product, Price = price })
    .ToArray();

int[][] batches = VeloExtensions.Range(1, 10)
    .Chunk(3)
    .ToArray();
```

### 8. Use newer sequence operators

`Take(Range)` selects a range of elements. `TakeLast()`, `SkipLast()` and `Shuffle()` provide additional ways to shape a sequence.

```csharp
int[] values = { 10, 20, 30, 40, 50, 60 };

int[] middle = values.AsVelo().Take(1..4).ToArray();
int[] lastTwo = values.AsVelo().TakeLast(2).ToArray();
int[] withoutLastTwo = values.AsVelo().SkipLast(2).ToArray();

// The order is randomized when the sequence is enumerated.
int[] shuffled = values.AsVelo().Shuffle().ToArray();
```

### 9. Aggregate values

Use terminal operators such as `Count()`, `Sum()` and `Average()`. `CountBy()` counts items by key, while `AggregateBy()` maintains an accumulator for each key.

```csharp
int[] scores = { 10, 20, 30, 40, 50 };

int scoreCount = scores.AsVelo().Count();
int scoreTotal = scores.AsVelo().Sum();
double scoreAverage = scores.AsVelo().Average();

Sale[] sales =
{
    new("Books", 30m),
    new("Games", 50m),
    new("Books", 20m),
    new("Games", 15m)
};

var saleCounts = sales
    .AsVelo()
    .CountBy(sale => sale.Department)
    .ToArray();

var salesByDepartment = sales
    .AsVelo()
    .AggregateBy(
        sale => sale.Department,
        0m,
        (total, sale) => total + sale.Amount)
    .ToArray();
```

### 10. Materialize results into collections

Use `ToArray()`, `ToList()`, `ToDictionary()` and `ToLookup()` when a query result needs to be stored or accessed repeatedly.

```csharp
Dictionary<int, string> employeeNames = employees
    .AsVelo()
    .ToDictionary(employee => employee.Id, employee => employee.Name);

ILookup<string, Employee> employeesByDepartment = employees
    .AsVelo()
    .ToLookup(employee => employee.Department);
```

### 11. Use the span-based sequence path

For supported operations, a `ReadOnlySpan<T>` can be wrapped directly. This path is useful when working with data held in arrays, stack memory or slices.

```csharp
ReadOnlySpan<int> span = stackalloc int[] { 1, 2, 3, 4, 5, 6 };

int evenSum = span
    .AsVelo()
    .Where(number => number % 2 == 0)
    .Sum();
```

### 12. Interoperate with APIs that expect `IEnumerable<T>`

`AsEnumerable()` exposes a Velo sequence as a deferred `IEnumerable<T>` so it can be passed to APIs that use the standard .NET collection interfaces.

```csharp
IEnumerable<int> standardEnumerable = numbers
    .AsVelo()
    .Where(number => number > 3)
    .AsEnumerable();
```

## Roadmap

- Finish LINQ to Objects API coverage, overload parity and edge-case tests.
- Expand benchmarks and use the results to guide performance improvements.
- Add **parallel LINQ** for processing in-memory sequences concurrently.
- Add **LINQ for databases**, with query translation and database-provider support.

## Benchmarks

| Scenario | VeloLinq | System.Linq | Difference |
|---|---:|---:|---:|
| — | — | — | — |

## Tests

The repository includes an xUnit test project. API coverage and compatibility tests are being expanded alongside the implementation.