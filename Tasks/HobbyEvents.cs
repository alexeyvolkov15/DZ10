namespace DZ10.Tasks;

internal sealed class Person
{
    private readonly string name;
    private readonly string interest;
    private readonly string reaction;

    public Person(string name, string interest, string reaction)
    {
        this.name = name;
        this.interest = interest;
        this.reaction = reaction;
    }

    public void React(string eventName)
    {
        if (string.Equals(interest, eventName, StringComparison.OrdinalIgnoreCase))
            Console.WriteLine($"{name}: {reaction}");
    }
}

internal sealed class HobbyEvents
{
    private event Action<string>? EventHappened;

    public static void Run()
    {
        Console.WriteLine("Задача 2. Реакции людей на события, связанные с их увлечениями.");
        Console.WriteLine("Введите номер события.");

        string[] events = { "Выход сериала", "Рок-концерт", "Шахматный турнир" };
        Person[] people =
        {
            new Person("Анна", events[0], "Посмотрю первую серию сегодня!"),
            new Person("Даниил", events[1], "Пора покупать билет!"),
            new Person("Мария", events[2], "Запишусь и начну готовиться к турниру!")
        };

        HobbyEvents tracker = new HobbyEvents();
        foreach (Person person in people)
            tracker.EventHappened += person.React;

        for (int i = 0; i < events.Length; i++)
            Console.WriteLine($"{i + 1}. {events[i]}");

        if (!int.TryParse(Console.ReadLine(), out int choice) || choice < 1 || choice > events.Length)
        {
            Console.WriteLine("Такого события нет в списке.");
            return;
        }

        tracker.EventHappened?.Invoke(events[choice - 1]);
    }
}
