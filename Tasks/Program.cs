namespace DZ10.Tasks;

internal static class Program
{
    private static void Main()
    {
        Console.InputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("1. Розыгрыш участников мероприятия");
        Console.WriteLine("2. Реакции людей на события");
        Console.Write("Выберите номер задачи: ");

        switch (Console.ReadLine()?.Trim())
        {
            case "1":
                EventDraw.Run();
                break;
            case "2":
                HobbyEvents.Run();
                break;
            default:
                Console.WriteLine("Такой задачи нет.");
                break;
        }
    }
}
