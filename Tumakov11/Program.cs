using BankProject;
using BuildingProject;
namespace DZ10.Tumakov11;

internal static class Program
{
    private static void Main()
    {
        Console.WriteLine("Упражнения 11.1 и 11.2. Создание и закрытие банковских счетов.");
        BankAccountFactory factory = new BankAccountFactory();

        int number1 = factory.CreateAccount(10000);
        int number2 = factory.CreateAccount(5000, AccountType.Сберегательный);

        BankAccount account1 = factory.GetAccount(number1)!;
        BankAccount account2 = factory.GetAccount(number2)!;

        account1.Print();
        account2.Print();

        Console.WriteLine("Пополнение первого счёта:");
        account1.Deposit(2000);

        Console.WriteLine("Снятие денег:");
        account1.Removal(500);

        Console.WriteLine("Перевод денег:");
        account2.Transfer(account1, 1000);

        Console.WriteLine("После операций:");

        account1.Print();
        account2.Print();

        Console.WriteLine("История первого счёта:");
        account1.PrintTransactions();

        Console.WriteLine("История второго счёта:");
        account2.PrintTransactions();

        factory.CloseAccount(number1);
        factory.CloseAccount(number2);

        Console.WriteLine("История операций сохранена в файлы!");

        Console.WriteLine("\nДомашние задания 11.1 и 11.2. Создание и удаление зданий.");
        int firstBuilding = Creator.CreateBuild();
        int secondBuilding = Creator.CreateBuild(28, 8, 96, 3);
        Creator.GetBuild(firstBuilding)?.Print();
        Creator.GetBuild(secondBuilding)?.Print();

        Creator.RemoveBuild(firstBuilding);
        Console.WriteLine("Первое здание удалено: " + (Creator.GetBuild(firstBuilding) == null));
    }
}
