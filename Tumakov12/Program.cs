using BankProject;
namespace DZ10.Tumakov12;

internal static class Program
{
    private static void Main()
    {
        Console.WriteLine("Упражнение 12.1. Сравнение банковских счетов.");
        BankAccountFactory factory = new BankAccountFactory();
        int number = factory.CreateAccount(1000);
        BankAccount first = factory.GetAccount(number)!;
        BankAccount same = factory.GetAccount(number)!;
        BankAccount another = factory.GetAccount(factory.CreateAccount(1000))!;

        Console.WriteLine(first);
        Console.WriteLine($"Один счёт: {first == same}");
        Console.WriteLine($"Разные счета: {first != another}");
        Console.WriteLine($"Equals: {first.Equals(same)}");
        Console.WriteLine($"Одинаковый хеш: {first.GetHashCode() == same.GetHashCode()}");
    }
}
