using System;

namespace BankProject
{
    class BankTransaction
    {
        private readonly DateTime date;
        private readonly int amount;

        public BankTransaction(int amount)
        {
            date = DateTime.Now;
            this.amount = amount;
        }

        public void Print()
        {
            Console.WriteLine("Дата операции: " + date);
            Console.WriteLine("Сумма операции: " + amount);
        }

        public override string ToString()
        {
            return "Дата операции: " + date +
                   " Сумма операции: " + amount;
        }
    }
}
