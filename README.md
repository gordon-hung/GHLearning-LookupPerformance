# GHLearning.LookupPerformance

![Benchmark](https://img.shields.io/badge/Benchmark-DotNet-blue)

`GHLearning.LookupPerformance` 用於測試不同集合操作方式在 .NET 10 下的效能差異，主要比較：

- `Foreach + Where`
- `LINQ ToLookup`

---

## 專案結構

```

GHLearning.LookupPerformance
├── Benchmarks
│   └── MenuBenchmark.cs
├── Models
│   └── Menu.cs
├── Services
│   └── MenuBuilder.cs
└── Program.cs

````

---

## 使用方法

1. 安裝 [.NET 10 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0)  
2. 執行 Benchmark：

```bash
dotnet run -c Release
````

3. 結果存放於：

```
BenchmarkDotNet.Artifacts/results/
```

* CSV: `MenuBenchmark-report.csv`
* Markdown: `MenuBenchmark-report-github.md`
* HTML: `MenuBenchmark-report.html`

---

## 效能比較

### RootCount = 5000, ChildPerRoot = 50

| Method        |     Mean |   StdDev | Memory Alloc |
| ------------- | -------: | -------: | ------------ |
| Foreach_Where |  5.038 s |    89 ms | 781 KB       |
| ToLookup      | 4.347 ms | 0.114 ms | 6.468 MB     |

> **結論**：`ToLookup` 在大資料量下速度明顯優於 `Foreach + Where`，但會增加記憶體消耗。

---

### RootCount = 1000, ChildPerRoot = 50

| Method        |       Mean |   StdDev | Memory Alloc |
| ------------- | ---------: | -------: | ------------ |
| Foreach_Where |  97.415 ms | 1.943 ms | 156 KB       |
| ToLookup      | 673.213 us | 11.35 us | 1.275 MB     |

---

## 系統資訊

* OS: Windows 11 25H2
* CPU: 12th Gen Intel Core i7-12700 (20 logical cores)
* .NET SDK: 10.0.102
* Runtime: .NET 10.0.2, x64 RyuJIT

---

## 結論

* 小資料量：`ToLookup` 與 `Foreach + Where` 差異不大
* 大資料量：`ToLookup` 顯著更快，但記憶體使用增加
* 適合根據資料量與資源限制選擇最佳操作方式

---

## 參考

* [BenchmarkDotNet 官方文件](https://benchmarkdotnet.org/)
* [.NET LINQ ToLookup](https://learn.microsoft.com/en-us/dotnet/api/system.linq.tolookup)


---

