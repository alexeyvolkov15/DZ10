using System.Collections;

namespace BankProject
{
    public class BankAccountFactory
    {
        private readonly Hashtable accounts = new Hashtable();

        public int CreateAccount()
        {
            BankAccount account = new BankAccount();
            accounts.Add(account.Number, account);

            return account.Number;
        }

        public int CreateAccount(int balance)
        {
            BankAccount account = new BankAccount(balance);
            accounts.Add(account.Number, account);

            return account.Number;
        }

        public int CreateAccount(AccountType type)
        {
            BankAccount account = new BankAccount(type);
            accounts.Add(account.Number, account);

            return account.Number;
        }

        public int CreateAccount(int balance, AccountType type)
        {
            BankAccount account = new BankAccount(balance, type);
            accounts.Add(account.Number, account);

            return account.Number;
        }

        public BankAccount? GetAccount(int number)
        {
            return accounts[number] as BankAccount;
        }

        public void CloseAccount(int number)
        {
            if (accounts[number] is BankAccount account)
            {
                account.Dispose();
                accounts.Remove(number);

                System.Console.WriteLine("Счёт закрыт");
            }
            else
            {
                System.Console.WriteLine("Счёт не найден");
            }
        }
    }
}
