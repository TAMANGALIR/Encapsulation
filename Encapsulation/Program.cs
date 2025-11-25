using System;

class Program
{
    static void Main(string[] args)
    {
        BankAccount account = new BankAccount("ACC1001", 1000);

        Console.WriteLine("Account Number: " + account.AccountNumber);
        Console.WriteLine("Initial Balance: " + account.Balance);

        account.Deposit(500);
        Console.WriteLine("Balance after deposit: " + account.Balance);

        account.Withdraw(300);
        Console.WriteLine("Balance after withdraw: " + account.Balance);

        account.Withdraw(2000); // invalid test
    }
}
