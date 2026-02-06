using BenchmarkDotNet.Attributes;

using GHLearning_DotNet_Lookup_Performance.Models;
using GHLearning_DotNet_Lookup_Performance.Services;

namespace GHLearning_DotNet_Lookup_Performance.Benchmarks;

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