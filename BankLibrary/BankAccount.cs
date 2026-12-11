using System;
using System.Collections;
using System.IO;

namespace BankProject
{
    public class BankAccount : IEquatable<BankAccount>
    {
        private static int count = 10000;

        private int number;
        private int balance;
        private AccountType type;
        private Queue transactions = new Queue();

        public int Number
        {
            get { return number; }
        }

        public int Balance
        {
            get { return balance; }
        }

        public AccountType AccountType
        {
            get { return type; }
            set { type = value; }
        }

        private void GenerateNumber()
        {
            count++;
            number = count;
        }

        internal BankAccount()
        {
            GenerateNumber();
            balance = 0;
            type = AccountType.Текущий;
        }

        internal BankAccount(int balance)
        {
            GenerateNumber();
            this.balance = balance >= 0 ? balance : 0;
            type = AccountType.Текущий;
        }

        internal BankAccount(AccountType type)
        {
            GenerateNumber();
            balance = 0;
            this.type = type;
        }

        internal BankAccount(int balance, AccountType type)
        {
            GenerateNumber();
            this.balance = balance >= 0 ? balance : 0;
            this.type = type;
        }

        public void Deposit(int sum)
        {
            if (sum <= 0)
            {
                Console.WriteLine("Неверная сумма");
                return;
            }

            balance += sum;

            BankTransaction transaction = new BankTransaction(sum);
            transactions.Enqueue(transaction);

            Console.WriteLine("Счёт пополнен");
        }

        public void Removal(int sum)
        {
            if (sum <= 0)
            {
                Console.WriteLine("Неверная сумма");
                return;
            }

            if (balance < sum)
            {
                Console.WriteLine("Недостаточно средств");
                return;
            }

            balance -= sum;

            BankTransaction transaction = new BankTransaction(-sum);
            transactions.Enqueue(transaction);

            Console.WriteLine("Деньги сняты");
        }

        public void Transfer(BankAccount account, int sum)
        {
            if (sum <= 0)
            {
                Console.WriteLine("Неверная сумма");
                return;
            }

            if (account.balance < sum)
            {
                Console.WriteLine("Недостаточно средств");
                return;
            }

            account.Removal(sum);
            Deposit(sum);

            Console.WriteLine("Перевод денег выполнен успешно");
        }

        public bool Equals(BankAccount? other)
        {
            return other is not null &&
                   number == other.number &&
                   balance == other.balance &&
                   type == other.type;
        }

        public override bool Equals(object? obj)
        {
            return Equals(obj as BankAccount);
        }

        public override int GetHashCode()
        {
            return number.GetHashCode();
        }

        public static bool operator ==(BankAccount? left, BankAccount? right)
        {
            return object.Equals(left, right);
        }

        public static bool operator !=(BankAccount? left, BankAccount? right)
        {
            return !(left == right);
        }

        public override string ToString()
        {
            return $"Номер счёта: {number}, баланс: {balance}, тип: {type}";
        }

        public void Print()
        {
            Console.WriteLine("Номер счёта: " + number);
            Console.WriteLine("Баланс: " + balance);
            Console.WriteLine("Тип счёта: " + type);
        }

        public void PrintTransactions()
        {
            Console.WriteLine("История операций:");

            foreach (BankTransaction transaction in transactions)
            {
                transaction.Print();
            }
        }

        public void Dispose()
        {
            string fileName = "BankAccount_" + number + ".txt";

            using (StreamWriter writer = new StreamWriter(fileName))
            {
                foreach (BankTransaction transaction in transactions)
                {
                    writer.WriteLine(transaction);
                }
            }

            GC.SuppressFinalize(this);
        }
    }
}
