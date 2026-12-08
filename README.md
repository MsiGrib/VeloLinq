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

### Performance Overview

A comparison of three implementations: **Velo**, **System LINQ** and **Manual**.
Lower execution time is better. `—` means the implementation was not benchmarked in that scenario.

| Workload | Velo | System | Manual | Result |
|:--|--:|--:|--:|:--|
| XML · N = 2,000 | **1.261 ns** | 39.043 ms | — | ⚠️ Verify |
| PLINQ Unordered · N = 100K | **152.982 µs** | 302.692 µs | — | 🟢 Velo 1.98× faster |
| PLINQ Ordered · N = 100K | **189.658 µs** | 1.346 ms | — | 🟢 Velo 7.10× faster |
| Materialization · N = 1M | 2.350 ms | **2.279 ms** | 2.296 ms | 🟡 Near parity |
| Aggregations · N = 1M | 351.046 µs | **67.895 µs** | 424.364 µs | 🟡 System wins |
| Zip · N = 100K | **99.789 µs** | 506.007 µs | — | 🟢 Velo 5.07× faster |
| Chunk · N = 100K | 102.129 µs | **30.213 µs** | — | 🔴 System wins |

#### Relative Performance

**Parallel LINQ · N = 100,000**

```text
Unordered
System  ████████████████████  302.7 µs
Velo    ██████████░░░░░░░░░░  153.0 µs

Ordered
System  ████████████████████  1.346 ms
Velo    ███░░░░░░░░░░░░░░░░░  189.7 µs
```

**Array Materialization · N = 1,000,000**

```text
System LINQ   2.279 ms   (fastest)
Manual For    2.296 ms   (+0.7%)
Velo          2.350 ms   (+3.1%)
```

All three implementations converge at large input sizes.
Velo also matches Manual in allocated bytes.

**Aggregations · N = 1,000,000**

```text
System LINQ   ███░░░░░░░░░░░░░░░░░  67.9 µs
Velo          █████████████████░░░  351.0 µs
Manual For    ████████████████████  424.4 µs
```

Velo is approximately 1.21× faster than Manual, while System LINQ remains the fastest implementation.

**Sequence Operations · N = 100,000**

```text
Zip
System  ████████████████████  506.0 µs
Velo    ████░░░░░░░░░░░░░░░░   99.8 µs

Chunk
System  ██████░░░░░░░░░░░░░░   30.2 µs
Velo    ████████████████████  102.1 µs
```

#### Allocation Highlights

| Workload | Comparison | Result |
|:--|:--|:--|
| PLINQ | Velo vs System | 75–99.7% fewer allocations |
| Materialization | Velo vs Manual | Identical allocated bytes at every input size |
| Zip | Velo vs System | 0 B vs 160 B |
| Aggregations | All implementations | 0 B allocated |

#### Key Takeaways

- **Velo excels at parallel execution.** Ordered PLINQ is up to 217× faster at small inputs and 7.1× faster at 100K elements.
- **Velo delivers excellent Zip performance.** Approximately 5× faster with zero allocations.
- **Materialization is competitive.** Velo approaches both System LINQ and Manual at large input sizes.
- **Aggregations need optimization.** Velo is consistently faster than Manual, but System LINQ is substantially faster.
- **Chunk remains an optimization opportunity.** System LINQ is approximately 3× faster.

---

### LINQ to XML

| Method        | N    | Mean              | Error          | StdDev        | Ratio | Gen0   | Allocated | Alloc Ratio |
|-------------- |----- |------------------:|---------------:|--------------:|------:|-------:|----------:|------------:|
| SystemXmlLinq | 100  |     24,726.714 ns |     53.6185 ns |    44.7739 ns | 1.000 | 0.4272 |     944 B |        1.00 |
| VeloXml       | 100  |          1.258 ns |      0.0011 ns |     0.0009 ns | 0.000 |      - |         - |        0.00 |
|               |      |                   |                |               |       |        |           |             |
| SystemXmlLinq | 2000 | 39,043,071.795 ns | 12,691.1562 ns | 9,908.4200 ns | 1.000 |      - |   16144 B |        1.00 |
| VeloXml       | 2000 |          1.261 ns |      0.0040 ns |     0.0031 ns | 0.000 |      - |         - |        0.00 |

### Parallel LINQ (PLINQ)

| Method               | N      | Mean           | Error        | StdDev        | Ratio | RatioSD | Gen0     | Gen1     | Gen2     | Allocated | Alloc Ratio |
|--------------------- |------- |---------------:|-------------:|--------------:|------:|--------:|---------:|---------:|---------:|----------:|------------:|
| SystemPlinqUnordered | 100    |     8,014.1 ns |     33.51 ns |      29.71 ns |  1.00 |    0.00 |   3.6163 |        - |        - |    7392 B |        1.00 |
| VeloPlinqUnordered   | 100    |       374.6 ns |      1.63 ns |       1.37 ns |  0.05 |    0.00 |   0.0801 |        - |        - |     168 B |        0.02 |
| SystemPlinqOrdered   | 100    |    61,647.2 ns |  1,207.34 ns |   1,070.28 ns |  7.69 |    0.13 |  47.3633 |        - |        - |   65162 B |        8.82 |
| VeloPlinqOrdered     | 100    |       283.7 ns |      2.15 ns |       1.90 ns |  0.04 |    0.00 |   0.0801 |        - |        - |     168 B |        0.02 |
|                      |        |                |              |               |       |         |          |          |          |           |             |
| SystemPlinqUnordered | 1000   |    10,959.8 ns |    131.78 ns |     116.82 ns |  1.00 |    0.00 |   6.0272 |        - |        - |   12233 B |        1.00 |
| VeloPlinqUnordered   | 1000   |    17,021.6 ns |     68.47 ns |      64.05 ns |  1.55 |    0.02 |   1.2207 |        - |        - |    2489 B |        0.20 |
| SystemPlinqOrdered   | 1000   |    73,234.2 ns |    973.66 ns |     813.05 ns |  6.68 |    0.10 |  47.8516 |        - |        - |   78539 B |        6.42 |
| VeloPlinqOrdered     | 1000   |    25,699.4 ns |     45.07 ns |      39.95 ns |  2.35 |    0.02 |   1.5259 |        - |        - |    3071 B |        0.25 |
|                      |        |                |              |               |       |         |          |          |          |           |             |
| SystemPlinqUnordered | 10000  |    34,262.5 ns |    435.82 ns |     363.93 ns |  1.00 |    0.00 |  39.0625 |        - |        - |   71223 B |        1.00 |
| VeloPlinqUnordered   | 10000  |    22,632.3 ns |    107.43 ns |      95.23 ns |  0.66 |    0.01 |   7.3547 |        - |        - |   14348 B |        0.20 |
| SystemPlinqOrdered   | 10000  |   148,047.2 ns |  2,054.17 ns |   1,603.76 ns |  4.32 |    0.06 | 138.6719 |  14.8926 |        - |  246993 B |        3.47 |
| VeloPlinqOrdered     | 10000  |    33,170.5 ns |    201.45 ns |     168.22 ns |  0.97 |    0.01 |   7.5684 |        - |        - |   14918 B |        0.21 |
|                      |        |                |              |               |       |         |          |          |          |           |             |
| SystemPlinqUnordered | 100000 |   302,692.2 ns |  5,825.17 ns |   6,708.27 ns |  1.00 |    0.00 | 191.8945 |  75.6836 |  41.5039 |  536008 B |        1.00 |
| VeloPlinqUnordered   | 100000 |   152,982.2 ns |  2,691.58 ns |   4,110.32 ns |  0.51 |    0.02 |  41.5039 |  41.5039 |  41.5039 |  134109 B |        0.25 |
| SystemPlinqOrdered   | 100000 | 1,346,318.1 ns | 38,171.53 ns | 111,348.16 ns |  4.45 |    0.38 | 494.1406 | 392.5781 | 123.0469 | 2220106 B |        4.14 |
| VeloPlinqOrdered     | 100000 |   189,658.3 ns |  1,506.84 ns |   1,335.77 ns |  0.63 |    0.01 |  41.5039 |  41.5039 |  41.5039 |  134682 B |        0.25 |

### Array Materialization

| Method            | N       | Mean            | Error         | StdDev        | Ratio | Gen0     | Gen1     | Gen2     | Allocated | Alloc Ratio |
|------------------ |-------- |----------------:|--------------:|--------------:|------:|---------:|---------:|---------:|----------:|------------:|
| ManualFor         | 10      |        13.47 ns |      0.071 ns |      0.059 ns |  1.00 |   0.0497 |        - |        - |     104 B |        1.00 |
| SystemLinqToArray | 10      |        21.73 ns |      0.078 ns |      0.073 ns |  1.61 |   0.0727 |        - |        - |     152 B |        1.46 |
| VeloToArray       | 10      |        27.24 ns |      0.040 ns |      0.033 ns |  2.02 |   0.0497 |        - |        - |     104 B |        1.00 |
|                   |         |                 |               |               |       |          |          |          |           |             |
| ManualFor         | 100     |       108.54 ns |      0.373 ns |      0.311 ns |  1.00 |   0.3941 |        - |        - |     824 B |        1.00 |
| SystemLinqToArray | 100     |       117.38 ns |      0.091 ns |      0.071 ns |  1.08 |   0.4170 |        - |        - |     872 B |        1.06 |
| VeloToArray       | 100     |       221.53 ns |      1.025 ns |      0.909 ns |  2.04 |   0.3939 |        - |        - |     824 B |        1.00 |
|                   |         |                 |               |               |       |          |          |          |           |             |
| ManualFor         | 1000    |       967.65 ns |      2.711 ns |      2.404 ns |  1.00 |   3.8452 |        - |        - |    8024 B |        1.00 |
| SystemLinqToArray | 1000    |       971.25 ns |      1.297 ns |      1.150 ns |  1.00 |   3.8605 |        - |        - |    8072 B |        1.01 |
| VeloToArray       | 1000    |     1,151.88 ns |      4.554 ns |      4.260 ns |  1.19 |   3.8452 |        - |        - |    8024 B |        1.00 |
|                   |         |                 |               |               |       |          |          |          |           |             |
| ManualFor         | 10000   |     9,162.70 ns |     22.440 ns |     18.738 ns |  1.00 |  37.0331 |        - |        - |   80024 B |        1.00 |
| SystemLinqToArray | 10000   |     9,159.64 ns |     20.186 ns |     15.760 ns |  1.00 |  38.4521 |        - |        - |   80072 B |        1.00 |
| VeloToArray       | 10000   |    11,340.30 ns |     35.998 ns |     31.912 ns |  1.24 |  37.0331 |        - |        - |   80024 B |        1.00 |
|                   |         |                 |               |               |       |          |          |          |           |             |
| ManualFor         | 100000  |   305,420.94 ns |  3,402.787 ns |  3,016.482 ns |  1.00 | 249.5117 | 249.5117 | 249.5117 |  800180 B |        1.00 |
| SystemLinqToArray | 100000  |   305,503.87 ns |  1,427.441 ns |  1,335.229 ns |  1.00 | 249.5117 | 249.5117 | 249.5117 |  800228 B |        1.00 |
| VeloToArray       | 100000  |   318,750.33 ns |  2,207.012 ns |  1,956.459 ns |  1.04 | 249.5117 | 249.5117 | 249.5117 |  800180 B |        1.00 |
|                   |         |                 |               |               |       |          |          |          |           |             |
| ManualFor         | 1000000 | 2,295,717.24 ns | 12,895.019 ns | 11,431.099 ns |  1.00 | 496.0938 | 496.0938 | 496.0938 | 8000322 B |        1.00 |
| SystemLinqToArray | 1000000 | 2,279,367.58 ns | 13,853.055 ns | 11,567.928 ns |  0.99 | 496.0938 | 496.0938 | 496.0938 | 8000370 B |        1.00 |
| VeloToArray       | 1000000 | 2,349,623.62 ns | 10,861.791 ns |  9,070.088 ns |  1.02 | 496.0938 | 496.0938 | 496.0938 | 8000322 B |        1.00 |

### Aggregation Operations

| Method     | N       | Mean           | Error         | StdDev         | Ratio | RatioSD | Allocated | Alloc Ratio |
|----------- |-------- |---------------:|--------------:|---------------:|------:|--------:|----------:|------------:|
| ManualFor  | 10      |       5.534 ns |     0.0066 ns |      0.0058 ns |  1.00 |    0.00 |         - |          NA |
| SystemLinq | 10      |       5.892 ns |     0.0117 ns |      0.0104 ns |  1.06 |    0.00 |         - |          NA |
| VeloLinq   | 10      |       4.560 ns |     0.0256 ns |      0.0214 ns |  0.82 |    0.00 |         - |          NA |
|            |         |                |               |                |       |         |           |             |
| ManualFor  | 100     |      49.120 ns |     0.1554 ns |      0.1453 ns |  1.00 |    0.00 |         - |          NA |
| SystemLinq | 100     |      11.001 ns |     0.0084 ns |      0.0070 ns |  0.22 |    0.00 |         - |          NA |
| VeloLinq   | 100     |      44.864 ns |     0.8911 ns |      0.9535 ns |  0.91 |    0.02 |         - |          NA |
|            |         |                |               |                |       |         |           |             |
| ManualFor  | 1000    |     403.740 ns |     0.7989 ns |      0.7473 ns |  1.00 |    0.00 |         - |          NA |
| SystemLinq | 1000    |      63.382 ns |     0.2011 ns |      0.1783 ns |  0.16 |    0.00 |         - |          NA |
| VeloLinq   | 1000    |     301.147 ns |     5.8024 ns |      7.3382 ns |  0.75 |    0.02 |         - |          NA |
|            |         |                |               |                |       |         |           |             |
| ManualFor  | 10000   |   3,939.100 ns |     8.7069 ns |      7.2706 ns |  1.00 |    0.00 |         - |          NA |
| SystemLinq | 10000   |     614.126 ns |     1.1116 ns |      0.9854 ns |  0.16 |    0.00 |         - |          NA |
| VeloLinq   | 10000   |   3,106.664 ns |    56.3753 ns |     52.7335 ns |  0.79 |    0.01 |         - |          NA |
|            |         |                |               |                |       |         |           |             |
| ManualFor  | 100000  |  39,128.427 ns |   110.8422 ns |     98.2587 ns |  1.00 |    0.00 |         - |          NA |
| SystemLinq | 100000  |   6,044.879 ns |     7.9911 ns |      7.0839 ns |  0.15 |    0.00 |         - |          NA |
| VeloLinq   | 100000  |  38,324.453 ns |   354.0651 ns |    331.1927 ns |  0.98 |    0.01 |         - |          NA |
|            |         |                |               |                |       |         |           |             |
| ManualFor  | 1000000 | 424,363.637 ns | 1,645.2257 ns |  1,458.4497 ns |  1.00 |    0.00 |         - |          NA |
| SystemLinq | 1000000 |  67,895.150 ns | 1,321.7150 ns |  1,671.5464 ns |  0.16 |    0.00 |         - |          NA |
| VeloLinq   | 1000000 | 351,045.782 ns | 6,939.6134 ns | 17,913.3596 ns |  0.83 |    0.04 |         - |          NA |

### Sequence Operations (Zip & Chunk)

| Method      | N      | Mean          | Error      | StdDev     | Ratio | Gen0     | Allocated | Alloc Ratio |
|------------ |------- |--------------:|-----------:|-----------:|------:|---------:|----------:|------------:|
| SystemZip   | 100    |     552.31 ns |   2.201 ns |   2.059 ns |  1.00 |   0.0763 |     160 B |        1.00 |
| VeloZip     | 100    |     115.50 ns |   0.389 ns |   0.325 ns |  0.21 |        - |         - |        0.00 |
| SystemChunk | 100    |      44.05 ns |   0.170 ns |   0.142 ns |  0.08 |   0.2334 |     488 B |        3.05 |
| VeloChunk   | 100    |     125.46 ns |   0.507 ns |   0.450 ns |  0.23 |   0.4590 |     960 B |        6.00 |
|             |        |               |            |            |       |          |           |             |
| SystemZip   | 1000   |   5,104.97 ns |   1.177 ns |   0.919 ns |  1.00 |   0.0763 |     160 B |        1.00 |
| VeloZip     | 1000   |   1,011.28 ns |   2.367 ns |   2.214 ns |  0.20 |        - |         - |        0.00 |
| SystemChunk | 1000   |     306.93 ns |   2.139 ns |   1.896 ns |  0.06 |   2.0351 |    4256 B |       26.60 |
| VeloChunk   | 1000   |   1,054.99 ns |   2.467 ns |   2.308 ns |  0.21 |   2.2602 |    4728 B |       29.55 |
|             |        |               |            |            |       |          |           |             |
| SystemZip   | 10000  |  50,782.20 ns | 124.992 ns | 116.917 ns |  1.00 |   0.0610 |     160 B |        1.00 |
| VeloZip     | 10000  |   9,992.27 ns |  50.456 ns |  47.196 ns |  0.20 |        - |         - |        0.00 |
| SystemChunk | 10000  |   2,960.49 ns |  19.871 ns |  18.588 ns |  0.06 |  20.0653 |   41960 B |      262.25 |
| VeloChunk   | 10000  |   8,570.39 ns |  42.166 ns |  41.413 ns |  0.17 |  20.2789 |   42432 B |      265.20 |
|             |        |               |            |            |       |          |           |             |
| SystemZip   | 100000 | 506,006.69 ns | 960.726 ns | 851.659 ns |  1.00 |        - |     160 B |        1.00 |
| VeloZip     | 100000 |  99,789.42 ns | 148.240 ns | 138.664 ns |  0.20 |        - |         - |        0.00 |
| SystemChunk | 100000 |  30,212.72 ns | 238.873 ns | 223.442 ns |  0.06 | 200.2563 |  418832 B |    2,617.70 |
| VeloChunk   | 100000 | 102,129.24 ns | 453.360 ns | 424.073 ns |  0.20 | 200.4395 |  419304 B |    2,620.65 |

### Benchmark Environment

- **BenchmarkDotNet:** `0.16.0-preview.2`
- **Operating system:** Windows 11 (`10.0.26300.9974`)
- **CPU:** AMD Ryzen 5 5500U with Radeon Graphics, 6 physical cores / 12 logical processors
- **Runtime:** .NET 11.0.0, X64 RyuJIT (`x86-64-v3`)
- **SDK:** .NET SDK 11.0.100
- **Job:** `DefaultJob`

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

# Roadmap

* Optimization and acceleration
* Finding and fixing errors