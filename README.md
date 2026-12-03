# VeloLinq

[![NuGet Version](https://img.shields.io/nuget/v/VeloLinq.svg?style=for-the-badge&logo=nuget&color=004880)](https://www.nuget.org/packages/VeloLinq) [![NuGet Downloads](https://img.shields.io/nuget/dt/VeloLinq.svg?style=for-the-badge&logo=nuget&color=22D3EE)](https://www.nuget.org/packages/VeloLinq) [![.NET](https://img.shields.io/badge/.NET-9%20%7C%2010%20%7C%2011-512BD4?style=for-the-badge&logo=dotnet)](https://dotnet.microsoft.com/) [![MIT License](https://img.shields.io/badge/License-MIT-green.svg?style=for-the-badge)](https://github.com/MsiGrib/VeloLinq/blob/main/LICENSE)

**VeloLinq** is a high-performance, low-allocation **LINQ to Objects**, **Parallel LINQ (PLINQ)**, and **LINQ to XML (`XmlLinq`)** library for **.NET 9, .NET 10, and .NET 11**, built on **value-type (`struct` / `ref struct`) sequences, struct enumerators, pooled buffers (`ArrayPool<T>`), Span pipelines, and structural metadata (`SequenceInfo`)** to minimize heap allocations and virtual dispatch while preserving familiar `System.Linq`, `System.Linq.Parallel`, and `System.Xml.Linq` semantics.

> **Compatibility & Verification**: Compiled and packaged for `net9.0`, `net10.0`, and `net11.0`. Verified and benchmarked on **.NET 11.0**.

---

## Installation (NuGet)

Install from [NuGet.org](https://www.nuget.org/packages/VeloLinq):

```powershell
dotnet add package VeloLinq
```

Or via `PackageReference`:

```xml
<PackageReference Include="VeloLinq" Version="1.0.0" />
```

---

## Benchmarks

```powershell
# Interactive runner (choose profile, categories like 'par' / 'xml', or benchmarks #0..#43)
dotnet run -c Release --project VeloLinq/VeloLinq.Benchmark/VeloLinq.Benchmark.csproj

# Run all 44 benchmark suites (319 methods) across LINQ to Objects, PLINQ, and LINQ to XML
dotnet run -c Release --project VeloLinq/VeloLinq.Benchmark/VeloLinq.Benchmark.csproj -- --full --filter *
```

> **Environment**: BenchmarkDotNet `DefaultJob` | `.NET 11.0.0` (X64 RyuJIT AVX2) | Sizes: `10 .. 1,000,000` / `100 .. 100,000`

### Summary

* **LINQ to Objects**: Eliminates iterator state-machine heap allocations across `Where`, `Select`, `Zip`, `Index`, `OfType<T>`, `Cast<T>`, and `ReadOnlySpan<T>` pipelines (`0 B` allocated on non-materializing chains), with **`O(1)`** fast paths via `SequenceInfo` for `SkipLast`, `LongCount`, and sorted `Min`/`Max`.
* **Parallel LINQ (PLINQ)**: Reduces managed allocations via `ArrayPool<T>` slice buffering and `IParallelWorkerAction` struct workers across `AsVeloParallel()`, `VeloParallel`, `OrderablePartitioner<T>`, `AsOrdered()`, and parallel `Aggregate`/`Min`/`Max`/`Zip`/`Join`.
* **LINQ to XML (`XmlLinq`)**: Traverses `XDocument`, `XElement`, and `XNode` trees directly through public node/attribute pointers (`FirstNode`, `NextNode`, `Parent`, `FirstAttribute`, `NextAttribute`) with **`0 B`** iterator overhead, pooled `InDocumentOrder` sorting, and snapshot-safe `Remove()`.

---

### LINQ to Objects

#### Pipelines, Set Operators & Type Conversions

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
| `SkipLast` (`SequenceInfo`) | — | — | — | — | — | — / — |
| `DefaultIfEmpty` | — | — | — | — | — | — / — |
| `DistinctBy` | — | — | — | — | — | — / — |
| `UnionBy` | — | — | — | — | — | — / — |
| `Intersect` | — | — | — | — | — | — / — |
| `Where` + `Count` | — | — | — | — | — | — / — |

#### Aggregations, Joins, Grouping & Materialization

| Scenario | N | Manual Loop | System.Linq | VeloLinq | Speedup vs System.Linq | Allocated (Sys / Velo) |
|---|---:|---:|---:|---:|---:|---:|
| `SortedMin` (`SequenceInfo`) | — | — | — | — | — | — / — |
| `LongCount` (`SequenceInfo`) | — | — | — | — | — | — / — |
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

### Parallel LINQ (PLINQ)

| Scenario | N | System.Linq.Parallel | VeloLinq PLINQ | Speedup | Allocated (Sys / Velo) |
|---|---:|---:|---:|---:|---:|
| `Where` + `Select` + `Sum` (delegate & struct) | — | — | — | — | — / — |
| `Where` + `ToArray` | — | — | — | — | — / — |
| `OrderBy` | — | — | — | — | — / — |
| `Distinct` + `GroupBy` | — | — | — | — | — / — |
| `HeavyCompute` | — | — | — | — | — / — |
| `Zip` (`AsOrdered`) | — | — | — | — | — / — |
| `Join` | — | — | — | — | — / — |
| `Aggregate` (seed factory) | — | — | — | — | — / — |
| `Min` + `Max` | — | — | — | — | — / — |

---

### LINQ to XML (`XmlLinq`)

| Scenario | N | System.Xml.Linq | VeloLinq XmlLinq | Speedup | Allocated (Sys / Velo) |
|---|---:|---:|---:|---:|---:|
| `Descendants` + `Where` + `Count` (delegate & struct) | — | — | — | — | — / — |
| `Elements` + `Attributes` + `Sum` | — | — | — | — | — / — |
| `InDocumentOrder` + `Count` (`SequenceInfo`) | — | — | — | — | — / — |

---

## Examples

### Shared models & imports

```csharp
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Xml.Linq;
using VeloLinq.Extensions;
using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

public sealed record Employee(int Id, string Name, string Department, decimal Salary);
public sealed record Customer(int Id, string Name);
public sealed record Order(int Id, int CustomerId, decimal Total);
public sealed record Sale(string Department, decimal Amount);
```

### 1. LINQ to Objects — Arrays, Lists & Struct Functors

```csharp
int[] numbers = [1, 2, 3, 4, 5, 6];

int[] doubledEvens = numbers
    .AsVelo()
    .Where(n => n % 2 == 0)
    .Select(n => n * 10)
    .ToArray(); // [20, 40, 60]

// Zero-allocation struct functors for hot paths
public readonly struct IsEven : IPredicate<int>
{
    public bool Invoke(int value) => value % 2 == 0;
}

public readonly struct MultiplyByTen : ISelector<int, int>
{
    public int Invoke(int value) => value * 10;
}

int sum = numbers
    .AsVelo()
    .Where(new IsEven())
    .Select(VeloSelector.Create<int, int, MultiplyByTen>(new MultiplyByTen()))
    .Sum(); // 120
```

### 2. LINQ to Objects — `ReadOnlySpan<T>`, Factories, Joins & Grouping

```csharp
ReadOnlySpan<int> span = stackalloc int[] { 1, 2, 3, 4, 5, 6 };
int evenSum = span.AsVelo().Where(n => n % 2 == 0).Select(n => n * 2).Sum(); // 24

int[] stepped = VeloExtensions.Sequence(0, 10, 2).ToArray(); // [0, 2, 4, 6, 8, 10]
int[][] chunks = numbers.AsVelo().Chunk(2).ToArray();          // [[1, 2], [3, 4], [5, 6]]

Employee[] ordered = employees
    .AsVelo()
    .OrderBy(e => e.Department)
    .ThenByDescending(e => e.Salary)
    .ToArray();

var leftRows = customers
    .AsVelo()
    .LeftJoin(orders, c => c.Id, o => o.CustomerId)
    .Select(match => new { Customer = match.Outer.Name, OrderId = match.Inner?.Id })
    .ToArray();

KeyValuePair<string, decimal>[] totalsByDept = sales
    .AsVelo()
    .AggregateBy(s => s.Department, 0m, (acc, s) => acc + s.Amount)
    .ToArray();
```

### 3. Parallel LINQ (PLINQ)

```csharp
int[] largeNumbers = Enumerable.Range(1, 100_000).ToArray();

long evenDoubledSum = largeNumbers
    .AsVeloParallel()
    .Where(new IsEven())
    .Select(VeloSelector.Create<int, int, MultiplyByTen>(new MultiplyByTen()))
    .Sum();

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

OrderablePartitioner<int> partitioner = Partitioner.Create(largeNumbers, loadBalance: true);
int[] partitioned = partitioner
    .AsVeloParallel()
    .AsOrdered()
    .Where(static x => x % 100 == 0)
    .ToArray();

var bag = new ConcurrentBag<int>();
VeloParallel.Range(1, 100).ForAll(bag.Add);

int[] sequentialTail = largeNumbers
    .AsVeloParallel()
    .AsOrdered()
    .Where(static x => x % 10 == 0)
    .AsSequential()
    .Take(3)
    .ToArray(); // [10, 20, 30]
```

### 4. LINQ to XML (`XmlLinq`)

```csharp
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

## Roadmap

* **Ongoing Stability & Bug Fixes**: Address edge cases reported by real-world workloads and maintain strict behavioral parity across sequential, parallel, and XML operators.
* **Performance & Memory Optimizations**: Reduce allocation overhead in high-cardinality parallel joins, add SIMD-accelerated numeric reductions, and refine hot-path JIT inlining.
* **Multi-Target Validation**: Expand automated testing and benchmark verification across `.NET 9`, `.NET 10`, and `.NET 11`.
* **Developer Experience**: Improve XML documentation, diagnostics, and ergonomics for custom value-type functors.
