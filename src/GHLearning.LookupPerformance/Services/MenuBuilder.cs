using GHLearning_DotNet_Lookup_Performance.Models;

namespace GHLearning_DotNet_Lookup_Performance.Services;

public static class MenuBuilder
{
    public static List<Menu> GenerateMenus(int rootCount, int childPerRoot)
    {
        var menus = new List<Menu>();
        int id = 1;

        for (int r = 0; r < rootCount; r++)
        {
            var rootId = id++;

            menus.Add(new Menu
            {
                Id = rootId,
                Name = $"Root-{rootId}",
                ParentId = null
            });

            for (int c = 0; c < childPerRoot; c++)
            {
                menus.Add(new Menu
                {
                    Id = id++,
                    Name = $"Child-{id}",
                    ParentId = rootId
                });
            }
        }

        return menus;
    }

    // ---------- foreach版本 ----------
    public static int BuildWithForeach(List<Menu> menus)
    {
        int count = 0;

        var roots = menus.Where(x => x.ParentId == null);

        foreach (var root in roots)
        {
            var children = menus.Where(x => x.ParentId == root.Id);

            foreach (var child in children)
            {
                count++;
            }
        }

        return count;
    }

    // ---------- ToLookup版本 ----------
    public static int BuildWithLookup(List<Menu> menus)
    {
        int count = 0;

        var lookup = menus.ToLookup(x => x.ParentId);

        foreach (var root in lookup[null])
        {
            foreach (var child in lookup[root.Id])
            {
                count++;
            }
        }

        return count;
    }
}