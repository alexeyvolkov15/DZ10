namespace DZ10.Tasks;

internal sealed class Student
{
    public string Name { get; }
    public string Group { get; }

    public Student(string name, string group)
    {
        Name = name;
        Group = group;
    }

    public string Key => Group + ";" + Name;

    public override string ToString()
    {
        return $"{Name} ({Group})";
    }
}
