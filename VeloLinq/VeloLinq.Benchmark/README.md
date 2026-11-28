# VeloLinq.Benchmark

BenchmarkDotNet-сравнение ручных циклов, System.Linq и VeloLinq.

## Размеры входных данных

Все benchmark-классы используют размеры: `10`, `100`, `1_000`, `10_000`, `100_000`, `1_000_000`.

## Сценарии

- `Aggregations/CountBenchmarks` — Count.
- `Aggregations/SumBenchmarks` — Sum без Where/Select.
- `Aggregations/MinBenchmarks` — Min и вариант с метаданными сортировки.
- `Aggregations/MaxBenchmarks` — Max; для Velo используется прямой обход через Velo enumerator, чтобы не подменить отсутствующий отдельный терминал `Max` вызовом System.Linq.
- `Pipelines/WhereCountBenchmarks` — Where → Count.
- `Pipelines/SelectSumBenchmarks` — Select → Sum.
- `Pipelines/ArrayPipelineBenchmarks` — Where → Select → Sum.
- `Materialization/ArrayMaterializationBenchmarks` — Where → Select → ToArray.
- `Materialization/SelectToArrayBenchmarks` — Select → ToArray.

## Запуск

Запустить все suites:

```bash
dotnet run --project VeloLinq.Benchmark -c Release
```

Запустить один suite:

```bash
dotnet run --project VeloLinq.Benchmark -c Release -- --filter '*WhereCountBenchmarks*'
```

Для первого быстрого smoke-run можно добавить `--job Dry`. Для итоговых измерений запускайте Release-сборку без подключённого отладчика.
