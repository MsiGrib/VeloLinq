# VeloLinq

[![NuGet Version](https://img.shields.io/nuget/v/VeloLinq.svg?style=for-the-badge&logo=nuget&color=004880)](https://www.nuget.org/packages/VeloLinq) [![NuGet Downloads](https://img.shields.io/nuget/dt/VeloLinq.svg?style=for-the-badge&logo=nuget&color=22D3EE)](https://www.nuget.org/packages/VeloLinq) [![.NET 11](https://img.shields.io/badge/.NET-11.0-512BD4?style=for-the-badge&logo=dotnet)](https://dotnet.microsoft.com/) [![MIT License](https://img.shields.io/badge/License-MIT-green.svg?style=for-the-badge)](https://github.com/MsiGrib/VeloLinq/blob/main/LICENSE)

**VeloLinq** is a high-performance **LINQ to Objects**, **Parallel LINQ (PLINQ)**, and **LINQ to XML (`XmlLinq`)** library for **.NET 11**, built on **value-type (`struct` / `ref struct`) sequences, struct enumerators, pooled buffers (`ArrayPool<T>`), and structural pipeline metadata (`SequenceInfo`)** to reduce heap allocations and virtual dispatch while preserving familiar `System.Linq`, `System.Linq.Parallel`, and `System.Xml.Linq` semantics.

---

## Installation (NuGet)

Install from [NuGet.org](https://www.nuget.org/packages/VeloLinq):

```powershell
dotnet add package VeloLinq
```

Or via `PackageReference`:

```xml
<PackageReference Include="VeloLinq" Version="0.1.1" />
```

---

## Scope & Roadmap

- **Current**:
  - Full **LINQ to Objects** (`System.Linq.Enumerable` API & overload parity) for `T[]`, `List<T>`, `IEnumerable<T>`, `IEnumerable`, `ReadOnlySpan<T>`, and sequence factories (`Range`, `Repeat`, `Empty`, `Sequence`, `InfiniteSequence`).
  - Full **Parallel LINQ (PLINQ)** (`System.Linq.ParallelEnumerable` API & overload parity) with value-type parallel pipelines via `.AsVeloParallel()`, `VeloParallel` (`Range`, `Repeat`, `Empty`), `Partitioner<T>` / `OrderablePartitioner<T>`, ordering (`AsOrdered`, `OrderBy`, `ThenBy`), query configuration (`WithDegreeOfParallelism`, `WithExecutionMode`, `WithMergeOptions`, `WithCancellation`), and `ForAll`.
  - Full **LINQ to XML (`XmlLinq`)** (`System.Xml.Linq.Extensions` & `XNode`/`XContainer`/`XElement` axis parity) with zero-allocation tree traversal (`.VeloElements()`, `.VeloDescendants()`, `.VeloAttributes()`, `.VeloAncestors()`, `.VeloNodes()`), sequence axes (`.Elements()`, `.Descendants()`, `.Attributes()`, `.InDocumentOrder()`, `.Remove()`), and `VeloXml`.
- **Planned**: ...

---

## Examples

### Shared models & imports

```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using VeloLinq.Extensions;
using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

public sealed record Employee(int Id, string Name, string Department, decimal Salary);
public sealed record Customer(int Id, string Name);
public sealed record Order(int Id, int CustomerId, decimal Total);
public sealed record Sale(string Department, decimal Amount);
```

### 1. Arrays, lists & core pipelines

```csharp
int[] numbers = [1, 2, 3, 4, 5, 6];

int[] doubledEvens = numbers
    .AsVelo()
    .Where(n => n % 2 == 0)
    .Select(n => n * 10)
    .ToArray(); // [20, 40, 60]

var names = new List<string> { "Ada", "Grace", "Linus", "Margaret" };

List<string> middleNames = names
    .AsVelo()
    .Skip(1)
    .Take(2)
    .ToList(); // ["Grace", "Linus"]
```

### 2. Zero-allocation struct functors (hot paths)

Implement `IPredicate<T>` and `ISelector<T, TResult>` as `readonly struct`s so the JIT can inline predicates and projections directly without delegate calls:

```csharp
public readonly struct IsEven : IPredicate<int>
{
    public bool Invoke(int value) => value % 2 == 0;
}

public readonly struct MultiplyByTen : ISelector<int, int>
{
    public int Invoke(int value) => value * 10;
}

int[] numbers = [1, 2, 3, 4, 5, 6];

int sum = numbers
    .AsVelo()
    .Where(new IsEven())
    .Select(VeloSelector.Create<int, int, MultiplyByTen>(new MultiplyByTen()))
    .Sum(); // 120
```

### 3. `ReadOnlySpan<T>` pipelines

Wrap spans directly (including `stackalloc` buffers and slices) with `VeloSpanSequence`:

```csharp
ReadOnlySpan<int> span = stackalloc int[] { 1, 2, 3, 4, 5, 6 };

int evenSum = span
    .AsVelo()
    .Where(n => n % 2 == 0)
    .Select(n => n * 2)
    .Sum(); // 24

int sliceCount = span
    .AsVelo()
    .Skip(1)
    .Take(4)
    .Count(new IsEven()); // 2
```

### 4. Sequence factories & partitioning

```csharp
int[] range = VeloExtensions.Range(1, 10)
    .Where(n => n % 2 == 0)
    .ToArray(); // [2, 4, 6, 8, 10]

string[] retries = VeloExtensions.Repeat("retry", 3).ToArray();
int[] empty = VeloExtensions.Empty<int>().ToArray();

int[] stepped = VeloExtensions.Sequence(0, 10, 2).ToArray(); // [0, 2, 4, 6, 8, 10]
int[] firstFive = VeloExtensions.InfiniteSequence(10, 5).Take(5).ToArray(); // [10, 15, 20, 25, 30]

int[] values = [10, 20, 30, 40, 50, 60];
int[] middle = values.AsVelo().Take(1..4).ToArray();         // [20, 30, 40]
int[] lastTwo = values.AsVelo().TakeLast(2).ToArray();       // [50, 60]
int[] withoutLast = values.AsVelo().SkipLast(2).ToArray();   // [10, 20, 30, 40]
int[][] chunks = values.AsVelo().Chunk(2).ToArray();         // [[10, 20], [30, 40], [50, 60]]
```

### 5. Indexing, flattening & zipping

```csharp
string[] labels = ["alpha", "beta", "gamma", "delta"];

string[] indexed = labels
    .AsVelo()
    .Index()
    .Where(x => x.Index % 2 == 0)
    .Select(x => $"{x.Index}: {x.Item}")
    .ToArray(); // ["0: alpha", "2: gamma"]

string[][] teams = [["Alice", "Bob"], ["Charlie", "Dana"]];
string[] members = teams.AsVelo().SelectMany(team => team).ToArray();

string[] products = ["Keyboard", "Mouse", "Monitor"];
decimal[] prices = [79.99m, 24.50m, 219.00m];
int[] stock = [12, 40, 7];

var paired = products.AsVelo()
    .Zip(prices.AsVelo(), (product, price) => (product, price))
    .ToArray();

var catalog = products.AsVelo()
    .Zip(prices.AsVelo(), stock.AsVelo())
    .ToArray(); // (First, Second, Third)[]
```

### 6. Ordering, grouping & keyed aggregations

```csharp
Employee[] employees =
[
    new(1, "Ada", "Engineering", 95_000m),
    new(2, "Grace", "Engineering", 105_000m),
    new(3, "Linus", "Research", 98_000m),
    new(4, "Margaret", "Research", 110_000m)
];

Employee[] ordered = employees
    .AsVelo()
    .OrderBy(e => e.Department)
    .ThenByDescending(e => e.Salary)
    .ToArray();

var summary = employees
    .AsVelo()
    .GroupBy(
        e => e.Department,
        e => e.Salary,
        (department, salaries) => new
        {
            Department = department,
            AverageSalary = salaries.Average()
        })
    .OrderBy(s => s.Department)
    .ToArray();

Sale[] sales =
[
    new("Books", 30m),
    new("Games", 50m),
    new("Books", 20m),
    new("Games", 15m)
];

KeyValuePair<string, int>[] saleCounts = sales
    .AsVelo()
    .CountBy(s => s.Department)
    .ToArray();

KeyValuePair<string, decimal>[] totalsByDept = sales
    .AsVelo()
    .AggregateBy(s => s.Department, 0m, (acc, s) => acc + s.Amount)
    .ToArray();
```

### 7. Set operators & joins

```csharp
int[] first = [1, 2, 2, 3, 4];
int[] second = [3, 4, 4, 5, 6];

int[] unique = first.AsVelo().Distinct().ToArray();             // [1, 2, 3, 4]
int[] union = first.AsVelo().Union(second).ToArray();           // [1, 2, 3, 4, 5, 6]
int[] shared = first.AsVelo().Intersect(second).ToArray();      // [3, 4]
int[] onlyFirst = first.AsVelo().Except(second).ToArray();      // [1, 2]

Customer[] customers = [new(1, "Ada"), new(2, "Grace"), new(3, "Linus")];
Order[] orders = [new(101, 1, 250m), new(102, 1, 125m), new(103, 2, 400m)];

var innerRows = customers
    .AsVelo()
    .Join(
        orders,
        c => c.Id,
        o => o.CustomerId,
        (c, o) => new { Customer = c.Name, OrderId = o.Id, o.Total })
    .ToArray();

var leftRows = customers
    .AsVelo()
    .LeftJoin(orders, c => c.Id, o => o.CustomerId)
    .Select(match => new { Customer = match.Outer.Name, OrderId = match.Inner?.Id })
    .ToArray();

var fullRows = customers
    .AsVelo()
    .FullJoin(orders, c => c.Id, o => o.CustomerId)
    .ToArray();
```

### 8. Terminals, materialization & `IEnumerable<T>` interop

```csharp
int[] scores = [10, 20, 30, 40, 50];

int count = scores.AsVelo().Count();
int total = scores.AsVelo().Sum();
double avg = scores.AsVelo().Average();
int min = scores.AsVelo().Min();
int max = scores.AsVelo().Max();
bool hasHigh = scores.AsVelo().Any(s => s > 40);
int firstAbove25 = scores.AsVelo().FirstOrDefault(s => s > 25, -1);

Dictionary<int, string> namesById = employees
    .AsVelo()
    .ToDictionary(e => e.Id, e => e.Name);

ILookup<string, Employee> byDept = employees
    .AsVelo()
    .ToLookup(e => e.Department);

HashSet<string> departments = employees
    .AsVelo()
    .Select(e => e.Department)
    .ToHashSet();

// Expose a deferred VeloLinq query as IEnumerable<T>
IEnumerable<int> asEnumerable = scores
    .AsVelo()
    .Where(s => s >= 20)
    .AsEnumerable();
```

### 9. Parallel LINQ (PLINQ)

Use `.AsVeloParallel()`, `VeloParallel`, or `.AsParallel()` on a `VeloSequence` for multi-core value-type execution with `ArrayPool<T>` buffering and full `System.Linq.Parallel` parity:

```csharp
using System.Collections.Concurrent;
using System.Threading;

int[] largeNumbers = Enumerable.Range(1, 100_000).ToArray();

// Parallel filtering, projection, and reduction (delegates or zero-allocation struct functors)
long evenDoubledSum = largeNumbers
    .AsVeloParallel()
    .Where(new IsEven())
    .Select(VeloSelector.Create<int, int, MultiplyByTen>(new MultiplyByTen()))
    .Sum();

// Ordered parallel execution, DOP configuration, and cancellation
using var cts = new CancellationTokenSource();

int[] orderedTop = VeloParallel.Range(1, 50_000)
    .AsOrdered()
    .WithDegreeOfParallelism(Environment.ProcessorCount)
    .WithExecutionMode(ParallelExecutionMode.ForceParallelism)
    .WithCancellation(cts.Token)
    .Where(static x => x % 7 == 0)
    .Select(static x => x * 2)
    .Take(5)
    .ToArray(); // [14, 28, 42, 56, 70]

// Custom OrderablePartitioner<T> with order preservation
OrderablePartitioner<int> partitioner = Partitioner.Create(largeNumbers, loadBalance: true);
int[] partitioned = partitioner
    .AsVeloParallel()
    .AsOrdered()
    .Where(static x => x % 100 == 0)
    .ToArray();

// Parallel Join, Zip, GroupBy, and side-effect iteration via ForAll
var parallelPairs = customers
    .AsVeloParallel()
    .Join(
        orders.AsVeloParallel(),
        static c => c.Id,
        static o => o.CustomerId,
        static (c, o) => new { Customer = c.Name, o.Total })
    .ToArray();

var bag = new ConcurrentBag<int>();
VeloParallel.Range(1, 100).ForAll(bag.Add);

// Transition back to sequential execution when needed
int[] sequentialTail = largeNumbers
    .AsVeloParallel()
    .AsOrdered()
    .Where(static x => x % 10 == 0)
    .AsSequential()
    .Take(3)
    .ToArray(); // [10, 20, 30]
```

### 10. LINQ to XML (`XmlLinq`)

Traverse `XDocument`, `XElement`, and `XNode` trees using zero-allocation `Velo*` axis entry points and chain all 18 `System.Xml.Linq.Extensions` operators on `VeloSequence`:

```csharp
using System.Xml.Linq;

XDocument doc = XDocument.Parse(
    """
    <catalog>
      <group name="books">
        <item id="1" price="15" />
        <item id="2" price="30" />
      </group>
      <group name="games">
        <item id="3" price="50" />
      </group>
    </catalog>
    """);

// Zero-allocation axis traversal + attribute projection
int highValueTotal = doc.Root!
    .VeloElements("group")
    .Elements("item")
    .Attributes("price")
    .Select(static a => int.Parse(a.Value))
    .Where(static p => p >= 20)
    .Sum(); // 80

// Ancestor, sibling, and document-order axes
XElement[] reversedItems = doc.Root!.VeloDescendants("item").Reverse().ToArray();
XElement[] orderedItems = reversedItems.AsVelo().InDocumentOrder().ToArray();
XElement[] parents = VeloXml.Ancestors(orderedItems, "group").ToArray();

// Snapshot-safe mutation via Remove()
doc.Root!.VeloDescendants("item")
    .Where(static item => (int)item.Attribute("price")! < 20)
    .Remove();
```

---

## Benchmarks

### Running Benchmarks

```powershell
# Interactive runner (choose Short/Full profile, categories like 'par' / 'xml', or benchmarks #0..#43)
dotnet run -c Release --project VeloLinq/VeloLinq.Benchmark/VeloLinq.Benchmark.csproj

# Short profile across all 44 suites (or filter to Parallel / Xml)
dotnet run -c Release --project VeloLinq/VeloLinq.Benchmark/VeloLinq.Benchmark.csproj -- --short --filter *
dotnet run -c Release --project VeloLinq/VeloLinq.Benchmark/VeloLinq.Benchmark.csproj -- --short --filter *.Parallel.*
dotnet run -c Release --project VeloLinq/VeloLinq.Benchmark/VeloLinq.Benchmark.csproj -- --short --filter *.Xml.*

# Full profile across all 44 suites
dotnet run -c Release --project VeloLinq/VeloLinq.Benchmark/VeloLinq.Benchmark.csproj -- --full --filter *
```

### `Short` vs `Full` Profiles

All **44 benchmark classes (`#0..#43`)** and **319 benchmark methods** run in both profiles. Only the input size grid and BenchmarkDotNet job precision differ:

| Profile | Sizes (`N`) | BenchmarkDotNet Job | Purpose |
|---|---|---|---|
| **Short** | `1,000` and `100,000` | `ShortRun` (`LaunchCount=1`, `WarmupCount=3`, `IterationCount=3`) | Fast feedback across all 44 suites during development |
| **Full** | `10 .. 1,000,000` / `100 .. 100,000` | `DefaultJob` (full warmup & statistical iterations) | High-precision reference measurements |

---

### Short Benchmark Results (Measured)

> **Environment**: BenchmarkDotNet `v0.16.0-preview.2` | Windows 11 | AMD Ryzen 5 5500U (6C/12T) | `.NET 11.0.0` (X64 RyuJIT AVX2) | `ShortRun`

```mermaid
xychart-beta
    title "VeloLinq Speedup vs System.Linq (N = 100,000, ShortRun)"
    x-axis ["Zip", "Select+Sum", "OfType", "Cast", "Index", "ZipThree", "SkipTakeSum", "DistinctBy", "Join"]
    y-axis "Speedup (x faster)" 0 --> 6
    bar [5.09, 4.61, 4.41, 3.54, 2.72, 2.70, 2.45, 2.09, 1.52]
```

#### Pipelines, Set Operators & Type Conversions (`Short`)

| Scenario | N | Manual Loop | System.Linq | VeloLinq | Speedup vs System.Linq | Allocated (Sys / Velo) |
|---|---:|---:|---:|---:|---:|---:|
| `Select` + `Sum` | 1,000 | 508.2 ns | 2,193.4 ns | **471.3 ns** | **4.65×** | 48 B / **0 B** |
| `Select` + `Sum` | 100,000 | 51,375.2 ns | 216,920.4 ns | **47,010.3 ns** | **4.61×** | 48 B / **0 B** |
| `ArrayPipeline` (`Where` + `Select`, structs) | 1,000 | 1,029.3 ns | 2,219.8 ns | **926.7 ns** | **2.40×** | 104 B / **0 B** |
| `ArrayPipeline` (`Where` + `Select`, structs) | 100,000 | 377,016.8 ns | 458,578.7 ns | **366,025.7 ns** | **1.25×** | 104 B / **0 B** |
| `Skip` + `Take` + `Sum` | 1,000 | 64.3 ns | 259.0 ns | **108.8 ns** | **2.38×** | 96 B / **0 B** |
| `Skip` + `Take` + `Sum` | 100,000 | 67.4 ns | 256.8 ns | **104.7 ns** | **2.45×** | 96 B / **0 B** |
| `Zip` | 1,000 | — | 5,141.8 ns | **1,024.1 ns** | **5.02×** | 160 B / **0 B** |
| `Zip` | 100,000 | — | 509,222.0 ns | **100,010.9 ns** | **5.09×** | 160 B / **0 B** |
| `Zip` (3 sequences) | 1,000 | — | 11,845.9 ns | **3,183.2 ns** | **3.72×** | 208 B / **0 B** |
| `Zip` (3 sequences) | 100,000 | — | 1,143,290.1 ns | **423,901.5 ns** | **2.70×** | 208 B / **0 B** |
| `Index` | 1,000 | — | 8,918.4 ns | **1,279.9 ns** | **6.97×** | 96 B / **0 B** |
| `Index` | 100,000 | — | 883,519.4 ns | **325,009.7 ns** | **2.72×** | 96 B / **0 B** |
| `OfType<T>` | 100,000 | — | 434,306.7 ns | **98,379.5 ns** | **4.41×** | 80 B / **0 B** |
| `Cast<T>` | 100,000 | — | 335,871.7 ns | **94,775.0 ns** | **3.54×** | 80 B / **0 B** |
| `Take(Range)` | 100,000 | — | 782,094.3 ns | **369,774.1 ns** | **2.12×** | 400,723 B / **400,041 B** |
| `SkipLast` (`SequenceInfo` fast-path) | 100,000 | — | 343,077.6 ns | **2.05 ns** | **O(1)** | 136 B / **0 B** |
| `DefaultIfEmpty` | 100,000 | — | 12.71 ns | **6.24 ns** | **2.04×** | 48 B / **0 B** |
| `DistinctBy` | 100,000 | — | 562,914.2 ns | **268,873.9 ns** | **2.09×** | 6,024 B / **6,000 B** |
| `UnionBy` | 100,000 | — | 1,584,260.7 ns | **1,134,988.7 ns** | **1.40×** | 13,024 B / **12,984 B** |
| `Intersect` | 100,000 | — | 1,516,822.7 ns | **1,167,910.5 ns** | **1.30×** | 1,740,470 B / 1,740,543 B |
| `Where` + `Count` | 100,000 | 379,706.5 ns | 365,836.8 ns | 370,001.2 ns | 0.99× | 0 B / 0 B |

#### Aggregations, Joins, Grouping & Materialization (`Short`)

| Scenario | N | Manual Loop | System.Linq | VeloLinq | Speedup vs System.Linq | Allocated (Sys / Velo) |
|---|---:|---:|---:|---:|---:|---:|
| `SortedMin` (`SequenceInfo` fast-path) | 100,000 | 1.32 ns | 3,916.9 ns | **1.77 ns** | **O(1)** | 0 B / **0 B** |
| `LongCount` (`SequenceInfo` fast-path) | 100,000 | — | 25,185.7 ns | **1.50 ns** | **O(1)** | 0 B / **0 B** |
| `Any` | 100,000 | 1.52 ns | 3.03 ns | **2.27 ns** | **1.33×** | 0 B / **0 B** |
| `First` | 100,000 | 1.77 ns | 3.36 ns | **2.29 ns** | **1.47×** | 0 B / **0 B** |
| `FirstOrDefault` | 100,000 | — | 2.28 ns | **1.27 ns** | **1.80×** | 0 B / **0 B** |
| `Sum` (`int?` selector) | 1,000 | — | 9,515.3 ns | **1,999.5 ns** | **4.76×** | 0 B / **0 B** |
| `Average` (`int?` selector) | 100,000 | — | 1,134,854.9 ns | **464,751.6 ns** | **2.44×** | 0 B / **0 B** |
| `GroupBy` | 100,000 | — | 1,256.92 us | **1,050.16 us** | **1.20×** | 1,036.20 KB / 1,036.43 KB |
| `Join` | 100,000 | — | 845,072.3 us | **555,915.1 us** | **1.52×** | 1,587.70 KB / 1,591.46 KB |
| `LeftJoin` | 100,000 | — | 671.49 ms | **440.74 ms** | **1.52×** | 1,084,208 B / 1,086,384 B |
| `RightJoin` | 100,000 | — | 695.32 ms | **485.02 ms** | **1.43×** | 1,084,208 B / 1,086,464 B |
| `FullJoin` | 100,000 | — | 696.11 ms | **480.96 ms** | **1.45×** | 1,091,600 B / 1,093,760 B |
| `ToArray` (`ArrayMaterialization`) | 100,000 | 857.9 us | 500.2 us | **494.5 us** | **1.01×** | 301.04 KB / **260.62 KB** |
| `ToDictionary` (`KeyValuePair`) | 100,000 | — | 3,163.5 us | **2,916.5 us** | **1.08×** | 2,970.73 KB / **2,970.68 KB** |

> **Note**: In raw dense-array numeric reductions (`Sum`, `Average`, `Min`, `Max` without predicates/selectors) and `Order` on `int[]`, `System.Linq` currently uses runtime-internal SIMD/timsort fast paths that will be targeted in upcoming VeloLinq releases.

#### Parallel LINQ (`Short`, Measured)

| Scenario | N | System.Linq.Parallel | VeloLinq PLINQ | Speedup | Allocated (Sys / Velo) |
|---|---:|---:|---:|---:|---:|
| `Zip` (`AsOrdered`) | 100,000 | 96.44 us | **40.16 us** | **2.40×** | 7.75 KB / **1.08 KB** |
| `Min` + `Max` | 100,000 | 100.00 us | **54.59 us** | **1.83×** | 13.73 KB / **2.18 KB** |
| `Aggregate` (seed factory) | 100,000 | 139.03 us | **105.67 us** | **1.32×** | 7.24 KB / **1.05 KB** |
| `Join` | 1,000 | 323.06 us | **118.00 us** | **2.74×** | 432.54 KB / **141.47 KB** |

#### LINQ to XML (`Short`, Measured)

| Scenario | N | System.Xml.Linq | VeloLinq XmlLinq | Speedup | Allocated (Sys / Velo) |
|---|---:|---:|---:|---:|---:|
| `Descendants` + `Count` | 1,000 | 21.73 us | **15.05 us** | **1.44×** | 80 B / **0 B** |
| `Elements` + `Attributes` + `Sum` | 1,000 | 23.11 us | 39.98 us | 0.58× | 296 B / **0 B** |
| `InDocumentOrder` + `Count` (`SequenceInfo`) | 2,000 | 39,506.35 us | **1.27 ns** | **O(1)** | 16,144 B / **0 B** |

---

### Full Benchmark Results (Pending Full Run)

> **Job**: `DefaultJob` | Sizes: `10 .. 1,000,000` / `100 .. 100,000`

#### Pipelines, Set Operators & Type Conversions (`Full`)

| Scenario | N | Manual Loop | System.Linq | VeloLinq | Speedup vs System.Linq | Allocated (Sys / Velo) |
|---|---:|---:|---:|---:|---:|---:|
| `Select` + `Sum` | — | — | — | — | — | — / — |
| `ArrayPipeline` (`Where` + `Select`, structs) | — | — | — | — | — | — / — |
| `Skip` + `Take` + `Sum` | — | — | — | — | — | — / — |
| `Zip` | — | — | — | — | — | — / — |
| `Zip` (3 sequences) | — | — | — | — | — | — / — |
| `Index` | — | — | — | — | — | — / — |
| `OfType<T>` | — | — | — | — | — | — / — |
| `Cast<T>` | — | — | — | — | — | — / — |
| `Take(Range)` | — | — | — | — | — | — / — |
| `SkipLast` | — | — | — | — | — | — / — |
| `DefaultIfEmpty` | — | — | — | — | — | — / — |
| `DistinctBy` | — | — | — | — | — | — / — |
| `UnionBy` | — | — | — | — | — | — / — |
| `Intersect` | — | — | — | — | — | — / — |
| `Where` + `Count` | — | — | — | — | — | — / — |

#### Aggregations, Joins, Grouping & Materialization (`Full`)

| Scenario | N | Manual Loop | System.Linq | VeloLinq | Speedup vs System.Linq | Allocated (Sys / Velo) |
|---|---:|---:|---:|---:|---:|---:|
| `SortedMin` | — | — | — | — | — | — / — |
| `LongCount` | — | — | — | — | — | — / — |
| `Any` | — | — | — | — | — | — / — |
| `First` | — | — | — | — | — | — / — |
| `FirstOrDefault` | — | — | — | — | — | — / — |
| `Sum` (`int?` selector) | — | — | — | — | — | — / — |
| `Average` (`int?` selector) | — | — | — | — | — | — / — |
| `GroupBy` | — | — | — | — | — | — / — |
| `Join` | — | — | — | — | — | — / — |
| `LeftJoin` | — | — | — | — | — | — / — |
| `RightJoin` | — | — | — | — | — | — / — |
| `FullJoin` | — | — | — | — | — | — / — |
| `ToArray` (`ArrayMaterialization`) | — | — | — | — | — | — / — |
| `ToDictionary` (`KeyValuePair`) | — | — | — | — | — | — / — |

---

## Tests

```powershell
dotnet test VeloLinq/VeloLinq.slnx
```

The xUnit suites in `VeloLinq.Tests`, `VeloLinq.Parallel.Tests`, and `VeloLinq.Xml.Tests` verify sequential, parallel, and XML operator semantics, edge cases, cancellation, `OrderablePartitioner<T>` ordering, randomized differential parity against `System.Linq` / `System.Linq.Parallel` / `System.Xml.Linq`, and `.NET 11` API & overload coverage.
