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
        Console.WriteLine();
        Console.WriteLine("Упражнение 12.2. Действия с дробями.");
        Rational a = new Rational(1, 2);
        Rational b = new Rational(2, 3);
        Console.WriteLine($"{a} + {b} = {a + b}");
        Console.WriteLine($"{a} - {b} = {a - b}");
        Console.WriteLine($"{a} * {b} = {a * b}");
        Console.WriteLine($"{a} / {b} = {a / b}");
        Console.WriteLine($"{b} % {a} = {b % a}");
        Console.WriteLine($"Равенство 1/2 и 2/4: {a == new Rational(2, 4)}");
        Console.WriteLine($"a != b: {a != b}, a < b: {a < b}, b > a: {b > a}, a <= b: {a <= b}, b >= a: {b >= a}");
        Console.WriteLine($"Число 2 как дробь: {(Rational)2}, целая часть b: {(int)b}");
        Console.WriteLine($"Число 0.75 как дробь: {(Rational)0.75f}, a как float: {(float)a}");
        Console.WriteLine($"После ++: {++a}, после --: {--a}");
        Console.WriteLine();
        Console.WriteLine("Домашнее задание 12.1. Комплексные числа.");
        ComplexNumber z = new ComplexNumber(2, 3);
        ComplexNumber w = new ComplexNumber(1, -2);
        Console.WriteLine($"({z}) + ({w}) = {z + w}");
        Console.WriteLine($"({z}) - ({w}) = {z - w}");
        Console.WriteLine($"({z}) * ({w}) = {z * w}");
        Console.WriteLine($"Равенство с числом 2 + 3i: {z == new ComplexNumber(2, 3)}");
        Console.WriteLine();
        Console.WriteLine("Домашнее задание 12.2. Сортировка книг с помощью делегата.");
        Book[] books =
        {
            new Book("Мёртвые души", "Николай Гоголь", "Азбука"),
            new Book("Анна Каренина", "Лев Толстой", "Эксмо"),
            new Book("Дубровский", "Александр Пушкин", "АСТ")
        };
        BookCollection collection = new BookCollection(books);

        Console.WriteLine("По названию:");
        collection.Sort(BookCollection.CompareByTitle);
        collection.Print();
        Console.WriteLine("По автору:");
        collection.Sort(BookCollection.CompareByAuthor);
        collection.Print();
        Console.WriteLine("По издательству:");
        collection.Sort(BookCollection.CompareByPublisher);
        collection.Print();
    }
}
