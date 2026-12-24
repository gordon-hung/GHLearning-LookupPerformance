using BenchmarkDotNet.Attributes;

using GHLearning.LookupPerformanceSample.Models;
using GHLearning.LookupPerformanceSample.Services;

namespace GHLearning.LookupPerformanceSample.Benchmarks;

[MemoryDiagnoser]
public class MenuBenchmark
{
    private List<Menu> _menus = null!;

    [Params(100, 1000, 5000)]
    public int RootCount;

    [Params(10, 50)]
    public int ChildPerRoot;

    [GlobalSetup]
    public void Setup()
    {
        _menus = MenuBuilder.GenerateMenus(RootCount, ChildPerRoot);
    }

    [Benchmark]
    public int Foreach_Where()
    {
        return MenuBuilder.BuildWithForeach(_menus);
    }

    [Benchmark]
    public int ToLookup()
    {
        return MenuBuilder.BuildWithLookup(_menus);
    }
}