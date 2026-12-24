# ghlearning-lookup-performance-sample

![Benchmark](https://img.shields.io/badge/Benchmark-DotNet-blue)

[English](README.md) | **繁體中文**

以 [BenchmarkDotNet](https://benchmarkdotnet.org/) 撰寫的主控台應用程式，比較在 .NET 中建立父子選單樹的兩種方式：

- `Foreach + Where`：對每個根節點，用 `Where` 掃描整個清單找出子節點。
- `LINQ ToLookup`：先用 `ToLookup` 依父節點分組一次，再以 key 查詢子節點。

## 專案結構

```
src/GHLearning.LookupPerformanceSample
├── Benchmarks
│   └── MenuBenchmark.cs   # [MemoryDiagnoser]，[Params] RootCount = 100/1000/5000、ChildPerRoot = 10/50
├── Models
│   └── Menu.cs
├── Services
│   └── MenuBuilder.cs     # GenerateMenus、BuildWithForeach、BuildWithLookup
└── Program.cs             # BenchmarkRunner.Run<MenuBenchmark>()
```

根命名空間為 `GHLearning.LookupPerformanceSample`。

## 使用方法

1. 安裝 [.NET 11 SDK](https://dotnet.microsoft.com/download)。
2. 以 Release 模式執行 Benchmark：

```bash
dotnet run -c Release --project src/GHLearning.LookupPerformanceSample
```

3. 結果存放於 `BenchmarkDotNet.Artifacts/results/`：

* CSV：`MenuBenchmark-report.csv`
* Markdown：`MenuBenchmark-report-github.md`
* HTML：`MenuBenchmark-report.html`

## 效能比較

以下數據為先前在 .NET 10 上量測的結果；請自行重新執行 Benchmark，取得您機器與執行環境的數據。

### RootCount = 5000, ChildPerRoot = 50

| Method        |     Mean |   StdDev | Memory Alloc |
| ------------- | -------: | -------: | ------------ |
| Foreach_Where |  5.038 s |    89 ms | 781 KB       |
| ToLookup      | 4.347 ms | 0.114 ms | 6.468 MB     |

> **結論**：`ToLookup` 在大資料量下速度明顯優於 `Foreach + Where`，但會增加記憶體消耗。

### RootCount = 1000, ChildPerRoot = 50

| Method        |       Mean |   StdDev | Memory Alloc |
| ------------- | ---------: | -------: | ------------ |
| Foreach_Where |  97.415 ms | 1.943 ms | 156 KB       |
| ToLookup      | 673.213 us | 11.35 us | 1.275 MB     |

### 該次量測的系統資訊

* OS：Windows 11 25H2
* CPU：12th Gen Intel Core i7-12700（20 logical cores）
* .NET SDK：10.0.102
* Runtime：.NET 10.0.2, x64 RyuJIT

## 結論

* 小資料量：`ToLookup` 與 `Foreach + Where` 差異不大。
* 大資料量：`ToLookup` 顯著更快（`Foreach + Where` 為 O(n²)），但記憶體使用增加。
* 請依資料量與資源限制選擇最適合的方式。

## 參考

* [BenchmarkDotNet 官方文件](https://benchmarkdotnet.org/)
* [Enumerable.ToLookup](https://learn.microsoft.com/zh-tw/dotnet/api/system.linq.enumerable.tolookup)

## 給 AI agent

儲存庫慣例與指令請見 [AGENTS.md](AGENTS.md)。
