using System.Globalization;

namespace DZ10.Tasks;

internal static class EventDraw
{
    private static readonly string dataFolder = Path.GetFullPath("Данные");
    private static readonly string studentsPath = Path.Combine(dataFolder, "Студенты.txt");
    private static readonly string historyPath = Path.Combine(dataFolder, "История.tsv");

    public static void Run()
    {
        Console.WriteLine("Задача 1. Розыгрыш мест на мероприятие между студентами.");
        Console.WriteLine("Укажите название, дату, количество мест от каждой группы и добровольцев.");

        try
        {
            Directory.CreateDirectory(dataFolder);
            if (!File.Exists(studentsPath))
                File.Copy(Path.Combine(AppContext.BaseDirectory, "Students.txt"), studentsPath);

            Console.WriteLine("Список студентов: " + studentsPath);
            List<Student> students = ReadStudents();
            var groups = students.GroupBy(student => student.Group).ToArray();
            if (groups.Length < 2)
            {
                Console.WriteLine("Для розыгрыша необходимо как минимум две группы.");
                return;
            }

            Console.Write("Название мероприятия: ");
            string? title = Console.ReadLine()?.Trim();
            if (string.IsNullOrWhiteSpace(title) || title.Contains('	'))
            {
                Console.WriteLine("Введите название без знаков табуляции.");
                return;
            }

            Console.Write("Дата мероприятия (дд.мм.гггг): ");
            if (!DateOnly.TryParseExact(Console.ReadLine(), "dd.MM.yyyy", CultureInfo.InvariantCulture,
                                        DateTimeStyles.None, out DateOnly eventDate))
            {
                Console.WriteLine("Неверная дата.");
                return;
            }

            int maxPlaces = groups.Min(group => group.Count());
            Console.Write($"Число мест от каждой группы (1–{maxPlaces}): ");
            if (!int.TryParse(Console.ReadLine(), out int places) || places < 1 || places > maxPlaces)
            {
                Console.WriteLine("Такое число мест невозможно заполнить в каждой группе.");
                return;
            }

            List<Student>? volunteers = ReadVolunteers(students, places);
            if (volunteers is null)
                return;

            HashSet<string> recent = ReadRecentParticipants();
            List<Student> chosen = new List<Student>();
            foreach (var group in groups)
            {
                List<Student> selected = volunteers.Where(student => student.Group == group.Key).ToList();
                List<Student> candidates = group.Where(student => !selected.Contains(student)).ToList();

                while (selected.Count < places)
                {
                    Student next = DrawStudent(candidates, recent);
                    selected.Add(next);
                    candidates.Remove(next);
                }

                chosen.AddRange(selected);
            }

            string path = SaveEvent(title, eventDate, chosen);
            Console.WriteLine("Выбранные участники:");
            foreach (Student student in chosen)
                Console.WriteLine(student);
            Console.WriteLine("Файл мероприятия: " + path);
            Console.WriteLine("История розыгрышей: " + historyPath);
        }
        catch (InvalidDataException error)
        {
            Console.WriteLine("Неверный формат списка студентов: " + error.Message);
        }
        catch (IOException error)
        {
            Console.WriteLine("Ошибка при работе с файлами: " + error.Message);
        }
        catch (UnauthorizedAccessException error)
        {
            Console.WriteLine("Не удалось получить доступ к файлам: " + error.Message);
        }
    }

    private static List<Student> ReadStudents()
    {
        List<Student> students = new List<Student>();
        HashSet<string> keys = new HashSet<string>();
        int lineNumber = 0;
        foreach (string line in File.ReadLines(studentsPath))
        {
            lineNumber++;
            if (string.IsNullOrWhiteSpace(line))
                continue;

            string[] parts = line.Split(';', StringSplitOptions.TrimEntries);
            if (parts.Length != 2 || parts[0].Length == 0 || parts[1].Length == 0 || line.Contains('	'))
                throw new InvalidDataException($"Строка {lineNumber}: ожидается Группа;Имя.");

            Student student = new Student(parts[1], parts[0]);
            if (keys.Add(student.Key))
                students.Add(student);
        }

        return students;
    }

    private static List<Student>? ReadVolunteers(List<Student> students, int places)
    {
        for (int i = 0; i < students.Count; i++)
            Console.WriteLine($"{i + 1}. {students[i]}");

        Console.Write("Номера добровольцев через запятую (Enter, если их нет): ");
        string? input = Console.ReadLine();
        if (input is null)
            return null;

        List<Student> volunteers = new List<Student>();
        if (string.IsNullOrWhiteSpace(input))
            return volunteers;

        foreach (string entry in input.Split(','))
        {
            if (!int.TryParse(entry, out int number) || number < 1 || number > students.Count)
            {
                Console.WriteLine("Введён неверный номер студента.");
                return null;
            }

            Student student = students[number - 1];
            if (!volunteers.Contains(student))
                volunteers.Add(student);
        }

        if (volunteers.GroupBy(student => student.Group).Any(group => group.Count() > places))
        {
            Console.WriteLine("В одной из групп добровольцев больше, чем мест.");
            return null;
        }

        return volunteers;
    }

    private static HashSet<string> ReadRecentParticipants()
    {
        HashSet<string> recent = new HashSet<string>();
        if (File.Exists(historyPath))
        {
            foreach (string line in File.ReadLines(historyPath).TakeLast(3))
                recent.UnionWith(line.Split('	').Skip(2));
        }
        return recent;
    }

    private static int Weight(Student student, HashSet<string> recent)
    {
        return recent.Contains(student.Key) ? 1 : 3;
    }

    private static Student DrawStudent(List<Student> candidates, HashSet<string> recent)
    {
        int total = candidates.Sum(student => Weight(student, recent));
        int ticket = Random.Shared.Next(total);
        foreach (Student student in candidates)
        {
            ticket -= Weight(student, recent);
            if (ticket < 0)
                return student;
        }

        throw new InvalidOperationException("Не удалось выбрать участника.");
    }

    private static string SaveEvent(string title, DateOnly eventDate, List<Student> chosen)
    {
        string eventFolder = Path.Combine(dataFolder, "Мероприятия");
        Directory.CreateDirectory(eventFolder);
        string file = Path.Combine(eventFolder, $"{eventDate:yyyy-MM-dd}_{Guid.NewGuid():N}.txt");
        using (StreamWriter writer = File.CreateText(file))
        {
            writer.WriteLine($"Мероприятие: {title}");
            writer.WriteLine($"Дата мероприятия: {eventDate:dd.MM.yyyy}");
            writer.WriteLine("Участники:");
            foreach (Student student in chosen)
                writer.WriteLine(student);
        }

        string draw = $"{title} ({eventDate:dd.MM.yyyy})";
        string participants = string.Join("	", chosen.Select(student => student.Key));
        File.AppendAllText(historyPath, $"{DateTime.Today:dd.MM.yyyy}	{draw}	{participants}{Environment.NewLine}");
        return file;
    }
}
