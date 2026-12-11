using System.Collections;

namespace BuildingProject;

public sealed class Creator
{
    private static readonly Hashtable buildings = new Hashtable();

    private Creator()
    {
    }

    public static int CreateBuild()
    {
        return AddBuild(new Build());
    }

    public static int CreateBuild(double height, int floors, int apartments, int entrances)
    {
        return AddBuild(new Build(height, floors, apartments, entrances));
    }

    private static int AddBuild(Build building)
    {
        buildings.Add(building.Number, building);
        return building.Number;
    }

    public static Build? GetBuild(int number)
    {
        return buildings[number] as Build;
    }

    public static void RemoveBuild(int number)
    {
        buildings.Remove(number);
    }
}
