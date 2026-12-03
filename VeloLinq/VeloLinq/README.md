# VeloLinq

**VeloLinq** is a high-performance, low-allocation **LINQ to Objects**, **Parallel LINQ (PLINQ)**, and **LINQ to XML (`XmlLinq`)** library for **.NET 11**, built on value-type (`struct` / `ref struct`) sequences, struct enumerators, `ArrayPool<T>` buffers, and structural metadata (`SequenceInfo`).

- **Current**: Full `System.Linq.Enumerable`, `System.Linq.ParallelEnumerable` (PLINQ), and `System.Xml.Linq` (LINQ to XML) API & overload parity for `T[]`, `List<T>`, `IEnumerable<T>`, `IEnumerable`, `ReadOnlySpan<T>`, `Partitioner<T>`/`OrderablePartitioner<T>`, `XContainer`/`XElement`/`XNode`, and sequence factories (`Range`, `Repeat`, `Empty`, `Sequence`, `InfiniteSequence`, `VeloParallel`, `VeloXml`).
- **Planned**: ...

## Quick Start

```csharp
using VeloLinq.Extensions;

int[] numbers = [1, 2, 3, 4, 5, 6];

int[] result = numbers
    .AsVelo()
    .Where(n => n % 2 == 0)
    .Select(n => n * 10)
    .ToArray(); // [20, 40, 60]
```

### Zero-Allocation Struct Functors

Implement `IPredicate<T>` and `ISelector<T, TResult>` as `readonly struct`s on hot paths so the JIT can inline them without delegate overhead:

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

int sum = numbers
    .AsVelo()
    .Where(new IsEven())
    .Select(VeloSelector.Create<int, int, MultiplyByTen>(new MultiplyByTen()))
    .Sum(); // 120
```

### `ReadOnlySpan<T>` Pipelines

```csharp
ReadOnlySpan<int> span = stackalloc int[] { 1, 2, 3, 4, 5, 6 };

int evenSum = span
    .AsVelo()
    .Where(n => n % 2 == 0)
    .Select(n => n * 2)
    .Sum(); // 24
```

### Grouping, Keyed Aggregations & Outer Joins

```csharp
var counts = sales.AsVelo().CountBy(s => s.Department).ToArray();
var totals = sales.AsVelo().AggregateBy(s => s.Department, 0m, (acc, s) => acc + s.Amount).ToArray();

var leftRows = customers
    .AsVelo()
    .LeftJoin(orders, c => c.Id, o => o.CustomerId)
    .Select(m => new { Customer = m.Outer.Name, OrderId = m.Inner?.Id })
    .ToArray();
```

### `IEnumerable<T>` Interop

```csharp
IEnumerable<int> deferred = numbers.AsVelo().Where(n => n > 3).AsEnumerable();
```

### Parallel LINQ (PLINQ)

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

### LINQ to XML (`XmlLinq`)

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

## Benchmark Highlights (`N = 100,000`, `ShortRun`, .NET 11)

| Scenario | System.Linq | VeloLinq | Speedup | Allocated (Sys / Velo) |
|---|---:|---:|---:|---:|
| `Select` + `Sum` | 216,920 ns | **47,010 ns** | **4.61×** | 48 B / **0 B** |
| `Zip` | 509,222 ns | **100,011 ns** | **5.09×** | 160 B / **0 B** |
| `Zip` (3 sequences) | 1,143,290 ns | **423,902 ns** | **2.70×** | 208 B / **0 B** |
| `OfType<T>` | 434,307 ns | **98,380 ns** | **4.41×** | 80 B / **0 B** |
| `Cast<T>` | 335,872 ns | **94,775 ns** | **3.54×** | 80 B / **0 B** |
| `Index` | 883,519 ns | **325,010 ns** | **2.72×** | 96 B / **0 B** |
| `Skip` + `Take` + `Sum` | 256.8 ns | **104.7 ns** | **2.45×** | 96 B / **0 B** |
| `DistinctBy` | 562,914 ns | **268,874 ns** | **2.09×** | 6,024 B / **6,000 B** |
| `Join` | 845.1 ms | **555.9 ms** | **1.52×** | 1,587.7 KB / 1,591.5 KB |
| `SkipLast` (`SequenceInfo`) | 343,078 ns | **2.05 ns** | **O(1)** | 136 B / **0 B** |
| `SortedMin` (`SequenceInfo`) | 3,917 ns | **1.77 ns** | **O(1)** | 0 B / **0 B** |
| PLINQ `Zip` (`AsOrdered`) | 96,440 ns | **40,160 ns** | **2.40×** | 7.75 KB / **1.08 KB** |
| PLINQ `Min` + `Max` | 100,002 ns | **54,587 ns** | **1.83×** | 13.73 KB / **2.18 KB** |
| PLINQ `Aggregate` | 139,025 ns | **105,671 ns** | **1.32×** | 7.24 KB / **1.05 KB** |
| XML `Descendants` + `Count` (`N = 1,000`) | 21,730 ns | **15,050 ns** | **1.44×** | 80 B / **0 B** |
| XML `InDocumentOrder` + `Count` (`N = 2,000`) | 39,506,351 ns | **1.27 ns** | **O(1)** | 16,144 B / **0 B** |

Full documentation, examples, and benchmark suite: [github.com/MsiGrib/VeloLinq](https://github.com/MsiGrib/VeloLinq).
