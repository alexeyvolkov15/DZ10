namespace BuildingProject;

public class Build
{
    private static int lastNumber = 10000;
    private readonly double height;
    private readonly int floors;
    private readonly int entrances;
    private readonly int apartments;

    public int Number { get; }

    internal Build() : this(15, 5, 40, 2)
    {
    }

    internal Build(double height, int floors, int apartments, int entrances)
    {
        if (!double.IsFinite(height) || height <= 0 || floors <= 0 || apartments < 0 || entrances <= 0)
            throw new ArgumentException("Проверьте параметры здания.");

        Number = ++lastNumber;
        this.height = height;
        this.floors = floors;
        this.apartments = apartments;
        this.entrances = entrances;
    }

    public double FloorHigh()
    {
        return height / floors;
    }

    public double RoomInEntrance()
    {
        return (double)apartments / entrances;
    }

    public double RoomOnFloor()
    {
        return RoomInEntrance() / floors;
    }

    public void Print()
    {
        Console.WriteLine($"Здание № {Number}: высота {height} м, этажей {floors}, квартир {apartments}, подъездов {entrances}.");
        Console.WriteLine($"Высота этажа: {FloorHigh():0.##} м.");
        Console.WriteLine($"Квартир в подъезде в среднем: {RoomInEntrance():0.##}.");
        Console.WriteLine($"Квартир на этаже одного подъезда в среднем: {RoomOnFloor():0.##}.");
    }
}
