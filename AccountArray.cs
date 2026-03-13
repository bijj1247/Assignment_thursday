using System;

class BankAccount
{
    public string AccountHolder { get; set; }
    public double Balance { get; set; }
    // Constructor
    public BankAccount(string holder, double balance)
    {
        AccountHolder = holder;
        Balance = balance;
    }
    public void Deposit(double amount)
    {
        if (amount > 0)
        {
            Balance += amount;
            Console.WriteLine($"{AccountHolder} deposited {amount}");
        }
        else
        {
            Console.WriteLine("Invalid deposit amount.");
        }
    }
    public void Withdraw(double amount)
    {
        if (amount > Balance)
        {
            Console.WriteLine($"{AccountHolder} has insufficient balance.");
        }
        else if (amount > 0)
        {
            Balance -= amount;
            Console.WriteLine($"{AccountHolder} withdrew {amount}");
        }
        else
        {
            Console.WriteLine("Invalid withdraw amount.");
        }
    }
}

class Test
{
    static void Main()
    {
        Random random = new Random();

        BankAccount acc1 = new BankAccount("Account1", random.Next(2000, 6000));
        BankAccount acc2 = new BankAccount("Account2", random.Next(2000, 6000));

        Console.WriteLine($"Account1 Starting Balance: {acc1.Balance}");
        Console.WriteLine($"Account2 Starting Balance: {acc2.Balance}");

        for (int round = 1; round <= 3; round++)
        {
            Console.WriteLine($"\n--- Round {round} ---");

            ProcessTurn(acc1);
            ProcessTurn(acc2);
        }

        Console.WriteLine("\nFinal Balances:");
        Console.WriteLine($"Account1: {acc1.Balance}");
        Console.WriteLine($"Account2: {acc2.Balance}");

        if (acc1.Balance > acc2.Balance)
            Console.WriteLine("Account1 Wins!");
        else if (acc2.Balance > acc1.Balance)
            Console.WriteLine("Account2 Wins!");
        else
            Console.WriteLine("It's a Tie!");
    }

    static void ProcessTurn(BankAccount account)
    {
        string action;

        while (true)
        {
            Console.Write($"{account.AccountHolder}: Withdraw or Deposit (w/d): ");
            action = Console.ReadLine()!.Trim().ToLower();

            if (action == "w" || action == "d")
                break;

            Console.WriteLine("Invalid input! Enter 'w' or 'd'.");
        }

        double amount;

        while (true)
        {
            Console.Write("Enter Amount: ");

            if (double.TryParse(Console.ReadLine(), out amount))
                break;

            Console.WriteLine("Invalid amount! Enter a number.");
        }

        if (action == "w")
            account.Withdraw(amount);
        else
            account.Deposit(amount);
    }
}