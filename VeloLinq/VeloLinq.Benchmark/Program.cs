using BenchmarkDotNet.Running;
using VeloLinq.Benchmark.Benchmarks.Pipelines;

BenchmarkSwitcher.FromAssembly(typeof(ArrayPipelineBenchmarks).Assembly).Run(args);