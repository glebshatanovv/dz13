#define DEBUG_ACCOUNT
using System;
using System.Diagnostics;

enum AccountType
{
    Текущий,
    Сберегательный
}

class BankAccount
{
    private static int lastNumber = 1000;

    private readonly int accountNumber;
    private decimal balance;
    private readonly AccountType type;
    private string accountHolder;

    public int AccountNumber
    {
        get { return accountNumber; }
    }

    public AccountType Type
    {
        get { return type; }
    }

    public string AccountHolder
    {
        get { return accountHolder; }
        set { accountHolder = value; }
    }

    public decimal Balance
    {
        get { return balance; }
    }

    public BankAccount(string holder, AccountType accountType)
    {
        lastNumber++;
        accountNumber = lastNumber;
        accountHolder = holder;
        type = accountType;
    }

    public void Deposit(decimal amount)
    {
        if (amount > 0)
            balance += amount;
    }

    [Conditional("DEBUG_ACCOUNT")]
    public void DumpToScreen()
    {
        Console.WriteLine("=== Данные банковского счёта ===");
        Console.WriteLine("Номер: " + AccountNumber);
        Console.WriteLine("Держатель: " + AccountHolder);
        Console.WriteLine("Тип: " + Type);
        Console.WriteLine("Баланс: " + Balance + " руб.");
    }
}


class Program
{
    static void Main()
    {
        BankAccount account =
            new BankAccount("Иван Иванов", AccountType.Текущий);

        account.Deposit(5000);
        account.DumpToScreen();
    }
}