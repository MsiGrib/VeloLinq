# VeloLinq

**VeloLinq** is a high-performance, low-allocation **LINQ to Objects**, **Parallel LINQ (PLINQ)**, and **LINQ to XML (`XmlLinq`)** library for **.NET 9, .NET 10, and .NET 11**, built on value-type (`struct` / `ref struct`) sequences, struct enumerators, `ArrayPool<T>` buffers, Span pipelines, and structural metadata (`SequenceInfo`).

> **Compatibility & Verification**: Compiled for `net9.0`, `net10.0`, and `net11.0`. Verified and benchmarked on **.NET 11.0**.

## Benchmarks

Run the complete benchmark suite locally (`DefaultJob`, `.NET 11.0`):

```powershell
dotnet run -c Release --project VeloLinq/VeloLinq.Benchmark/VeloLinq.Benchmark.csproj -- --full --filter *
```

### Summary

* **LINQ to Objects**: Zero-allocation value-type pipelines (`0 B` on non-materializing chains), `ReadOnlySpan<T>` support, and `O(1)` `SequenceInfo` fast paths.
* **Parallel LINQ (PLINQ)**: `ArrayPool<T>` slice buffering and value-type workers with full `System.Linq.Parallel` API & overload parity.
* **LINQ to XML (`XmlLinq`)**: Zero-allocation tree traversal over `XDocument`/`XElement`/`XNode`, pooled `InDocumentOrder`, and snapshot-safe `Remove()`.

### Results by Area

#### LINQ to Objects

| Scenario | N | System.Linq | VeloLinq | Speedup | Allocated (Sys / Velo) |
|---|---:|---:|---:|---:|---:|
| `Select` + `Sum` | — | — | — | — | — / — |
| `Zip` | — | — | — | — | — / — |
| `OfType<T>` / `Cast<T>` | — | — | — | — | — / — |
| `SkipLast` / `SortedMin` (`SequenceInfo`) | — | — | — | — | — / — |
| `GroupBy` / `Join` / `LeftJoin` | — | — | — | — | — / — |

#### Parallel LINQ (PLINQ)

| Scenario | N | System.Linq.Parallel | VeloLinq PLINQ | Speedup | Allocated (Sys / Velo) |
|---|---:|---:|---:|---:|---:|
| `Where` + `Select` + `Sum` | — | — | — | — | — / — |
| `OrderBy` / `Distinct` + `GroupBy` | — | — | — | — | — / — |
| `Zip` / `Join` | — | — | — | — | — / — |
| `Aggregate` / `Min` + `Max` | — | — | — | — | — / — |

#### LINQ to XML (`XmlLinq`)

| Scenario | N | System.Xml.Linq | VeloLinq XmlLinq | Speedup | Allocated (Sys / Velo) |
|---|---:|---:|---:|---:|---:|
| `Descendants` + `Where` + `Count` | — | — | — | — | — / — |
| `Elements` + `Attributes` + `Sum` | — | — | — | — | — / — |
| `InDocumentOrder` + `Count` | — | — | — | — | — / — |

## Quick Start

### 1. LINQ to Objects & Struct Functors

```csharp
using VeloLinq.Extensions;
using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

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

ReadOnlySpan<int> span = stackalloc int[] { 1, 2, 3, 4, 5, 6 };
int spanSum = span.AsVelo().Where(n => n % 2 == 0).Sum(); // 12
```

### 2. Parallel LINQ (PLINQ)

```csharp
using System.Collections.Concurrent;
using System.Threading;

long parallelSum = numbers
    .AsVeloParallel()
    .Where(new IsEven())
    .Select(VeloSelector.Create<int, int, MultiplyByTen>(new MultiplyByTen()))
    .Sum();

using var cts = new CancellationTokenSource();
int[] ordered = VeloParallel.Range(1, 50_000)
    .AsOrdered()
    .WithDegreeOfParallelism(Environment.ProcessorCount)
    .WithCancellation(cts.Token)
    .Where(static x => x % 7 == 0)
    .Take(5)
    .ToArray(); // [7, 14, 21, 28, 35]

var bag = new ConcurrentBag<int>();
Partitioner.Create(numbers, loadBalance: true).AsVeloParallel().ForAll(bag.Add);
```

### 3. LINQ to XML (`XmlLinq`)

```csharp
using System.Xml.Linq;

XDocument doc = XDocument.Parse("<catalog><book price='10'/><book price='25'/></catalog>");

int totalPrice = doc.Root!
    .VeloDescendants("book")
    .Attributes("price")
    .Select(static a => int.Parse(a.Value))
    .Sum(); // 35

doc.Root!.VeloDescendants("book").Where(static b => (int)b.Attribute("price")! < 15).Remove();
```

## Roadmap

* Ongoing bug fixes and edge-case hardening across all three LINQ modules.
* Performance and memory optimizations (including SIMD-accelerated reductions and high-cardinality parallel joins).
* Multi-target test and benchmark validation across `.NET 9`, `.NET 10`, and `.NET 11`.

Full repository and benchmark suite: [github.com/MsiGrib/VeloLinq](https://github.com/MsiGrib/VeloLinq).
