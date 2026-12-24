# ghlearning-lookup-performance-sample

![Benchmark](https://img.shields.io/badge/Benchmark-DotNet-blue)

**English** | [繁體中文](README.zh-TW.md)

A [BenchmarkDotNet](https://benchmarkdotnet.org/) console app that compares two ways of building a parent/child menu tree in .NET:

- `Foreach + Where` - for each root, scan the whole list with `Where` to find its children.
- `LINQ ToLookup` - group all items by parent once with `ToLookup`, then look children up by key.

## Project structure

```
src/GHLearning.LookupPerformanceSample
├── Benchmarks
│   └── MenuBenchmark.cs   # [MemoryDiagnoser], [Params] RootCount = 100/1000/5000, ChildPerRoot = 10/50
├── Models
│   └── Menu.cs
├── Services
│   └── MenuBuilder.cs     # GenerateMenus, BuildWithForeach, BuildWithLookup
└── Program.cs             # BenchmarkRunner.Run<MenuBenchmark>()
```

The root namespace is `GHLearning.LookupPerformanceSample`.

## Usage

1. Install the [.NET 11 SDK](https://dotnet.microsoft.com/download).
2. Run the benchmark in Release mode:

```bash
dotnet run -c Release --project src/GHLearning.LookupPerformanceSample
```

3. Results are written to `BenchmarkDotNet.Artifacts/results/`:

* CSV: `MenuBenchmark-report.csv`
* Markdown: `MenuBenchmark-report-github.md`
* HTML: `MenuBenchmark-report.html`

## Results

The numbers below were measured earlier on .NET 10; re-run the benchmark to get figures for your machine and runtime.

### RootCount = 5000, ChildPerRoot = 50

| Method        |     Mean |   StdDev | Memory Alloc |
| ------------- | -------: | -------: | ------------ |
| Foreach_Where |  5.038 s |    89 ms | 781 KB       |
| ToLookup      | 4.347 ms | 0.114 ms | 6.468 MB     |

> `ToLookup` is far faster than `Foreach + Where` on large data sets, at the cost of more memory.

### RootCount = 1000, ChildPerRoot = 50

| Method        |       Mean |   StdDev | Memory Alloc |
| ------------- | ---------: | -------: | ------------ |
| Foreach_Where |  97.415 ms | 1.943 ms | 156 KB       |
| ToLookup      | 673.213 us | 11.35 us | 1.275 MB     |

### Environment of the recorded run

* OS: Windows 11 25H2
* CPU: 12th Gen Intel Core i7-12700 (20 logical cores)
* .NET SDK: 10.0.102
* Runtime: .NET 10.0.2, x64 RyuJIT

## Conclusion

* Small data sets: little difference between `ToLookup` and `Foreach + Where`.
* Large data sets: `ToLookup` is much faster (`Foreach + Where` is O(n²)), but allocates more memory.
* Choose based on data size and resource limits.

## References

* [BenchmarkDotNet documentation](https://benchmarkdotnet.org/)
* [Enumerable.ToLookup](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.tolookup)

## For AI agents

See [AGENTS.md](AGENTS.md) for repository conventions and commands.
