# VeloLinq.Benchmark

BenchmarkDotNet-сравнение ручных циклов, System.Linq и VeloLinq. Каждый benchmark проверяет результаты всех реализаций в `GlobalSetup` до измерений.

## Размеры входных данных

Все suites используют размеры: `10`, `100`, `1_000`, `10_000`, `100_000`, `1_000_000`.

## Сценарии

- `Aggregations/CountBenchmarks` — Count для массива с известной длиной; ручной baseline использует `Length`, а не заведомо более медленный цикл.
- `Aggregations/SumBenchmarks` — Sum целочисленных значений с checked-семантикой.
- `Aggregations/MinBenchmarks` — Min на детерминированных несортированных данных.
- `Aggregations/SortedMinBenchmarks` — отдельный сценарий для `AssumeSortedAscending`; все варианты работают с одним отсортированным массивом.
- `Aggregations/MaxBenchmarks` — Max на детерминированных несортированных данных через реальный терминал VeloLinq.
- `Aggregations/AverageBenchmarks` — Average.
- `Aggregations/AnyBenchmarks` — Any(predicate), совпадение редкое, проверяется одинаковый предикат.
- `Aggregations/AllBenchmarks` — All(predicate), полный проход при положительных данных.
- `Aggregations/FirstBenchmarks` — First(predicate), одинаковый ранний результат.
- `Aggregations/ContainsBenchmarks` — Contains с отсутствующим значением (полный проход).
- `Aggregations/ElementAtBenchmarks` — ElementAt последнего индекса.
- `Aggregations/LastBenchmarks` — Last.
- `Pipelines/WhereCountBenchmarks` — Where → Count.
- `Pipelines/SelectSumBenchmarks` — Select → Sum.
- `Pipelines/ArrayPipelineBenchmarks` — Where → Select → Sum; сравниваются struct-selector, interface-selector и delegate варианты Velo.
- `Pipelines/SkipTakeSumBenchmarks` — Skip → Take → Sum.
- `Materialization/ArrayMaterializationBenchmarks` — Where → Select → ToArray; ручной вариант делает два прохода для точного выделения массива.
- `Materialization/SelectToArrayBenchmarks` — Select → ToArray.

Данные для основных suites создаются детерминированно, с фиксированным seed. Min/Max используют несортированные значения, а оптимизация отсортированного Min измеряется отдельно.

## Запуск

```bash
dotnet run --project VeloLinq.Benchmark -c Release
```

Отдельный suite:

```bash
dotnet run --project VeloLinq.Benchmark -c Release -- --filter '*SkipTakeSumBenchmarks*'
```

Smoke-run:

```bash
dotnet run --project VeloLinq.Benchmark -c Release -- --job Dry
```

Для итоговых измерений запускайте Release-сборку из терминала без подключённого отладчика. BenchmarkDotNet предупреждение `AttachedDebugger` означает, что результаты лучше перепроверить без debugger.
